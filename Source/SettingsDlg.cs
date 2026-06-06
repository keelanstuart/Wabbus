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
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime;
using System.Text;
using System.Windows.Forms;

namespace Wabbus
{
	public partial class SettingsDlg : Form
	{
		private TrayContext? _context = null;

		public sealed class PluginSettingsRow
		{
			private string _source = "";

			public PluginSettingsRow(string source)
			{
				_source = source;
			}

			public bool Enabled
			{
				get
				{
					return (Program._settings.PluginEnabled(Program._settings.PluginIndex(_source)));
				}
			}

			public string Loaded
			{
				get
				{
					PluginManager.PluginInfo? pi = Program._pluginManager.FindPluginByPath(_source) ?? null;
					return ((pi != null) && pi.IsLoaded) ? "✔" : "✖";
				}
			}

			public string Source
			{
				get => _source;
			}

			public string ShortSource
			{
				get => Path.GetFileName(_source);
			}

			public string Name
			{
				get
				{
					PluginManager.PluginInfo? pi = Program._pluginManager.FindPluginByPath(Source) ?? null;
					return (pi != null) ? pi.Name : "";
				}
			}
		}

		private readonly BindingList<PluginSettingsRow> _pluginRows = new();

		private enum ListPluginCellIndex
		{
			Enabled = 0,
			Loaded,
			Path,
			Name,
			Reload,
			Edit
		}

		public SettingsDlg(TrayContext context)
		{
			_context = context;

			InitializeComponent();

			textBoxWindowTitle.Text = Program._settings.TargetWindowTitle;
			checkBoxSTT.Checked = Program._settings.EnableTextToSpeech;
			textBoxSTTModel.Text = Program._settings.LanguageModel;
			panelSTT.Enabled = checkBoxSTT.Checked;

			// avoid slow validation of summarization by assigning the CheckChanged
			// handler after using the settings value on it
			checkBoxSummarize.Checked = Program._settings.EnableSummarization;
			checkBoxSummarize.CheckedChanged += checkBoxSummarize_CheckedChanged;

			BuildTargetWindowTitleList();

			textBoxWindowTitle.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			textBoxWindowTitle.AutoCompleteSource = AutoCompleteSource.ListItems;

			textBoxWindowTitle.SelectionChangeCommitted += (_, __) =>
			{
				var selectedText = textBoxWindowTitle.GetItemText(textBoxWindowTitle.SelectedItem);
				if (!string.IsNullOrEmpty(selectedText))
				{
					Program._settings.TargetWindowTitle = selectedText;
					textBoxWindowTitle.Text = selectedText;
					BuildTargetWindowTitleList();
					Program._settings.Save();
				}
			};

			textBoxWindowTitle.KeyDown += (_, e) =>
			{
				if ((e.KeyCode == Keys.Enter))
				{
					if (!string.IsNullOrEmpty(textBoxWindowTitle.Text))
					{
						Program._settings.TargetWindowTitle = textBoxWindowTitle.Text;
						e.SuppressKeyPress = true;
						BuildTargetWindowTitleList();
						Program._settings.Save();
					}
					else
						textBoxWindowTitle.Text = Program._settings.TargetWindowTitle;
				}
			};

			textBoxWindowTitle.Leave += (_, __) =>
			{
				if (!string.IsNullOrEmpty(textBoxWindowTitle.Text))
				{
					Program._settings.TargetWindowTitle = textBoxWindowTitle.Text;
					BuildTargetWindowTitleList();
					Program._settings.Save();
				}
				else
					textBoxWindowTitle.Text = Program._settings.TargetWindowTitle;
			};

			// fill out the initial contents of the plugin list
			_pluginRows.Clear();

			foreach (var p in Program._settings.Plugins)
			{
				_pluginRows.Add(new PluginSettingsRow(p.Path));
			}

			ColEnabled.DataPropertyName = nameof(PluginSettingsRow.Enabled);

			ColLoaded.DataPropertyName = nameof(PluginSettingsRow.Loaded);
			ColLoaded.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

			ColSource.DataPropertyName = nameof(PluginSettingsRow.ShortSource);

			ColName.DataPropertyName = nameof(PluginSettingsRow.Name);

			ColReload.Text = "↻";
			ColReload.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			ColReload.DefaultCellStyle.Padding = new Padding(2);
			ColReload.UseColumnTextForButtonValue = true;

			ColEdit.Text = "✏";
			ColEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			ColEdit.DefaultCellStyle.Padding = new Padding(2);
			ColEdit.UseColumnTextForButtonValue = true;

			listPlugins.CellClick += ListPlugins_CellClick;
			listPlugins.CellContentClick += ListPlugins_CellContentClick;
			listPlugins.CellToolTipTextNeeded += ListPlugins_CellToolTipTextNeeded;
			listPlugins.SelectionChanged += ListPlugins_SelectionChanged;
			listPlugins.CurrentCellDirtyStateChanged += (_, __) =>
			{
				if (listPlugins.IsCurrentCellDirty)
					listPlugins.CommitEdit(DataGridViewDataErrorContexts.Commit);
			};

			listPlugins.AutoGenerateColumns = false;
			listPlugins.DataSource = _pluginRows;

			buttonRemovePlugin.Enabled = false;
		}

