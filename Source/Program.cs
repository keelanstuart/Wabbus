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
			if (!EnsureWingetIsPresent())
				return;

			if (!CaptureSession.InitializeSystem())
			{
				MessageBox.Show(
					"Wabbus is already running!",
					"Wabbus",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			ApplicationConfiguration.Initialize();
			Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			ShowSplash();

			EnsureFFMPEGIsPresent();
			_settings = Settings.LoadOrCreate();
			if (_settings._first_run)
			{
				_settings.SettingsVisible = true;
				MessageBox.Show("Welcome to Wabbus, a whole new way to frictionlessly capture context, helping you test more efficiently!\n\rI'll open the settings dialog for you... try changing the Target Window Title.");
			}

			TrayContext.SetConsoleVisible(_settings.ConsoleVisible);

			// Load enabled plugins now
			foreach (var plugin in _settings.Plugins)
			{
				if (plugin.Enabled)
					_pluginManager.LoadPlugin(plugin.Path);
			}

			Application.Run(_trayContext = new TrayContext());

			CaptureSession.ShutdownSystem();
		}

		private static void ShowSplash()
		{
			using var splash = new SplashScreen
			{
				FadeIntervalMs = 25,
				FadeStep = 0.08,
				HoldDurationMs = 1200,
				SplashImage = Properties.Resources.Image_Splash
			};

			Application.Run(splash);
		}

		public static bool EnsureWingetIsPresent()
		{
			bool winget_present = true;

			Application.UseWaitCursor = true;

			try
			{
				Process.Start("winget", "--version");
				// winget exists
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

			bool ffmpeg_present = Helper.IsWingetPackageInstalled("Gyan.FFmpeg");

			if (!ffmpeg_present)
			{
				if (MessageBox.Show(
					"Video capture requires ffmpeg. Install missing component now?",
					"Wabbus Video Capture Requirement", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					if (!ffmpeg_present)
						Helper.RunProcessAndWait("winget", "install ffmpeg");

					ret = Helper.IsWingetPackageInstalled("ggml.ffmpegcpp");
					if (!ret)
						MessageBox.Show("FFMPEG install failed!", "Wabbus Video Capture Issue", MessageBoxButtons.OK);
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

			bool llama_present = Helper.IsWingetPackageInstalled("ggml.llamacpp");
			bool phi3_present = File.Exists(Program._settings.SummarizationModel);

			if (!llama_present || !phi3_present)
			{
				if (MessageBox.Show(
					"Summarization requires llama.cpp and the phi-3 instructional LLM model. Install missing components now?",
					"Wabbus Summarization Requirements", MessageBoxButtons.YesNo) == DialogResult.Yes)
				{
					if (!llama_present)
						Helper.RunProcessAndWait("winget", "install llama.cpp");

					if (!phi3_present)
						Helper.RunProcessAndWait("curl",
							$"-L -o \"{Program._settings.SummarizationModel}\" " +
							"https://huggingface.co/microsoft/Phi-3-mini-4k-instruct-gguf/resolve/main/Phi-3-mini-4k-instruct-q4.gguf?download=true");

					llama_present = Helper.IsWingetPackageInstalled("ggml.llamacpp");
					phi3_present = File.Exists("Phi-3-mini-4k-instruct-q4.gguf");

					ret = llama_present && phi3_present;
					if (!ret)
						MessageBox.Show("Llama.cpp + Phi-3 install failed!", "Wabbus Summarization Issue", MessageBoxButtons.OK);
				}
			}

			Application.UseWaitCursor = false;

			return ret;
		}
	}
}
