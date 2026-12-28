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

using Microsoft.VisualBasic.ApplicationServices;
using NAudio.Wave;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Wabbus;
using static System.Net.WebRequestMethods;
using static Wabbus.CaptureSession;

namespace Wabbus
{
	public partial class ReportBrowser : Form
	{
		private event Action? _onUserClose = null;

		private string _lastDatabasePath = "";
		private DateTime _lastDatabaseWriteTime = DateTime.MinValue;

		// related to database watching and loading
		private SemaphoreSlim _loadSemaphore = new(1, 1);
		private CancellationTokenSource? _watchCts;
		private Task? _watchTask;

		private DataGridViewTextBoxColumn _transcriptCol;
		private int _playColIndex;

		private readonly ContextMenuStrip _rowMenu;
		private ToolStripMenuItem _toggleSummaryView;
		private ToolStripMenuItem _summarize;

		// Monotonic version so stale thumbnail tasks from old loads don't update the grid.
		private int _loadVersion = 0;

		// Audio playback
		private WaveOutEvent? _waveOut;
		private AudioFileReader? _audioReader;
		private long? _currentlyPlayingId;

		// Thumbnail cache
		private readonly Dictionary<string, Image> _thumbCache = new(StringComparer.OrdinalIgnoreCase);

		// Columns
		private const string ColID = "ID";
		private const string ColThumb = "Thumbnail";
		private const string ColPlay = "Play";
		private const string ColTranscription = "Transcription";
		private const string ColSummary = "Transcription Summary";
		private const string ColDetails = "Details";

		private BindingList<Report> _rows = new();

		private string _filter = "";

		Button _btnScreenshot;
		Button _btnVideo;