		private void ListPlugins_SelectionChanged(object? sender, EventArgs e)
		{
			buttonRemovePlugin.Enabled = (listPlugins.SelectedRows.Count > 0);
		}

		private void ListPlugins_CellContentClick(object? sender, DataGridViewCellEventArgs e)
		{
			if ((e.RowIndex < 0) || (e.RowIndex >= listPlugins.Rows.Count))
				return;

			switch (e.ColumnIndex)
			{
				case (int)ListPluginCellIndex.Enabled:
					{
						var row = _pluginRows[e.RowIndex];
						int pi = Program._settings.PluginIndex(row.Source);

						if (pi < 0)
							break;

						bool currentlyEnabled = Program._settings.PluginEnabled(pi);
						Program._settings.EnablePlugin(pi, !currentlyEnabled);
						Program._settings.Save();

						listPlugins.Refresh();
						break;
					}

				case (int)ListPluginCellIndex.Reload:
					Program._pluginManager.ReloadPlugin(_pluginRows[e.RowIndex].Source);
					listPlugins.Refresh();
					break;

				case (int)ListPluginCellIndex.Edit:
					Process.Start(new ProcessStartInfo
					{
						FileName = _pluginRows[e.RowIndex].Source,
						UseShellExecute = true
					});
					break;
			}
		}

		private void ListPlugins_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
		{
			if ((e.RowIndex < 0) || (e.RowIndex >= listPlugins.Rows.Count))
				return;

			switch ((ListPluginCellIndex)e.ColumnIndex)
			{
				case ListPluginCellIndex.Path:
					e.ToolTipText = _pluginRows[e.RowIndex].Source;
					break;

				case ListPluginCellIndex.Reload:
					e.ToolTipText = "Reload plugin";
					break;

				case ListPluginCellIndex.Edit:
					e.ToolTipText = "Edit plugin source";
					break;
			}
		}

		private void ListPlugins_CellClick(object? sender, DataGridViewCellEventArgs e)
		{
		}

		private void BuildTargetWindowTitleList()
		{
			textBoxWindowTitle.Items.Clear();
			foreach (var title in Program._settings.TargetWindowTitleHistory)
			{
				if (!string.IsNullOrEmpty(title) && (title != textBoxWindowTitle.Text))
					textBoxWindowTitle.Items.Add(title);
			}
		}

		private void checkBoxSTT_CheckedChanged(object sender, EventArgs e)
		{
			panelSTT.Enabled = checkBoxSTT.Checked;
			Program._settings.EnableTextToSpeech = checkBoxSTT.Checked;
			Program._settings.Save();
		}

		private void buttonClose_Click(object sender, EventArgs e)
		{
			_context?.CloseSettingsDialog();
			Close();
		}

		private void SettingsDlg_FormClosed(object sender, FormClosedEventArgs e)
		{
			_context?.CloseSettingsDialog();
		}

		private void buttonAddPlugin_Click(object sender, EventArgs e)
		{
			using var dialog = new OpenFileDialog();
			dialog.InitialDirectory = Path.Combine(
				Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wabbus"),
				"Plugins");
			dialog.Filter = "C# source files (*.cs)|*.cs|All files (*.*)|*.*";
			dialog.FilterIndex = 1;
			dialog.RestoreDirectory = true;
			dialog.Multiselect = true;

			if (dialog.ShowDialog() == DialogResult.OK)
			{
				listPlugins.ClearSelection();

				foreach (string plugpath in dialog.FileNames)
				{
					Program._settings.AddPlugin(plugpath, false);

					PluginSettingsRow r = new PluginSettingsRow(plugpath);
					_pluginRows.Add(r);
				}

				Program._settings.Save();
			}
		}

