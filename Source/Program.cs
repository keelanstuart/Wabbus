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
using System.Diagnostics;
using System.IO.Packaging;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wabbus
{
	public sealed record StartupTask(string TaskName, Func<CancellationToken, Task> RunAsync);

	internal static class Program
	{
		public static Settings _settings = new Settings();

		public static TrayContext? _trayContext;

		public static PluginManager _pluginManager { get; } = new PluginManager();

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			ApplicationConfiguration.Initialize();
			Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			if (!CaptureSession.InitializeSystem())
			{
				MessageBox.Show(
					"Wabbus is already running!",
					"Wabbus",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			CancellationTokenSource cts = new CancellationTokenSource();

			var startupTimer = new Stopwatch();
			var minimumSplashTime = TimeSpan.FromSeconds(3.0);

			var startupTasks = new[]
			{
				new StartupTask("Starting Wabbus...", ct =>
				{
					startupTimer.Start();
					return Task.CompletedTask;
				}),

				new StartupTask("Loading settings...", ct =>
					Task.Run(() => Program._settings = Settings.LoadOrCreate(), ct)),

				new StartupTask("Checking prerequisites...", ct =>
					Task.Run(() => EnsureWingetIsPresent(), ct)),

				new StartupTask("Checking optional components...", ct =>
					Task.Run(() =>
					{
						EnsureFFMPEGIsPresent();
						EnsureSummarizationComponentsArePresent();
					}, ct)),

				new StartupTask("Loading plugins...", ct =>
					Task.Run(() =>
					{
						foreach (var plugin in _settings.Plugins)
							if (plugin.Enabled)
								_pluginManager.LoadPlugin(plugin.Path);
					}, ct)),

				new StartupTask("Initializing database...", ct =>
					Task.Run(() => Db.Init(Program._settings.DatabasePath()), ct)),

				new StartupTask("Reticulating splines...", async ct =>
				{
					var remaining = minimumSplashTime - startupTimer.Elapsed;
					if (remaining > TimeSpan.Zero)
						await Task.Delay(remaining, ct);
				}),
			};

			SplashScreen.ShowWhileDoing(startupTasks, cts.Token);

			if (_settings._first_run)
				_settings.SettingsVisible = true;

			TrayContext.SetConsoleVisible(_settings.ConsoleVisible);

			Application.Run(_trayContext = new TrayContext());

			CaptureSession.ShutdownSystem();
		}

		public static bool EnsureWingetIsPresent()
		{
			bool winget_present = true;

			Application.UseWaitCursor = true;

			try
			{
				var pi = new ProcessStartInfo()
				{
					FileName = "winget",
					Arguments = "--version",
					CreateNoWindow = true
				};

				Process.Start(pi);
				// winget exists if no execption is thrown
			}
			catch
			{
				// winget missing
				winget_present = false;
			}

			if (!winget_present)
			{
				if (MessageBox.Show(
					"Wabbus relies on WinGet to install dependencies.\r\nYou will need to install it yourself.\r\n\r\n" +
					"Would you like to go to https://learn.microsoft.com/en-us/windows/package-manager/winget/?\r\n\r\nWabbus will close, either way.",
					"WinGet Missing", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					using var p = new Process();

					p.StartInfo = new ProcessStartInfo
					{
						FileName = "https://learn.microsoft.com/en-us/windows/package-manager/winget/",
						UseShellExecute = true
					};

					p.Start();
				}
			}

			Application.UseWaitCursor = false;

			return winget_present;
		}

		public static bool EnsureFFMPEGIsPresent()
		{
			bool ret = false;

			Application.UseWaitCursor = true;

			Func<bool> ffmpeg_present = () =>
			{
				bool lret = true;
				try
				{
					var pi = new ProcessStartInfo()
					{
						FileName = "ffmpeg",
						Arguments = "-version",
						CreateNoWindow = true
					};

					Process.Start(pi);
					// ffmpeg exists if no execption is thrown
				}
				catch
				{
					// ffmpeg missing
					lret = false;
				}

				return lret;
			};

			if (!ffmpeg_present())
			{
				if (MessageBox.Show(
					"Video capture requires FFMpeg. Install missing component now?",
					"Wabbus Video Capture Requirement", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					Helper.RunProcessAndWait("winget", "install ffmpeg");

					ret = Helper.IsWingetPackageInstalled("Gyan.FFmpeg");
					if (!ret)
						MessageBox.Show("FFMpeg install failed!", "Wabbus Video Capture Issue", MessageBoxButtons.OK);
				}
			}

			Application.UseWaitCursor = false;

			return true;
		}

		public static bool EnsureSummarizationComponentsArePresent()
		{
			// summarization is only available if:
			//  - llama.cpp is installed
			//  - the phi-3 instructional model is present
			// so check those... install if they're not there (and the user says it's ok)

			bool ret = false;

			Application.UseWaitCursor = true;

			Func<bool> llama_cpp_present = () =>
			{
				bool lret = true;
				try
				{
					var pi = new ProcessStartInfo()
					{
						FileName = "llama-cli",
						Arguments = "--help",
						CreateNoWindow = true
					};

					Process.Start(pi);
					// llama.cpp exists if no execption is thrown
				}
				catch
				{
					// llama.cpp missing
					lret = false;
				}

				return lret;
			};

			bool llama_present = llama_cpp_present();
			bool phi3_present = File.Exists(Program._settings.SummarizationModel);
			ret = llama_present && phi3_present;

			if (!ret)
			{
				if (MessageBox.Show(
					"Summarization requires llama.cpp and the phi-3 instructional LLM model. Install missing components now?",
					"Wabbus Summarization Requirements", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					if (!llama_present)
						Helper.RunProcessAndWait("winget", "install llama.cpp");

					if (!phi3_present)
					{
						Helper.RunProcessAndWait("curl",
							$"-L -o \"{Program._settings.SummarizationModel}\" " +
							"https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf?download=true");

						phi3_present = File.Exists(Program._settings.SummarizationModel);
					}

					ret = Helper.IsWingetPackageInstalled("ggml.llamacpp") && phi3_present;
					if (!ret)
						MessageBox.Show("Llama.cpp + Phi-3 install failed!", "Wabbus Summarization Issue", MessageBoxButtons.OK);
				}
			}

			Application.UseWaitCursor = false;

			return ret;
		}
	}
}