		public ReportBrowser(Action? onUserClose)
		{
			_onUserClose = onUserClose;

			InitializeComponent();

			_btnScreenshot = new Button();
			_btnScreenshot.Name = "ButtonScreenshot";
			_btnScreenshot.Visible = false;
			_btnScreenshot.Size = new Size(24, 24);
			_btnScreenshot.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			_btnScreenshot.Text = "📷";
			ReportGrid.Controls.Add(_btnScreenshot);
			_btnScreenshot.Click += Media_Click;

			_btnVideo = new Button();
			_btnVideo.Name = "ButtonVideo";
			_btnVideo.Visible = false;
			_btnVideo.Size = new Size(24, 24);
			_btnVideo.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			_btnVideo.Text = "🎞️";
			ReportGrid.Controls.Add(_btnVideo);
			_btnVideo.Click += Media_Click;

			ReportGrid.AutoGenerateColumns = false;
			ReportGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;

			BuildOutputFolderList();
			ComboOutputFolder.Text = Program._settings.OutputRoot;

			ComboOutputFolder.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			ComboOutputFolder.AutoCompleteSource = AutoCompleteSource.ListItems;

			// when the contents of the output folder drop-down change, change the output folder
			ComboOutputFolder.SelectionChangeCommitted += (_, __) =>
			{
				var selectedText = ComboOutputFolder.GetItemText(ComboOutputFolder.SelectedItem);
				if (selectedText != null)
					ApplyOutputRoot(selectedText);
			};

			// if the user hit enter on the output edit, change it
			ComboOutputFolder.KeyDown += (_, e) =>
			{
				if (e.KeyCode == Keys.Enter)
				{
					ApplyOutputRoot(ComboOutputFolder.Text);
					e.SuppressKeyPress = true;
					return;
				}
			};

			// if the user changed focus away from the output edit, update the value
			ComboOutputFolder.Leave += (_, __) =>
			{
				ApplyOutputRoot(ComboOutputFolder.Text);
			};

			// we want to capture the enter key on the filter edit
			EditFilter.KeyDown += (_, e) =>
			{
				if (e.KeyCode == Keys.Enter)
				{
					ApplyFilter(EditFilter.Text);
					e.SuppressKeyPress = true;
				}
			};

			// also, if they change focus, update the filter
			EditFilter.Leave += (_, __) =>
			{
				ApplyFilter(EditFilter.Text);
			};

			var idCol = new DataGridViewTextBoxColumn
			{
				Name = ColID,
				HeaderText = ColID,
				DataPropertyName = nameof(Report.Id),
				Width = 40,
				FillWeight = 1,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
				SortMode = DataGridViewColumnSortMode.Automatic,
				Resizable = DataGridViewTriState.False,
			};
			idCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			idCol.DefaultCellStyle.SelectionBackColor = ReportGrid.DefaultCellStyle.BackColor;
			idCol.DefaultCellStyle.SelectionForeColor = ReportGrid.DefaultCellStyle.ForeColor;

			var thumbCol = new DataGridViewImageColumn
			{
				Name = ColThumb,
				HeaderText = ColThumb,
				ImageLayout = DataGridViewImageCellLayout.Zoom,
				Width = 100,
				FillWeight = 2,
				MinimumWidth = 100,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
			};
			thumbCol.DefaultCellStyle.Padding = new Padding(3);

			var playCol = new DataGridViewButtonColumn
			{
				Name = ColPlay,
				HeaderText = ColPlay,
				UseColumnTextForButtonValue = false,
				Width = 37,
				FillWeight = 1,
				Resizable = DataGridViewTriState.False,
			};
			playCol.DefaultCellStyle.Font = new Font("Arial", 13f, FontStyle.Regular);
			playCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
			playCol.DefaultCellStyle.Padding = new Padding(3);

			// Depending on the SummaryView setting, the Transcript column could show the full transcript
			// or the summary, if it exists
			_transcriptCol = new DataGridViewTextBoxColumn
			{
				Name = ColTranscription,
				HeaderText = Program._settings.SummaryView ? ColSummary : ColTranscription,
				DataPropertyName = Program._settings.SummaryView ? nameof(Report.Summary) : nameof(Report.Transcript),
				FillWeight = 50,
				MinimumWidth = 200,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
			};
			_transcriptCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
			_transcriptCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
			_transcriptCol.DefaultCellStyle.Padding = new Padding(4, 8, 4, 8);

			var detailsCol = new DataGridViewTextBoxColumn
			{
				Name = ColDetails,
				HeaderText = ColDetails,
				DataPropertyName = nameof(Report.Details),
				FillWeight = 30,
				MinimumWidth = 150,
				AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
			};
			detailsCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
			detailsCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
			detailsCol.DefaultCellStyle.Padding = new Padding(4, 8, 4, 8);

			ReportGrid.Columns.AddRange(idCol, thumbCol, playCol, _transcriptCol, detailsCol);
			_playColIndex = ReportGrid.Columns.IndexOf(playCol);

			ReportGrid.Focus();

			// set up the thumbnail hover stuff...
			ReportGrid.CellMouseDown += Grid_CellMouseDown;
			ReportGrid.CellMouseEnter += Grid_CellMouseEnter;
			ReportGrid.CellMouseLeave += Grid_CellMouseLeave;
			ReportGrid.CellContentClick += Grid_CellContentClick;
			ReportGrid.CellFormatting += Grid_CellFormatting;
			ReportGrid.CellDoubleClick += Grid_CellDoubleClick;

			// set up the context menu for the DataGrid
			var copy_menu = new ToolStripMenuItem("Copy");
			copy_menu.DropDownItems.Add(new ToolStripMenuItem("Row", null, (_, __) => CopySelectedRowsToClipboard()));
			copy_menu.DropDownItems.Add(new ToolStripMenuItem("Transcript", null, (_, __) => CopySelectedTranscriptsToClipboard()));
			copy_menu.DropDownItems.Add(new ToolStripMenuItem("Summary", null, (_, __) => CopySelectedSummariesToClipboard()));

			_toggleSummaryView = new ToolStripMenuItem("Show Summaries", null, (_, __) => ToggleSummaryView());
			_toggleSummaryView.Checked = Program._settings.SummaryView;

			_summarize = new ToolStripMenuItem("Summarize", null, (_, __) => _ = SummarizeAsync());

			_rowMenu = new ContextMenuStrip();
			_rowMenu.Items.Add(_toggleSummaryView);
			_rowMenu.Items.Add(copy_menu);
			_rowMenu.Items.Add(new ToolStripSeparator());
			_rowMenu.Items.Add(new ToolStripMenuItem("Set Color...", null, (_, __) => SetBGColor()));
			_rowMenu.Items.Add(new ToolStripMenuItem("Clear Color", null, (_, __) => ClearBGColor()));
			_rowMenu.Items.Add(new ToolStripSeparator());
			_rowMenu.Items.Add(new ToolStripMenuItem("Show media for selected row(s)", null, (_, __) => ExploreSelectedMedia()));
			_rowMenu.Items.Add(new ToolStripMenuItem("Open capture folder", null, (_, __) => ExploreDirectory()));
			_rowMenu.Items.Add(new ToolStripSeparator());
			_rowMenu.Items.Add(_summarize);
			_rowMenu.Items.Add(new ToolStripMenuItem("Delete selected row(s)", null, async (_, __) => await DeleteSelectedAsync()));

			_rowMenu.Opening += (_, e) =>
			{
				_summarize.Enabled = Program._settings.EnableSummarization;
			};

			ReportGrid.ContextMenuStrip = _rowMenu;

			UpdateLockButton();
		}

