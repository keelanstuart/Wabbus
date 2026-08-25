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
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime;
using System.Threading.Tasks;
using System.Windows.Automation;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Wabbus
{

	public sealed class TrayContext : ApplicationContext
	{
		private NotifyIcon _tray;
		private ContextMenuStrip _menu;
		private bool _exiting = false;

		private ActionPanel _actionPanel;
		private ReportBrowser _reportBrowser;
		private About? _aboutDlg = null;
		private SettingsDlg? _settingsDlg = null;

		private ToolStripMenuItem? _miToggleActionPanel = null;
		private ToolStripMenuItem? _miToggleReportBrowser = null;
		private ToolStripMenuItem? _miSetOutputFolder = null;
		private static bool _consoleInitialized = false;

		public bool MenuVisible()
		{
			return _menu.Visible;
		}

		public TrayContext()
		{
			Db.Init(Program._settings.DatabasePath());

			if (Program._settings.SettingsVisible)
				OpenSettingsDialog();

			_reportBrowser = new ReportBrowser(onUserClose: () =>
			{
				// Called when user clicks X on the browser. Minimize is handled by
				// the form itself and should not flow through this path.
				SetBrowserVisible(false);
			});
			SetBrowserVisible(Program._settings.ReportBrowserVisible);

			_actionPanel = new ActionPanel();
			SetActionPanelVisible(Program._settings.ActionPanelVisible);

			_menu = BuildContextMenu();

			var assembly = Assembly.GetExecutingAssembly();
			var ico_stream = assembly.GetManifestResourceStream("Wabbus.Wabbus.ico");

			_tray = new NotifyIcon
			{
				Icon = (ico_stream == null) ? SystemIcons.Application : new Icon(ico_stream),
				Visible = true,
				Text = "Wabbus",
				ContextMenuStrip = _menu
			};
		}

		private string strToggleActionPanel = "Toggle Action Panel";
		private string strToggleReportBrowser = "Toggle Report Browser";

		private ContextMenuStrip BuildContextMenu()
		{
			var menu = new ContextMenuStrip();

			_miToggleActionPanel = new ToolStripMenuItem(strToggleActionPanel)
			{
				CheckOnClick = true,
				Checked = Program._settings.ActionPanelVisible
			};

			_miToggleActionPanel?.CheckedChanged += (_, __) =>
			{
				SetActionPanelVisible(_miToggleActionPanel.Checked);
			};

			_miToggleReportBrowser = new ToolStripMenuItem(strToggleReportBrowser)
			{
				CheckOnClick = true,
				Checked = Program._settings.ReportBrowserVisible
			};

			_miToggleReportBrowser?.CheckedChanged += (_, __) =>
			{
				SetBrowserVisible(_miToggleReportBrowser.Checked);
			};

			var toggleConsole = new ToolStripMenuItem("Toggle Debug Console")
			{
				CheckOnClick = true,
				Checked = Program._settings.ConsoleVisible
			};

			toggleConsole.CheckedChanged += (_, __) =>
			{
				SetConsoleVisible(toggleConsole.Checked);
			};

			var settings = new ToolStripMenuItem("Settings...", null, (_, __) =>
			{
				OpenSettingsDialog();

				Program._settings.SettingsVisible = true;
				Program._settings.Save();
			});

			_miSetOutputFolder = new ToolStripMenuItem("Output folder", null);
			BuildOutputHistory();

			var about = new ToolStripMenuItem("About...", null, (_, __) =>
			{
				if (_aboutDlg == null)
					_aboutDlg = new About(this);
				_aboutDlg.Show();
				_aboutDlg.BringToFront();
			});

			var exit = new ToolStripMenuItem("Exit", null, (_, __) => ExitApp());

			if (_miToggleActionPanel != null)
				menu.Items.Add(_miToggleActionPanel);
			if (_miToggleReportBrowser != null)
				menu.Items.Add(_miToggleReportBrowser);
			menu.Items.Add(toggleConsole);
			menu.Items.Add(new ToolStripSeparator());
			menu.Items.Add(settings);
			menu.Items.Add(_miSetOutputFolder);
			menu.Items.Add(new ToolStripSeparator());
			menu.Items.Add(about);
			menu.Items.Add(exit);

			return menu;
		}

		public void BuildOutputHistory()
		{
			_miSetOutputFolder?.DropDownItems.Clear();

			var curOutputFolder = _miSetOutputFolder?.DropDownItems.Add("[OPEN CURRENT] - " + Program._settings.OutputRoot);
			curOutputFolder?.Click += (_, __) => OpenOutputFolder();

			var browseOutputFolder = _miSetOutputFolder?.DropDownItems.Add("Browse for output folder...");
			browseOutputFolder?.Click += (_, __) =>
			{
				using (var dialog = new FolderBrowserDialog())
				{
					dialog.Description = "Select output directory";
					dialog.UseDescriptionForTitle = true;

					if (Directory.Exists(Program._settings.OutputRoot))
					{
						dialog.SelectedPath = Program._settings.OutputRoot;
					}

					if (dialog.ShowDialog() == DialogResult.OK)
					{
						_reportBrowser.ApplyOutputRoot(dialog.SelectedPath);
					}
				}
				;
			};

			var history = Program._settings.OutputRootHistory;
			if ((history != null) && (history.Count != 0))
			{
				_miSetOutputFolder?.DropDownItems.Add(new ToolStripSeparator());

				foreach (var path in history)
				{
					if (path == Program._settings.OutputRoot)
						continue;

					var menuItem = new ToolStripMenuItem(path);
					menuItem.Click += (_, __) =>
					{
						_reportBrowser.ApplyOutputRoot(path);
					};

					_miSetOutputFolder?.DropDownItems.Add(menuItem);
				}
			}
		}

		public void CloseAboutDialog()
		{
			if (_aboutDlg != null)
				_aboutDlg = null;
		}

		public void OpenSettingsDialog()
		{
			if (_settingsDlg == null)
				_settingsDlg = new SettingsDlg(this);

			_settingsDlg.Show();
			_settingsDlg.BringToFront();
		}

		public void CloseSettingsDialog()
		{
			if (_settingsDlg != null)
				_settingsDlg = null;

			Program._settings.SettingsVisible = false;
			Program._settings.Save();
		}

		private void OpenOutputFolder()
		{
			try
			{
				Directory.CreateDirectory(Program._settings.OutputRoot);
				Process.Start(new ProcessStartInfo
				{
					FileName = Program._settings.OutputRoot,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				_tray.ShowBalloonTip(50, "Error", ex.Message, ToolTipIcon.Error);
			}
		}

		private void ExitApp()
		{
			_exiting = true;

			_reportBrowser.Close();
			_actionPanel.Close();

			_tray.Visible = false;
			_tray.Dispose();
			ExitThread();
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				_tray.Dispose();
				_menu.Dispose();
				_actionPanel.Dispose();
				_reportBrowser.Dispose();
			}

			base.Dispose(disposing);
		}

		private void SetBrowserVisible(bool visible)
		{
			_reportBrowser.Visible = visible;
			if (_exiting)
				return;

			if (Program._settings.ReportBrowserVisible != visible)
			{
				Program._settings.ReportBrowserVisible = visible;
				Program._settings.Save();
			}

			_miToggleReportBrowser?.Checked = visible;

			if (visible)
				_reportBrowser.BringToFront();
		}

		private void SetActionPanelVisible(bool visible)
		{
			_actionPanel.Visible = visible;
			if (_exiting)
				return;

			if (Program._settings.ActionPanelVisible != visible)
			{
				Program._settings.ActionPanelVisible = visible;
				Program._settings.Save();
			}

			_miToggleActionPanel?.Checked = visible;

			if (visible)
				_actionPanel.BringToFront();
		}

		public static void SetConsoleVisible(bool visible)
		{
			if (visible)
			{
				if (!_consoleInitialized)
				{
					Win32.AllocConsole();

					// Hook stdout/stderr
					var stdOut = Console.OpenStandardOutput();
					var stdErr = Console.OpenStandardError();

					Console.SetOut(new StreamWriter(stdOut) { AutoFlush = true });
					Console.SetError(new StreamWriter(stdErr) { AutoFlush = true });

					_consoleInitialized = true;
				}

				var handle = Win32.GetConsoleWindow();
				if (handle != IntPtr.Zero)
					Win32.ShowWindow(handle, Win32.SW_SHOW);
			}
			else if (_consoleInitialized)
			{
				var handle = Win32.GetConsoleWindow();
				if (handle != IntPtr.Zero)
					Win32.ShowWindow(handle, Win32.SW_HIDE);
			}

			if (Program._settings.ConsoleVisible != visible)
			{
				Program._settings.ConsoleVisible = visible;
				Program._settings.Save();
			}
		}

		public static bool ConsoleVisible()
		{
			return (_consoleInitialized && (Win32.GetConsoleWindow() != IntPtr.Zero));
		}

		public static void ShowBalloonTip(string text, ToolTipIcon icon = ToolTipIcon.None, int timeout_seconds = 2)
		{
			Program._trayContext?._tray.ShowBalloonTip(timeout_seconds, "Wabbus", text, icon);
		}
	}

}