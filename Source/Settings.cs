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

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Wabbus
{

	public sealed class Settings
	{
		private string _targetWindowTitle = "Wabbus Settings";

		public List<string> TargetWindowTitleHistory { get; set; } = new List<string>();

		public string TargetWindowTitle
		{
			get => _targetWindowTitle;
			set
			{
				// if we're settings the target window title, clean it up and add it to
				// the history if it's not already there...

				var newTitle = value?.Trim() ?? "";

				if (string.Equals(_targetWindowTitle, newTitle, StringComparison.OrdinalIgnoreCase))
					return;

				TargetWindowTitleHistory ??= new List<string>();

				var oldTitle = _targetWindowTitle?.Trim() ?? "";

				// eliminate dupes
				TargetWindowTitleHistory.RemoveAll(p =>
					string.Equals(p, oldTitle, StringComparison.OrdinalIgnoreCase));

				// insert at the top
				if (!string.IsNullOrWhiteSpace(oldTitle))
					TargetWindowTitleHistory.Insert(0, oldTitle);

				// only keep 10
				const int MaxHistory = 10;
				if (TargetWindowTitleHistory.Count > MaxHistory)
					TargetWindowTitleHistory.RemoveRange(MaxHistory, TargetWindowTitleHistory.Count - MaxHistory);

				_targetWindowTitle = newTitle;
			}
		}

		public bool EnableTextToSpeech { get; set; } = true;

		public string LanguageModel { get; set; } = @"ggml-small-q8_0.bin";

		public bool EnableSummarization { get; set; } = false;

		public string SummarizationModel => Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"Wabbus",
			"Phi-3-mini-4k-instruct-q4.gguf");

		private string _outputRoot = Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"Wabbus");

		public class PluginInfo
		{
			public string _path = "";
			public bool _enabled = false;

			public string Path { get => _path; set { _path = value; } }
			public bool Enabled { get => _enabled; set { _enabled = value; } }
		}

		private List<PluginInfo> _plugins = new List<PluginInfo>();

		public List<PluginInfo> Plugins { get => _plugins; set { _plugins = value; } }

		public int PluginIndex(string path)
		{
			for (int i = 0; i < _plugins.Count; i++)
				if (string.Compare(_plugins[i].Path, path, true) == 0)
					return i;

			return -1;
		}

		public bool PluginPresent(string path)
		{
			return PluginIndex(path) >= 0;
		}

		public bool PluginEnabled(int index)
		{
			if ((index >= 0) && (index < _plugins.Count))
				return _plugins[index]._enabled;

			return false;
		}

		public void EnablePlugin(int index, bool enable)
		{
			if ((index < 0) || (index >= _plugins.Count))
				return;

			if (_plugins[index]._enabled != enable)
			{
				_plugins[index]._enabled = enable;

				PluginManager.LoadResult lr = PluginManager.LoadResult.Success;

				if (enable)
					lr = Program._pluginManager.LoadPlugin(_plugins[index].Path);
				else
					lr = Program._pluginManager.UnloadPlugin(_plugins[index].Path);
			}
		}

		public bool AddPlugin(string path, bool enable = true)
		{
			if (PluginPresent(path))
				return true;

			PluginInfo p = new PluginInfo();
			p._path = path;
			p._enabled = false;

			_plugins.Add(p);
			EnablePlugin(_plugins.Count - 1, enable);

			return true;
		}

		public void RemovePlugin(int index)
		{
			if ((index < 0) || (index >= _plugins.Count))
				return;

			EnablePlugin(index, false);
			_plugins.RemoveAt(index);
		}

		public List<string> OutputRootHistory { get; set; } = new List<string>();

		public string OutputRoot
		{
			get => _outputRoot;
			set
			{
				if (string.IsNullOrWhiteSpace(value))
					return;

				var cleaned = CleanPath(value);

				if (string.Equals(_outputRoot, cleaned, StringComparison.OrdinalIgnoreCase))
					return;

				_outputRoot = cleaned;

				// Maintain history
				if (OutputRootHistory == null)
					OutputRootHistory = new List<string>();

				OutputRootHistory.RemoveAll(p =>
					string.Equals(p, cleaned, StringComparison.OrdinalIgnoreCase));

				OutputRootHistory.Insert(0, cleaned);

				// history cap
				const int MaxHistory = 10;
				if (OutputRootHistory.Count > MaxHistory)
					OutputRootHistory.RemoveRange(MaxHistory, OutputRootHistory.Count - MaxHistory);

				Db.Init(DatabasePath());
			}
		}

		private static string CleanPath(string path)
		{
			path = path.Trim();

			// Expand %VAR% if present
			path = Environment.ExpandEnvironmentVariables(path);

			// Normalize slashes + resolve relative segments
			path = Path.GetFullPath(path);

			// Remove trailing slash (except root)
			path = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

			return path;
		}

		public bool ActionPanelVisible { get; set; } = false;
		public bool ReportBrowserVisible { get; set; } = false;
		public bool ConsoleVisible { get; set; } = false;
		public int Browser_X { get; set; } = 200;
		public int Browser_Y { get; set; } = 200;
		public int Browser_W { get; set; } = 200;
		public int Browser_H { get; set; } = 200;

		public int ActionPanel_XOfs { get; set; } = 0;

		public int ActionPanel_YOfs { get; set; } = 10;

		public static string SettingsPath => Path.Combine(
			Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
			"Wabbus",
			"wabbus.settings");

		public bool SettingsVisible { get; set; } = true;

		public bool _first_run = false;

		public static Settings LoadOrCreate()
		{
			try
			{
				if (File.Exists(SettingsPath))
				{
					var json = File.ReadAllText(SettingsPath);
					var s = JsonSerializer.Deserialize<Settings>(json);
					if (s != null)
					{
						s.Normalize();

						// make sure that summarization is available before enabling it
						s.EnableSummarization &= Program.EnsureSummarizationComponentsArePresent();

						return s;
					}
				}
			}
			catch
			{
			}

			var created = new Settings();
			created.Normalize();
			created.Save();
			created._first_run = true;

			return created;
		}

		public void Save()
		{
			Normalize();

			string? dir = Path.GetDirectoryName(SettingsPath);
			if (dir != null)
				Directory.CreateDirectory(dir);

			var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
			File.WriteAllText(SettingsPath, json);
		}

		public string DatabasePath()
		{
			return Path.Combine(OutputRoot, "wabbus.reports");
		}

		public string LockedDatabasePath()
		{
			return Path.Combine(OutputRoot, $"wabbus_lockedby_{Environment.UserDomainName}_{Environment.UserName}.reports");
		}

		private void Normalize()
		{
			if (string.IsNullOrWhiteSpace(OutputRoot))
			{
				OutputRoot = Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
					"Wabbus");
			}
		}
	}

}