		// rebuilds the contents of the output folder drop-down
		private void BuildOutputFolderList()
		{
			ComboOutputFolder.Items.Clear();
			foreach (var path in Program._settings.OutputRootHistory)
			{
				ComboOutputFolder.Items.Add(path);
			}
		}

		public void UpdateTitle(string path)
		{
			if (!string.Equals(_lastDatabasePath, path, StringComparison.OrdinalIgnoreCase))
			{
				Text = "Wabbus Report Browser (" + path + ")";
				_lastDatabasePath = path;
			}
		}

		public void ApplyOutputRoot(string path)
		{
			path.Trim();

			if (string.IsNullOrWhiteSpace(path))
				return;

			if (string.Compare(path, Program._settings.OutputRoot, true) == 0)
				return;

			Program._settings.OutputRoot = path;
			Program._settings.Save();

			// Refresh the combo items in case history changed.
			BuildOutputFolderList();
			ComboOutputFolder.Text = Program._settings.OutputRoot;
			Program._trayContext?.BuildOutputHistory();

			UpdateTitle(Program._settings.DatabasePath());

			_ = LoadReportsAsync(force: true);
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			// restore the user's preferred location
			var rect = new Rectangle(
				Program._settings.Browser_X,
				Program._settings.Browser_Y,
				Program._settings.Browser_W,
				Program._settings.Browser_H);

			if (Screen.AllScreens.Any(s => s.WorkingArea.IntersectsWith(rect)))
			{
				StartPosition = FormStartPosition.Manual;
				DesktopBounds = rect;

				Location = new Point(
					Program._settings.Browser_X,
					Program._settings.Browser_Y);

				Size = new Size(
					Program._settings.Browser_W,
					Program._settings.Browser_H);
			}
		}

		// this is an async task... LoadReportsAsync will check to see if the db has changed
		private async Task WatchDatabaseAsync(CancellationToken token)
		{
			while (!token.IsCancellationRequested)
			{
				try
				{
					await Task.Delay(1000, token);

					if (!IsHandleCreated || IsDisposed)
						continue;

					BeginInvoke(new Action(async () =>
					{
						if (!IsDisposed)
							await LoadReportsAsync();
					}));
				}
				catch (OperationCanceledException)
				{
					break;
				}
				catch
				{
					// Optional: log it. Don't let the watcher die.
				}
			}
		}

		private void OnReportsChanged()
		{
			if (!IsHandleCreated || IsDisposed)
				return;

			BeginInvoke(new Action(() => { _ = LoadReportsAsync(force: true); }));
		}

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);

			_watchCts = new CancellationTokenSource();
			_watchTask = WatchDatabaseAsync(_watchCts.Token);

			Db.ReportsChanged += OnReportsChanged;

