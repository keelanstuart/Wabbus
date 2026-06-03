/*
 * Wabbus Source File
 *
 * Copyright © 2026 Keelan Stuart
 *
 * This Source Code Form is subject to the terms of the
 * Mozilla Public License, v. 2.0. If a copy of the MPL
 * was not distributed with this file, You can obtain one at
 * https://mozilla.org/MPL/2.0/
 *
 * The Wabbus name, logo, artwork, and branding are
 * Copyright © 2026 Keelan Stuart. All rights reserved.
 */

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

namespace Wabbus
{
	public interface IWabbusPlugin
	{
		[Description("A stable GUID for this plugin.")]
		System.Guid Guid { get; }

		[Description("A human-friendly display name for this plugin.")]
		string Name { get; }

		[Description("Returns true if the plugin handles a given window, false if it does not.")]
		bool CanHandleWindow(string windowTitle, IntPtr hwnd);

		[Description("Activates the plugin in capture mode; returns a string (probably json). Called immediately before capture begins.")]
		string CaptureMetadata(IntPtr hwnd);

		[Description("Activates the plugin in use mode; takes the string from a previous CaptureMetadata call. Called when the user double-clicks a row in the Report Browser window.")]
		void UseMetadata(IntPtr hwnd, string metadata);
	}

	public sealed class PluginLoadContext : AssemblyLoadContext
	{
		private readonly AssemblyDependencyResolver _resolver;

		public PluginLoadContext(string mainAssemblyPath)
			: base(isCollectible: true)
		{
			_resolver = new AssemblyDependencyResolver(mainAssemblyPath);
		}

		protected override Assembly? Load(AssemblyName assemblyName)
		{
			// Keep the Wabbus host assembly shared from the default context.
			// This is important so IWabbusPlugin identity matches.
			if (assemblyName.Name == typeof(IWabbusPlugin).Assembly.GetName().Name)
				return null;

			string? assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
			if (assemblyPath != null)
				return LoadFromAssemblyPath(assemblyPath);

			return null;
		}

		protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
		{
			string? libraryPath = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
			if (libraryPath != null)
				return LoadUnmanagedDllFromPath(libraryPath);

			return IntPtr.Zero;
		}
	}

	public class PluginManager
	{
		public enum LoadResult
		{
			Success = 0,
			SourceNotFound,
			SourceReadError,
			CompileError,
			LoadError,
			UnloadError,
			UnknownError
		}

		public class PluginInfo
		{
			public string Name => _name;
			public string Path => _path;
			public string Status => _status;
			public LoadResult LastLoadResult => _lastLoadResult;
			public bool IsLoaded => _plugin != null && _loadContext != null;

			public IWabbusPlugin? _plugin = null;
			public string _path = string.Empty;
			public string _dllPath = string.Empty;
			public string _name = string.Empty;
			public Assembly? _asm = null;
			public PluginLoadContext? _loadContext = null;
			public string _status = string.Empty;
			public LoadResult _lastLoadResult = LoadResult.UnknownError;
		}

		protected readonly List<PluginInfo> _pluginList = new();

		public int NumPlugins()
		{
			return _pluginList.Count;
		}

		public PluginInfo? GetPlugin(int index)
		{
			if (index >= 0 && index < _pluginList.Count)
				return _pluginList[index];

			return null;
		}

		public PluginInfo? GetPlugin(Guid guid)
		{
			foreach (PluginInfo info in _pluginList)
				if ((info._plugin != null) && (info._plugin.Guid == guid))
					return info;

			return null;
		}

		public IEnumerable<PluginInfo> Plugins => _pluginList;

		public PluginInfo? FindPluginByPath(string path)
		{
			string fullPath = SafeFullPath(path);

			foreach (PluginInfo info in _pluginList)
				if (string.Equals(SafeFullPath(info._path), fullPath, StringComparison.OrdinalIgnoreCase))
					return info;

			return null;
		}

		public PluginInfo? FindPluginByName(string name)
		{
			foreach (PluginInfo info in _pluginList)
				if (string.Equals(name, info._name, StringComparison.OrdinalIgnoreCase))
					return info;

			return null;
		}

		public LoadResult ReloadPlugin(string sourcePath)
		{
			UnloadPlugin(sourcePath);
			return LoadPlugin(sourcePath, forceReload: true);
		}