		private void buttonRemovePlugin_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Do you really want to remove the selected plugin(s)?", "Confirm Plugin Removal", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				for (int i = listPlugins.SelectedRows.Count - 1; i >= 0; i--)
				{
					PluginSettingsRow? d = listPlugins.SelectedRows[i].DataBoundItem as PluginSettingsRow;
					if (d == null)
						continue;

					int index = Program._settings.PluginIndex(d.Source);
					if (index >= 0)
						Program._settings.RemovePlugin(index);

					listPlugins.Rows.RemoveAt(listPlugins.SelectedRows[i].Index);
				}

				listPlugins.ClearSelection();
				Program._settings.Save();
			}
		}

		private void buttonPluginWizard_Click(object sender, EventArgs e)
		{
			PluginWizardDlg dlg = new();
			dlg.Show();
		}

		private void checkBoxSummarize_CheckedChanged(object? sender, EventArgs e)
		{
			if (checkBoxSummarize.Checked)
			{
				// if the user checked the box, we need to make sure the feature is available...
				if (!Program.EnsureSummarizationComponentsArePresent())
					checkBoxSummarize.Checked = false;
			}

			Program._settings.EnableSummarization = checkBoxSummarize.Checked;
			Program._settings.Save();
		}

		private void textBoxSTTModel_TextChanged(object sender, EventArgs e)
		{
			Program._settings.LanguageModel = textBoxSTTModel.Text;
			Program._settings.Save();
		}

		private static bool IsReasonableTargetWindow(IntPtr hwnd)
		{
			if (!Win32.IsWindowVisible(hwnd))
				return false;

			// Exclude owned/tool/helper windows.
			if (Win32.GetWindow(hwnd, Win32.GW_OWNER) != IntPtr.Zero)
				return false;

			var exStyle = Win32.GetWindowLongPtr(hwnd, Win32.GWL_EXSTYLE).ToInt64();

			if ((exStyle & Win32.WS_EX_TOOLWINDOW) != 0)
				return false;

			// Avoid cloaked UWP / virtual desktop / shell weirdness.
			if (Win32.DwmGetWindowAttribute(hwnd, Win32.DWMWA_CLOAKED, out int cloaked,	sizeof(int)) == 0 && cloaked != 0)
				return false;

			// Require it to have some real on-screen size.
			if (!Win32.GetWindowRect(hwnd, out var rect))
				return false;

			int width = rect.Right - rect.Left;
			int height = rect.Bottom - rect.Top;

			if (width < 100 || height < 60)
				return false;

			return true;
		}

		public sealed record WindowChoice(IntPtr Hwnd, string Title, string ProcessName);

		public static List<WindowChoice> GetOpenWindows()
		{
			var result = new List<WindowChoice>();

			Win32.EnumWindows((hwnd, lParam) =>
			{
				if (!IsReasonableTargetWindow(hwnd))
					return true;

				int length = Win32.GetWindowTextLength(hwnd);
				if (length <= 0)
					return true;

				var sb = new StringBuilder(length + 1);
				Win32.GetWindowText(hwnd, sb, sb.Capacity);

				string title = sb.ToString().Trim();
				if (string.IsNullOrWhiteSpace(title))
					return true;

				Win32.GetWindowThreadProcessId(hwnd, out uint pid);

				string processName = "";
				try
				{
					processName = Process.GetProcessById((int)pid).ProcessName;
				}
				catch { }

				result.Add(new WindowChoice(hwnd, title, processName));
				return true;

			}, IntPtr.Zero);

			return result
				.OrderBy(w => w.ProcessName)
				.ThenBy(w => w.Title)
				.ToList();
		}

		private void buttonPickWindow_Click(object sender, EventArgs e)
		{
			var windowList = GetOpenWindows();
			if (windowList.Count == 0)
				return;

			var menu = new ContextMenuStrip();

			foreach (var window in windowList)
			{
				var mi = new ToolStripMenuItem(window.Title);
				mi.Click += (s, e) =>
				{
					Program._settings.TargetWindowTitle = mi.Text ?? "";
					textBoxWindowTitle.Text = mi.Text;
				};

				menu.Items.Add(mi);
			}

			menu.Show(buttonPickWindow, new Point(buttonPickWindow.Width / 2, buttonPickWindow.Height / 2));
		}
	}
}