			_ = LoadReportsAsync(force: true);
		}

		protected override void OnFormClosed(FormClosedEventArgs e)
		{
			Db.ReportsChanged -= OnReportsChanged;

			// stop watching the db when we close the window
			_watchCts?.Cancel();
			_watchCts?.Dispose();
			_watchCts = null;

			base.OnFormClosed(e);
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			// save the location to restore later
			SaveNormalBounds();

			// just hide the window if the user clicked the close button - we're not really going away
			if (e.CloseReason == CloseReason.UserClosing)
			{
				_onUserClose?.Invoke();
				e.Cancel = true;
				Hide();
				return;
			}

			base.OnFormClosing(e);
		}

		private void SaveNormalBounds()
		{
			if (WindowState != FormWindowState.Normal)
				return;

			Program._settings.Browser_X = Location.X;
			Program._settings.Browser_Y = Location.Y;
			Program._settings.Browser_W = Size.Width;
			Program._settings.Browser_H = Size.Height;
			Program._settings.Save();
		}

		// check the file time
		private static DateTime GetDatabaseWriteUtcSafe(string dbpath)
		{
			try
			{
				var dbWrite = System.IO.File.Exists(dbpath) ? System.IO.File.GetLastWriteTimeUtc(dbpath) : DateTime.MinValue;
				var walPath = dbpath + "-wal";
				var walWrite = System.IO.File.Exists(walPath) ? System.IO.File.GetLastWriteTimeUtc(walPath) : DateTime.MinValue;
				return dbWrite > walWrite ? dbWrite : walWrite;
			}
			catch
			{
				return DateTime.MinValue;
			}
		}


		public async Task LoadReportsAsync(bool force = false)
		{
			// if minimized, don't update
			if (!Visible || WindowState == FormWindowState.Minimized)
				return;

			// no re-entry if the last load took too long
			if (!await _loadSemaphore.WaitAsync(0))
				return;

			toolStripStatusLabelCount.Text = "";

			try
			{
				string dbPath = Program._settings.DatabasePath();
				DateTime writeTime = GetDatabaseWriteUtcSafe(dbPath);

				if (!force && writeTime <= _lastDatabaseWriteTime)
					return;

				// for the image cache
				int myLoadVersion = Interlocked.Increment(ref _loadVersion);

				// save the currently selected reports by id, then restore them after the reload
				List<long> selectedIds = new();
				foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
				{
					if (selrow.DataBoundItem is Report r)
						selectedIds.Add(r.Id);
				}

				// try to save the scroll position so we can restore it after loading
				int scrollPos = -1;
				if (ReportGrid.Rows.Count > 0)
				{
					try
					{
						scrollPos = ReportGrid.FirstDisplayedScrollingRowIndex;
					}
					catch
					{
						scrollPos = -1;
					}
				}

				// actually query the db
				List<Report> newReports = await Task.Run(() =>
					Db.QueryReports(dbPath, _filter));

				// copy the new rows all at once
				_rows = new BindingList<Report>(newReports);
				ReportGrid.DataSource = _rows;

				// restore scroll position
				if (scrollPos >= 0 && ReportGrid.RowCount > 0)
				{
					int safeScrollPos = Math.Max(0, Math.Min(scrollPos, ReportGrid.RowCount - 1));
					ReportGrid.FirstDisplayedScrollingRowIndex = safeScrollPos;
				}

				// restore the old selected ids if they still exist
				ReportGrid.ClearSelection();
				foreach (DataGridViewRow row in ReportGrid.Rows)
				{
					if (row.DataBoundItem is Report report)
					{
						SetRowColor(row, report.BGColor, false);

						row.Cells[ColPlay].Value = "►";

						if (selectedIds.Contains(report.Id))
							row.Selected = true;
					}
				}

				// update the thumbnails in the background
				foreach (var r in _rows)
					_ = GetThumbnailAsync(r.ScreenshotPath, myLoadVersion);

				_lastDatabasePath = dbPath;
				_lastDatabaseWriteTime = writeTime;

				UpdateTitle(dbPath);
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Load error",
					MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
			finally
			{
				toolStripStatusLabelCount.Text = $"{ReportGrid.Rows.Count} report(s)";
				_loadSemaphore.Release();
			}
		}

		private async Task<Image?> GetThumbnailAsync(string path, int loadVersion)
		{
			if (string.IsNullOrWhiteSpace(path) || !System.IO.File.Exists(path))
				return null;

			if (!_thumbCache.TryGetValue(path, out var thumb))
			{
				thumb = await Task.Run(() =>
				{
					byte[] bytes = System.IO.File.ReadAllBytes(path);
					using var ms = new MemoryStream(bytes);
					using var src = Image.FromStream(ms);
					return src.GetThumbnailImage(120, 70, () => false, IntPtr.Zero);
				});

				_thumbCache[path] = thumb;
			}

			if (ReportGrid.IsHandleCreated)
			{
				ReportGrid.BeginInvoke(new Action(() =>
				{
					// Ignore stale updates from an older load.
					if (loadVersion != _loadVersion)
						return;

					for (int i = 0; i < ReportGrid.Rows.Count; i++)
					{
						if (ReportGrid.Rows[i].DataBoundItem is Report rr &&
							!string.IsNullOrWhiteSpace(rr.ScreenshotPath) &&
							StringComparer.OrdinalIgnoreCase.Equals(rr.ScreenshotPath, path))
						{
							ReportGrid.Rows[i].Cells[ColThumb].Value = thumb;
							ReportGrid.InvalidateRow(i);
						}
					}
				}));
			}

			return thumb;
		}

		private void BrowseOutputFolderButton_Click(object sender, EventArgs e)
		{
			using var dialog = new FolderBrowserDialog
			{
				Description = "Select output directory",
				UseDescriptionForTitle = true
			};

			if (Directory.Exists(ComboOutputFolder.Text))
				dialog.SelectedPath = ComboOutputFolder.Text;

			if (dialog.ShowDialog() == DialogResult.OK)
				ApplyOutputRoot(dialog.SelectedPath);
		}

		private void ClearFilterButton_Click(object sender, EventArgs e)
		{
			EditFilter.Text = "";
			ApplyFilter("");
		}

		private void ApplyFilter(string filter)
		{
			_filter = filter.Trim();
			_ = LoadReportsAsync(force: true);
		}

		private bool IsCurrentlyLocked()
		{
			return System.IO.File.Exists(Program._settings.LockedDatabasePath());
		}

		private void SetLockState(bool ls)
		{
			// we want to lock things up for this user so they can open the database without
			// shutting others out
			if (ls)
			{
			}
			else
			{
			}

			UpdateLockButton();
		}

		private void UpdateLockButton()
		{
			if (IsCurrentlyLocked())
			{
				LockButton.Text = "Ð";
				_toolTip.SetToolTip(LockButton, "Unlock the current database");
				LockButton.BackColor = Color.OrangeRed;
				LockButton.ForeColor = Color.PaleGoldenrod;
			}
			else
			{
				LockButton.Text = "Ï";
				_toolTip.SetToolTip(LockButton, "Lock the current database (see documentation)");
				LockButton.BackColor = SystemColors.Control;
				LockButton.ForeColor = SystemColors.ControlText;
			}
		}

		private void LockButton_Click(object sender, EventArgs e)
		{
			SetLockState(!IsCurrentlyLocked());
		}

		private void ExportButton_Click(object sender, EventArgs e)
		{
			using var dlg = new SaveFileDialog();

			dlg.Title = "Export Wabbus Report";
			dlg.Filter =
				"HTML Files (*.html)|*.html|" +
				"All Files (*.*)|*.*";

			dlg.DefaultExt = "html";
			dlg.AddExtension = true;
			dlg.OverwritePrompt = true;
			dlg.CheckPathExists = true;

			dlg.FileName =
				$"WabbusExport_{DateTime.Now:yyyyMMdd_HHmmss}.html";

			if (dlg.ShowDialog(this) == DialogResult.OK)
			{
				// if there are any rows selected, export only those...
				// ...but export everything if nothing is selected
				IEnumerable<Report> export_rows =
					(ReportGrid.SelectedRows.Count > 0) ?
						ReportGrid.SelectedRows
							.Cast<DataGridViewRow>()
							.Select(r => r.DataBoundItem)
							.OfType<Report>() :
						ReportGrid.Rows
							.Cast<DataGridViewRow>()
							.Select(r => r.DataBoundItem)
							.OfType<Report>();

				Export.Html(export_rows, dlg.FileName);
			}
		}

		// make sure that right-clicking will select the clicked row if it's not selected before bringing up the context menu
		private void Grid_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.Button != MouseButtons.Right || e.RowIndex < 0)
				return;

			if (!ReportGrid.Rows[e.RowIndex].Selected)
			{
				ReportGrid.ClearSelection();
				ReportGrid.Rows[e.RowIndex].Selected = true;
			}

			if (e.ColumnIndex >= 0)
				ReportGrid.CurrentCell = ReportGrid.Rows[e.RowIndex].Cells[e.ColumnIndex];
		}

		private bool MouseOverThumbButtons()
		{
			Point p = ReportGrid.PointToClient(Cursor.Position);

			return (_btnScreenshot.Visible && _btnScreenshot.Bounds.Contains(p)) ||
				   (_btnVideo.Visible && _btnVideo.Bounds.Contains(p));
		}

		// if the mouse enters the space of the thumbnail, start a timer that will pop up a toast selection box
		private void Grid_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0)
				return;

			if (ReportGrid.Columns[e.ColumnIndex].Name == ColThumb)
			{
				int rowidx = e.RowIndex;
				int colidx = e.ColumnIndex;

				var cr = ReportGrid.GetCellDisplayRectangle(colidx, rowidx, true);

				if (ReportGrid.Rows[rowidx].DataBoundItem is not Report r)
					return;

				int m = cr.Top + ((cr.Bottom - cr.Top) / 2);

				_btnScreenshot.Tag = r.ScreenshotPath;
				_btnScreenshot.Enabled = !string.IsNullOrWhiteSpace(r.ScreenshotPath) && System.IO.File.Exists(r.ScreenshotPath);
				_btnScreenshot.Visible = _btnScreenshot.Enabled;
				_btnScreenshot.Location = new Point(cr.Right - _btnScreenshot.Width - 4, m - _btnScreenshot.Height - 2);
				_btnScreenshot.BringToFront();

				_btnVideo.Tag = r.VideoPath;
				_btnVideo.Enabled = !string.IsNullOrWhiteSpace(r.VideoPath) && System.IO.File.Exists(r.VideoPath);
				_btnVideo.Visible = _btnVideo.Enabled;
				_btnVideo.Location = new Point(cr.Right - _btnVideo.Width - 4, m + 2);
				_btnVideo.BringToFront();
			}
		}

		private void Grid_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.ColumnIndex < 0)
				return;

			if (ReportGrid.Columns[e.ColumnIndex].Name == ColThumb)
			{
				if (MouseOverThumbButtons())
					return;

				_btnScreenshot.Visible = false;
				_btnScreenshot.Tag = string.Empty;

				_btnVideo.Visible = false;
				_btnVideo.Tag = string.Empty;
			}
		}

		private void Media_Click(object? sender, EventArgs e)
		{
			if ((sender is Button b) && (b.Tag is string path))
				OpenMedia(path);
		}

		private void OpenMedia(string path)
		{
			try
			{
				Process.Start(new ProcessStartInfo
				{
					FileName = path,
					UseShellExecute = true
				});
			}
			catch (Exception ex)
			{
				MessageBox.Show(this, ex.Message, "Open error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void CopySelectedRowsToClipboard()
		{
			string s = string.Empty;

			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
			{
				if (selrow.DataBoundItem is Report r)
				{
					s +=
						$"Id: {r.Id}\r\n" +
						$"CreationTime: {r.CreationTimeUtc}\r\n" +
						$"Creator: {r.Creator}\r\n" +
						$"WindowTitle: {r.WindowTitle}\r\n" +
						$"Transcript: {r.Transcript}\r\n" +
						$"Audio: {r.AudioPath}\r\n" +
						$"Screenshot: {r.ScreenshotPath}\r\n";

					if (System.IO.File.Exists(r.VideoPath))
						s += $"Video: {r.VideoPath}\r\n";

					s += "\r\n";
				}
			}

			Clipboard.SetText(s);
		}

		private void CopySelectedTranscriptsToClipboard()
		{
			string s = string.Empty;

			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
			{
				if (selrow.DataBoundItem is Report r)
				{
					s += r.Transcript;
					s += "\r\n\r\n";
				}
			}

			Clipboard.SetText(s);
		}

		private void CopySelectedSummariesToClipboard()
		{
			string s = string.Empty;

			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
			{
				if (selrow.DataBoundItem is Report r)
				{
					s += r.Summary;
					s += "\r\n\r\n";
				}
			}

			Clipboard.SetText(s);
		}

		private async Task DeleteSelectedAsync()
		{
			if (ReportGrid.SelectedCells.Count == 0)
				return;

			var confirm = MessageBox.Show(
				this,
				"Delete selected record(s)?\n\nThis will remove it from the database and erase associated media files.",
				"Confirm Deletion",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Warning);

			if (confirm != DialogResult.Yes)
				return;

			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
			{
				if (selrow.DataBoundItem is Report r)
				{
					try
					{
						StopAudioIfPlaying(r.Id);

						System.IO.File.Delete(r.AudioPath);
						System.IO.File.Delete(r.ScreenshotPath);
						System.IO.File.Delete(r.VideoPath);

						await Task.Run(() => Db.DeleteById(Program._settings.DatabasePath(), r.Id));
					}
					catch (Exception ex)
					{
						MessageBox.Show(this, ex.Message, "Delete error", MessageBoxButtons.OK, MessageBoxIcon.Error);
						break;
					}
				}
			}
		}

		private void SetBGColor()
		{
			ColorDialog dlg = new ColorDialog();

			if (dlg.ShowDialog() == DialogResult.OK)
			{
				foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
					SetRowColor(selrow, dlg.Color, true);

				ReportGrid.Refresh();
			}
		}

		private void SetRowColor(DataGridViewRow row, Color color, bool update_db)
		{
			if (row.DataBoundItem is not Report report)
				return;

			report.BGColor = color;

			if (update_db)
				Db.UpdateBGColor(Program._settings.DatabasePath(), report.Id, report.BGColor);

			var style = row.Cells[0].Style;

#if false
			if ((color == Color.Empty) || (color == Color.Transparent))
			{
				// don't indicate selection on the Id column... either show the color or nothing
				style.BackColor = Color.Empty;
				style.ForeColor = Color.Empty;
				style.SelectionBackColor = Color.Empty;
				style.SelectionForeColor = Color.Empty;
			}
			else
			{
				// for improved visibility, adjust the brightness of the text for maximum contrast
				float g = (0.299f * color.R) + (0.587f * color.G) + (0.114f * color.B);
				Color fg = g < (255.0f * 0.50f) ? Color.White : Color.Black;

				style.BackColor = color;
				style.SelectionBackColor = color;
				style.ForeColor = fg;
				style.SelectionForeColor = fg;
			}
#endif

			ReportGrid.InvalidateCell(row.Cells[0]);
		}

		private void ClearBGColor()
		{
			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
				SetRowColor(selrow, Color.Empty, true);

			ReportGrid.Refresh();
		}


		private void ExploreSelectedMedia()
		{
			List<string> files = new List<string>();

			foreach (DataGridViewRow selrow in ReportGrid.SelectedRows)
			{
				if (selrow.DataBoundItem is Report r)
				{
					if (System.IO.File.Exists(r.AudioPath))
						files.Add(r.AudioPath);

					if (System.IO.File.Exists(r.ScreenshotPath))
						files.Add(r.ScreenshotPath);

					if (System.IO.File.Exists(r.VideoPath))
						files.Add(r.VideoPath);
				}
			}

			Helper.ExplorerSelectFiles(files);
		}

		private static void ExploreDirectory()
		{
			Process.Start(new ProcessStartInfo
			{
				FileName = "explorer.exe",
				Arguments = Program._settings.OutputRoot,
				UseShellExecute = false
			});
		}

		private void ToggleSummaryView()
		{
			Program._settings.SummaryView = !Program._settings.SummaryView;
			_transcriptCol.HeaderText = Program._settings.SummaryView ? ColSummary : ColTranscription;
			_transcriptCol.DataPropertyName = Program._settings.SummaryView ? nameof(Report.Summary) : nameof(Report.Transcript);
			_toggleSummaryView.Checked = Program._settings.SummaryView;
		}

		// ---- Manual summarization ----
		private async Task SummarizeAsync()
		{
			var reports = ReportGrid.SelectedRows
				.Cast<DataGridViewRow>()
				.Select(row => row.DataBoundItem)
				.OfType<Report>()
				.ToList();

			foreach (var r in reports)
			{
				if (string.IsNullOrWhiteSpace(r.Transcript))
					continue;

				await System.IO.File.WriteAllTextAsync(r.TranscriptPath, r.Transcript);
				string s = await SpeechToText.Summarizer.TrySummarizeAsync(r.TranscriptPath);
				r.Summary = Helper.CompactLines(s);
				Db.UpdateSummary(Program._settings.DatabasePath(), r.Id, r.Summary);
			}

			ReportGrid.Refresh();
		}

		// ---- Audio playback ----
		private void Grid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
				return;

			if (ReportGrid.Columns[e.ColumnIndex].Name != ColPlay)
				return;

			var row = _rows[e.RowIndex];
			if (string.IsNullOrWhiteSpace(row.AudioPath) || !System.IO.File.Exists(row.AudioPath))
				return;

			if (_currentlyPlayingId == row.Id)
				StopAudio();
			else
				PlayAudio(row.Id, row.AudioPath);

			ReportGrid.InvalidateRow(e.RowIndex);
		}


		private void PlayAudio(long id, string path)
		{
			StopAudio();

			try
			{
				_audioReader = new AudioFileReader(path);
				_waveOut = new WaveOutEvent();
				_waveOut.Init(_audioReader);
				_waveOut.PlaybackStopped += (_, __) =>
				{
					BeginInvoke(new Action(() =>
					{
						StopAudio();
						ReportGrid.Refresh();
					}));
				};

				_currentlyPlayingId = id;
				_waveOut.Play();
				ReportGrid.Refresh();
			}
			catch (Exception ex)
			{
				StopAudio();
				MessageBox.Show(this, ex.Message, "Audio error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void StopAudioIfPlaying(long id)
		{
			if (_currentlyPlayingId == id)
				StopAudio();
		}

		private void StopAudio()
		{
			try { _waveOut?.Stop(); } catch { }
			try { _waveOut?.Dispose(); } catch { }
			try { _audioReader?.Dispose(); } catch { }

			_waveOut = null;
			_audioReader = null;
			_currentlyPlayingId = null;

			ReportGrid.Refresh();
		}

		// needed to update the audio playback button icon...
		private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
				return;

			var row = _rows[e.RowIndex];

			if (e.ColumnIndex == _playColIndex)
			{
				// maybe they deleted the audio?
				var hasAudio = !string.IsNullOrWhiteSpace(row.AudioPath) && System.IO.File.Exists(row.AudioPath);

				e.Value = hasAudio ? (_currentlyPlayingId == row.Id ? "■" : "►") : "—";
				e.CellStyle.ForeColor =
					hasAudio ? SystemColors.ControlText : SystemColors.GrayText;

				e.FormattingApplied = true;
			}
		}

		private void Grid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || e.RowIndex >= _rows.Count)
				return;

			var columnName = ReportGrid.Columns[e.ColumnIndex].Name;

			if (columnName != ColPlay)
			{
				var report = _rows[e.RowIndex];

				if (report._plugin_metadata != null)
				{
					bool failure = false;

					// Go through our metadata and have any loaded plugins that can handle it actually use it
					foreach (var metadata in report._plugin_metadata)
					{
						var plugin = Program._pluginManager.GetPlugin(metadata.Item1);

						// confirm the plugin can handle the data
						if ((plugin != null)
							&& (plugin._plugin != null)
							&& plugin._plugin.CanHandleWindow(report.WindowTitle, 0))
						{
							IntPtr hwnd = Helper.FindTopLevelWindowByPartialTitle(Program._settings.TargetWindowTitle);

							try
							{
								plugin._plugin.UseMetadata(hwnd, metadata.Item2 as string);
							}
#pragma warning disable CS0168
							catch (Exception ex)
							{
								// ...but consider that it could crash
								failure = true;
							}
#pragma warning restore CS0168
						}
					}

					if (failure)
						TrayContext.ShowBalloonTip("One or more plugins failed!", ToolTipIcon.Error);
				}
			}
		}

		private void SettingsButton_Click(object sender, EventArgs e)
		{
			Program._trayContext?.OpenSettingsDialog();
		}

		private void ReportGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
		{
			// I hate all the damn checks for nulls...
			if ((e.RowIndex < 0) ||
				(e.ColumnIndex != 0) ||
				(e.Graphics == null) ||
				(e.CellStyle == null))
				return;

			var row = ReportGrid.Rows[e.RowIndex];
			if (row.DataBoundItem is not Report report)
				return;

			Color bg = report.BGColor;
			if (bg.A == 0)
				bg = e.CellStyle.BackColor;

			using var br = new SolidBrush(bg);
			e.Graphics.FillRectangle(br, e.CellBounds);

			// for improved visibility, adjust the brightness of the text for maximum contrast
			float brightness = (0.299f * bg.R) + (0.587f * bg.G) + (0.114f * bg.B);
			Color fg = brightness < 127f ? Color.White : Color.Black;

			TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue) ?? "",
				e.CellStyle.Font, e.CellBounds, fg,
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

			e.Handled = true;
		}
	}
}