		public LoadResult UnloadPlugin(string sourcePath)
		{
			PluginInfo? info = FindPluginByPath(sourcePath);
			if (info == null)
				return LoadResult.Success;

			try
			{
				if (info._plugin is IDisposable disposable)
				{
					disposable.Dispose();
				}

				info._plugin = null;
				info._asm = null;
				info._loadContext = null;
				info._name = string.Empty;
				info._status = string.Empty;
				info._lastLoadResult = LoadResult.Success;

				info._loadContext?.Unload();

				_pluginList.Remove(info);
				info = null;

				for (int i = 0; i < 10; i++)
				{
					GC.Collect();
					GC.WaitForPendingFinalizers();
					Thread.Sleep(50);
				}

				GC.Collect();

				return LoadResult.Success;
			}
			catch (Exception ex)
			{
				if (info != null)
				{
					info._status = $"Unload error: {ex.Message}";
					info._lastLoadResult = LoadResult.UnloadError;
				}

				return LoadResult.UnloadError;
			}
		}

		public LoadResult LoadPlugin(string sourcePath, bool forceReload = false)
		{
			PluginInfo? info = FindPluginByPath(sourcePath);

			if (info != null && info.IsLoaded && !forceReload)
				return info._lastLoadResult;

			if (forceReload && info != null && info.IsLoaded)
				UnloadPlugin(sourcePath);

			if (info == null)
			{
				info = new PluginInfo();
				info._path = SafeFullPath(sourcePath);
				info._dllPath = Path.ChangeExtension(info._path, ".dll");
				_pluginList.Add(info);
			}
			else
			{
				info._path = SafeFullPath(sourcePath);
				info._dllPath = Path.ChangeExtension(info._path, ".dll");
			}

			if (!File.Exists(info._path))
			{
				info._status = $"\"{info._path}\" not found";
				info._lastLoadResult = LoadResult.SourceNotFound;
				return info._lastLoadResult;
			}

			if (NeedsCompile(info._path, info._dllPath))
			{
				string source;
				try
				{
					source = File.ReadAllText(info._path);
				}
				catch (Exception ex)
				{
					info._status = $"read error: {ex.Message}";
					info._lastLoadResult = LoadResult.SourceReadError;
					return info._lastLoadResult;
				}

				if (string.IsNullOrWhiteSpace(source))
				{
					info._status = "empty file";
					info._lastLoadResult = LoadResult.SourceReadError;
					return info._lastLoadResult;
				}

				try
				{
					// if the file can't be deleted, then mark it for deletion after reboot and get a new, unique filename
					try
					{
						File.Delete(info._dllPath);
					}
#pragma warning disable CS0168
					catch (Exception ex)
					{
						Win32.MoveFileEx(info._dllPath, null, Win32.MOVEFILE_DELAY_UNTIL_REBOOT);
						info._dllPath = Helper.MakeUniqueFilename(info._dllPath);
					}
#pragma warning restore CS0168

					CompilePlugin(source, info._dllPath);

					DateTime sourceTime = File.GetLastWriteTimeUtc(info._path);
					File.SetLastWriteTimeUtc(info._dllPath, sourceTime);
					File.SetLastAccessTimeUtc(info._dllPath, sourceTime);
				}
				catch (Exception ex)
				{
					info._status = $"Compile error: {ex.Message}";
					info._lastLoadResult = LoadResult.CompileError;
					return info._lastLoadResult;
				}
			}
			else
			{
				Console.WriteLine($"{info._dllPath} is up to date.");
			}

			try
			{
				LoadCompiledPlugin(info);
				info._status = "OK";
				info._lastLoadResult = LoadResult.Success;
			}
			catch (Exception ex)
			{
				info._plugin = null;
				info._asm = null;
				info._loadContext = null;

				info._status = $"Load error: {ex.Message}";
				info._lastLoadResult = LoadResult.LoadError;
			}

			return info._lastLoadResult;
		}

		private static void LoadCompiledPlugin(PluginInfo info)
		{
			var loadContext = new PluginLoadContext(info._dllPath);

			Assembly asm = loadContext.LoadFromAssemblyPath(info._dllPath);

			var type = asm.GetExportedTypes()
				.FirstOrDefault(t =>
					typeof(IWabbusPlugin).IsAssignableFrom(t) &&
					!t.IsAbstract &&
					t.GetConstructor(Type.EmptyTypes) != null);

			if (type == null)
				throw new InvalidOperationException("IWabbusPlugin implementation not found.");

			IWabbusPlugin plugin = (IWabbusPlugin)Activator.CreateInstance(type)!;

			info._asm = asm;
			info._loadContext = loadContext;
			info._plugin = plugin;
			info._name = plugin.Name;
		}

		public static bool NeedsCompile(string sourcePath, string dllPath)
		{
			if (!File.Exists(sourcePath))
				return false;

			if (!File.Exists(dllPath))
				return true;

			DateTime sourceTime = File.GetLastWriteTimeUtc(sourcePath);
			DateTime dllTime = File.GetLastWriteTimeUtc(dllPath);

			return (dllTime + TimeSpan.FromSeconds(1)) < sourceTime;
		}

		private static IEnumerable<MetadataReference> GetDefaultReferences()
		{
			var tpa = ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")) ?? "";

			string[] wanted =
			{
				"WindowsBase.dll",
				"System.Private.CoreLib.dll",
				"System.Runtime.dll",
				"System.Console.dll",
				"System.Linq.dll",
				"System.Collections.dll",
				"System.ComponentModel.Primitives.dll",
				"System.Text.Json.dll",
				"System.Windows.Forms.dll",
				"System.Drawing.Primitives.dll",
				"System.Drawing.Common.dll",
				"UIAutomationClient.dll",
				"UIAutomationTypes.dll",
				"System.Xml.ReaderWriter.dll",
				"System.Xml.XmlDocument.dll",
				"System.Private.Xml.dll",
				"System.Private.Xml.Linq.dll",
				"System.Threading.dll",
				"System.Threading.Thread.dll"
			};

			return tpa
				.Split(Path.PathSeparator)
				.Where(p => wanted.Contains(Path.GetFileName(p), StringComparer.OrdinalIgnoreCase))
				.Select(p => MetadataReference.CreateFromFile(p));
		}

		private static void CompilePlugin(
			string sourceCode,
			string outputDllPath,
			params string[] extraReferencePaths)
		{
			Console.WriteLine();
			Console.Write($"****** Wabbus Building Plugin: {outputDllPath} : ");

			var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);

			var references = GetDefaultReferences().ToList();

			references.Add(
				MetadataReference.CreateFromFile(typeof(IWabbusPlugin).Assembly.Location));

			foreach (var path in extraReferencePaths)
				references.Add(MetadataReference.CreateFromFile(path));

			var compilation = CSharpCompilation.Create(
				assemblyName: Path.GetFileNameWithoutExtension(outputDllPath),
				syntaxTrees: new[] { syntaxTree },
				references: references,
				options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

			string dir = Path.GetDirectoryName(outputDllPath) ?? "";
			if (!string.IsNullOrWhiteSpace(dir))
				Directory.CreateDirectory(dir);

			using var ms = new MemoryStream();
			var result = compilation.Emit(ms);

			if (!result.Success)
			{
				var errors = string.Join(
					Environment.NewLine,
					result.Diagnostics
						.Where(d => d.Severity == DiagnosticSeverity.Error)
						.Select(d => d.ToString()));

				Console.WriteLine("Failure.");
				Console.WriteLine("Plugin Compile Error: " + errors);

				throw new InvalidOperationException(errors);
			}

			File.WriteAllBytes(outputDllPath, ms.ToArray());

			Console.WriteLine("Success!");
		}

		private static string SafeFullPath(string path)
		{
			try
			{
				return Path.GetFullPath(path);
			}
			catch
			{
				return path;
			}
		}
	}

	public static class PluginBoilerplateGenerator
	{
		public static string Generate(
			string className,
			string displayName,
			string windowTitle,
			string @namespace = "Wabbus.UserPlugins")
		{
			return GenerateFromInterface<IWabbusPlugin>(
				className,
				displayName,
				windowTitle,
				@namespace);
		}

		public static string GenerateFromInterface<TInterface>(
			string className,
			string displayName,
			string windowTitle,
			string @namespace = "Wabbus.UserPlugins")
		{
			Type interfaceType = typeof(TInterface);

			if (!interfaceType.IsInterface)
				throw new ArgumentException($"{interfaceType.FullName} is not an interface.");

			className = SanitizeIdentifier(className, "MyWabbusPlugin");

			if (string.IsNullOrWhiteSpace(displayName))
				displayName = className;

			var sb = new StringBuilder();

			sb.AppendLine($"// Wabbus \"{displayName}\" plugin, generated {DateTime.Now} by {Environment.UserName}\n");
			sb.AppendLine("using System;");
			sb.AppendLine("using System.Runtime;");
			sb.AppendLine("using System.Text.Json;");
			sb.AppendLine("using Wabbus;");
			sb.AppendLine();
			sb.AppendLine($"namespace {@namespace}");
			sb.AppendLine("{");
			sb.AppendLine($"\tpublic sealed class {className} : {GetFriendlyTypeName(interfaceType)}");
			sb.AppendLine("\t{\n");
			sb.AppendLine();
			sb.AppendLine("\t\t// A sample data structure to de/serialize by your plugin");
			sb.AppendLine("\t\tprotected struct myMetadata");
			sb.AppendLine("\t\t{");
			sb.AppendLine("\t\t\tpublic myMetadata() { }");
			sb.AppendLine();
			sb.AppendLine("\t\t\tpublic string Foo { get; set; } = \"\";             // Sample string");
			sb.AppendLine("\t\t\tpublic DateTime Bar { get; set; } = DateTime.Now; // Sample DateTime");
			sb.AppendLine();
			sb.AppendLine("\t\t\t// ... add or remove whatever you need");
			sb.AppendLine("\t\t};");
			sb.AppendLine();

			EmitProperties(sb, interfaceType, displayName);
			EmitMethods(sb, interfaceType, windowTitle);

			sb.AppendLine("\t}");
			sb.AppendLine("}");

			return sb.ToString();
		}

		private static void EmitProperties(StringBuilder sb, Type interfaceType, string displayName)
		{
			foreach (PropertyInfo prop in interfaceType.GetProperties())
			{
				EmitDescriptionComment(sb, prop, 2);

				string typeName = GetFriendlyTypeName(prop.PropertyType);
				string value = GetDefaultPropertyExpression(prop, displayName);

				sb.AppendLine($"\t\tpublic {typeName} {prop.Name} => {value};");
				sb.AppendLine();
			}
		}

		private static void EmitMethods(StringBuilder sb, Type interfaceType, string windowTitle)
		{
			foreach (MethodInfo method in interfaceType.GetMethods())
			{
				if (method.IsSpecialName)
					continue;

				EmitDescriptionComment(sb, method, 2);

				string returnType = GetFriendlyTypeName(method.ReturnType);
				string parameters = string.Join(", ",
					method.GetParameters().Select(p =>
						$"{GetFriendlyTypeName(p.ParameterType)} {SanitizeIdentifier(p.Name ?? "arg", "arg")}"));

				sb.AppendLine($"\t\tpublic {returnType} {method.Name}({parameters})");
				sb.AppendLine("\t\t{");

				EmitMethodBody(sb, method, windowTitle);

				sb.AppendLine("\t\t}");
				sb.AppendLine();
			}
		}

		private static void EmitMethodBody(StringBuilder sb, MethodInfo method, string windowTitle)
		{
			if (method.Name == nameof(IWabbusPlugin.CanHandleWindow) &&
				method.ReturnType == typeof(bool))
			{
				sb.AppendLine("\t\t\t// Return true if this plugin should handle the target window.");
				sb.AppendLine("\t\t\t// Example:");
				sb.AppendLine("\t\t\treturn windowTitle.Contains(\"" + Escape(windowTitle) + "\", StringComparison.OrdinalIgnoreCase);");
				return;
			}

			if (method.Name == nameof(IWabbusPlugin.CaptureMetadata) &&
				method.ReturnType == typeof(string))
			{
				sb.AppendLine("\t\t\t// Called immediately before Wabbus begins recording.");
				sb.AppendLine("\t\t\t// Collect whatever application-specific data you need here.");
				sb.AppendLine("\t\t\t// Return JSON, XML, plain text, or any string format this plugin understands.");
				sb.AppendLine();
				sb.AppendLine("\t\t\tmyMetadata metadata = new myMetadata");
				sb.AppendLine("\t\t\t{");
				sb.AppendLine("\t\t\t\tFoo = \"wabbus\",");
				sb.AppendLine("\t\t\t\tBar = DateTime.Now");
				sb.AppendLine("\t\t\t};");
				sb.AppendLine();
				sb.AppendLine("\t\t\treturn JsonSerializer.Serialize(metadata);");
				return;
			}

			if (method.Name == nameof(IWabbusPlugin.UseMetadata) &&
				method.ReturnType == typeof(void))
			{
				sb.AppendLine("\t\t\t// Called when the user double-clicks a report associated with this plugin.");
				sb.AppendLine("\t\t\t// Use the metadata previously returned by CaptureMetadata().");
				sb.AppendLine();
				sb.AppendLine("\t\t\tif (string.IsNullOrWhiteSpace(metadata))");
				sb.AppendLine("\t\t\t\treturn;");
				sb.AppendLine();
				sb.AppendLine("\t\t\tmyMetadata? d = JsonSerializer.Deserialize<myMetadata>(metadata);");
				sb.AppendLine();
				sb.AppendLine("\t\t\t// Example:");
				sb.AppendLine("\t\t\t// Navigate the target application, restore context, etc.");
				return;
			}

			string defaultReturn = GetDefaultReturnExpression(method.ReturnType);

			if (method.ReturnType == typeof(void))
			{
				sb.AppendLine("\t\t\t// TODO: implement.");
			}
			else
			{
				sb.AppendLine("\t\t\t// TODO: implement.");
				sb.AppendLine($"\t\t\treturn {defaultReturn};");
			}
		}

		private static string GetDefaultPropertyExpression(PropertyInfo prop, string displayName)
		{
			if (prop.PropertyType == typeof(Guid) &&
				string.Equals(prop.Name, "Guid", StringComparison.OrdinalIgnoreCase))
			{
				return $"new(\"{Guid.NewGuid()}\")";
			}

			if (prop.PropertyType == typeof(string) &&
				string.Equals(prop.Name, "Name", StringComparison.OrdinalIgnoreCase))
			{
				return $"\"{Escape(displayName)}\"";
			}

			return GetDefaultReturnExpression(prop.PropertyType);
		}

		private static string GetDefaultReturnExpression(Type type)
		{
			if (type == typeof(void))
				return "";

			if (type == typeof(string))
				return "\"\"";

			if (type == typeof(bool))
				return "false";

			if (type == typeof(Guid))
				return "Guid.Empty";

			if (type == typeof(int) ||
				type == typeof(long) ||
				type == typeof(short) ||
				type == typeof(byte) ||
				type == typeof(uint) ||
				type == typeof(ulong) ||
				type == typeof(ushort) ||
				type == typeof(sbyte))
			{
				return "0";
			}

			if (type == typeof(float))
				return "0.0f";

			if (type == typeof(double))
				return "0.0";

			if (type == typeof(decimal))
				return "0.0m";

			if (type == typeof(DateTime))
				return "DateTime.MinValue";

			if (type == typeof(Task))
				return "Task.CompletedTask";

			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>))
			{
				Type inner = type.GetGenericArguments()[0];
				return $"Task.FromResult({GetDefaultReturnExpression(inner)})";
			}

			if (!type.IsValueType || Nullable.GetUnderlyingType(type) != null)
				return "null";

			return $"default({GetFriendlyTypeName(type)})";
		}

		private static void EmitDescriptionComment(StringBuilder sb, MemberInfo member, int tabs)
		{
			var desc = member.GetCustomAttribute<DescriptionAttribute>();
			if (desc == null || string.IsNullOrWhiteSpace(desc.Description))
				return;

			string prefix = new string('\t', tabs);

			sb.AppendLine($"{prefix}// {desc.Description}");
		}

		private static string GetFriendlyTypeName(Type type)
		{
			if (type == typeof(void)) return "void";
			if (type == typeof(string)) return "string";
			if (type == typeof(bool)) return "bool";
			if (type == typeof(int)) return "int";
			if (type == typeof(long)) return "long";
			if (type == typeof(short)) return "short";
			if (type == typeof(byte)) return "byte";
			if (type == typeof(uint)) return "uint";
			if (type == typeof(ulong)) return "ulong";
			if (type == typeof(ushort)) return "ushort";
			if (type == typeof(sbyte)) return "sbyte";
			if (type == typeof(float)) return "float";
			if (type == typeof(double)) return "double";
			if (type == typeof(decimal)) return "decimal";
			if (type == typeof(object)) return "object";

			Type? nullable = Nullable.GetUnderlyingType(type);
			if (nullable != null)
				return GetFriendlyTypeName(nullable) + "?";

			if (type.IsGenericType)
			{
				string name = type.Name;
				int tick = name.IndexOf('`');
				if (tick >= 0)
					name = name[..tick];

				string args = string.Join(", ",
					type.GetGenericArguments().Select(GetFriendlyTypeName));

				return $"{name}<{args}>";
			}

			return type.FullName?.Replace("+", ".") ?? type.Name;
		}

		public static string SanitizeIdentifier(string value, string fallback)
		{
			if (string.IsNullOrWhiteSpace(value))
				return fallback;

			var sb = new StringBuilder();

			foreach (char c in value)
			{
				if (char.IsLetterOrDigit(c) || c == '_')
					sb.Append(c);
			}

			if (sb.Length == 0)
				return fallback;

			if (!char.IsLetter(sb[0]) && sb[0] != '_')
				sb.Insert(0, '_');

			return sb.ToString();
		}

		private static string Escape(string value)
		{
			return value
				.Replace("\\", "\\\\")
				.Replace("\"", "\\\"");
		}
	}
}
