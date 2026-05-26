using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime;
using System.Runtime.Intrinsics.Arm;
using System.Security.Policy;
using System.Text;
using System.Windows.Forms;

namespace Wabbus
{

	public partial class ActionPanel : Form
	{
		public float _scale = 1.0f;
		private readonly ButtonImageSet _btnTag;
		private readonly ButtonImageSet _btnVidTag;
		CaptureSession? _activeSession = null;
		private readonly System.Windows.Forms.Timer _repositionTimer;
		public int _btn_side;

		public ActionPanel()
		{
			InitializeComponent();

			_btnTag = new ButtonImageSet(ButtonTag, Properties.Resources.Image_Tag);
			_btnVidTag = new ButtonImageSet(ButtonVideoTag, Properties.Resources.Image_VideoTag);

			uint dpi = Win32.GetDpiForWindow(this.Handle);
			_scale = (float)dpi / 96f;

			_btn_side = Win32.GetSystemMetricsForDpi(Win32.SM_CYCAPTION, (int)dpi);

			_btnTag.ApplyImage(_btn_side, false);
			ButtonTag.Size = new Size(_btn_side, _btn_side);
			toolTipTag.SetToolTip(ButtonTag, "Begin Tag Capture");

			_btnVidTag.ApplyImage(_btn_side, false);
			ButtonVideoTag.Size = new Size(_btn_side, _btn_side);
			toolTipVideoTag.SetToolTip(ButtonVideoTag, "Begin Video Tag Capture");

			ClientSize = new Size(_btn_side * 2 + 2, _btn_side);

			_repositionTimer = new System.Windows.Forms.Timer();
			_repositionTimer.Interval = 100; // ms
			_repositionTimer.Tick += RepositionTimer_Tick;
			_repositionTimer.Start();
		}

		protected override CreateParams CreateParams
		{
			get
			{
				var cp = base.CreateParams;
				cp.ExStyle |= 0x00080000; // WS_EX_LAYERED, so our buttons are alpha'd properly
				return cp;
			}
		}

		private bool PositionWindow()
		{
			if (Program._settings.TargetWindowTitle.Length == 0)
				return false;

			IntPtr hwnd = Helper.FindTopLevelWindowByPartialTitle(Program._settings.TargetWindowTitle);
			if (hwnd == IntPtr.Zero)
				return false;

			if (Win32.IsIconic(hwnd))
				return false;

			if (!Win32.GetWindowRect(hwnd, out Win32.RECT rect))
				return false;

			int dpi = (int)Win32.GetDpiForWindow(hwnd);

			int sysbuttonwidth = Win32.GetSystemMetrics(Win32.SM_CXSIZE);
			int titleheight = Win32.GetSystemMetrics(Win32.SM_CYCAPTION);

			int x = rect.Right - (sysbuttonwidth * 4) - Width + Program._settings.ActionPanel_XOfs;
			int y = rect.Top - ((sysbuttonwidth - titleheight) / 2) + Program._settings.ActionPanel_YOfs;

			IntPtr hwndAtPoint = Helper.GetWindowAtScreenPoint(x - 2, y);
			if (hwndAtPoint != hwnd)
				return false;

			if (Location.X != x || Location.Y != y)
				SetDesktopLocation(x, y);

			// sometimes the topmost flag gets lost... restore it here if we can see we're no longer on top
			hwndAtPoint = Helper.GetWindowAtScreenPoint(x + 1, y + 1);
			if (hwndAtPoint != Handle)
			{
				// if we're the active window process, don't do this...
				IntPtr fghwnd = Win32.GetForegroundWindow();

				Win32.GetWindowThreadProcessId(fghwnd, out uint pid);

				Process proc = Process.GetProcessById((int)pid);

				string processName = proc.ProcessName;

				if (string.Compare(processName, "wabbus", true) != 0)
				{
					// ... also if our system tray context menu is active, skip it
					if ((Program._trayContext != null) && !Program._trayContext.MenuVisible())
					{
						TopMost = false;
						TopMost = true;
					}
				}
			}

			return true;
		}

		private void RepositionTimer_Tick(object? sender, EventArgs e)
		{
			bool show = Program._settings.ActionPanelVisible && PositionWindow();
			if (Visible != show)
			{
				WindowState = FormWindowState.Normal;
				Visible = show;
				TopMost = true;
			}
		}

		private void ButtonTag_Click(object sender, EventArgs e)
		{
			CaptureSession.AudioMode am = Program._settings.EnableTextToSpeech ? CaptureSession.AudioMode.Text : CaptureSession.AudioMode.Speech;

			if (_activeSession == null)
			{
				_activeSession = new CaptureSession(Program._settings.DatabasePath(), am, CaptureSession.VideoMode.Screenshot);
				_activeSession.BeginCapture();

				// disable the other button
				ButtonVideoTag.Enabled = false;
			}
			else
			{
				_activeSession.EndCapture(async session =>
				{
					await session.CreateReportAsync();
				});

				_activeSession = null;
				ButtonVideoTag.Enabled = true;
			}
		}

		private void ButtonVideoTag_Click(object sender, EventArgs e)
		{
			CaptureSession.AudioMode am = Program._settings.EnableTextToSpeech ? CaptureSession.AudioMode.Text : CaptureSession.AudioMode.Speech;

			if (_activeSession == null)
			{
				_activeSession = new CaptureSession(Program._settings.DatabasePath(), am, CaptureSession.VideoMode.Video);
				_activeSession.BeginCapture();

				// disable the other button
				ButtonTag.Enabled = false;
			}
			else
			{
				_activeSession.EndCapture(async session =>
				{
					await session.CreateReportAsync();
				});

				_activeSession = null;
				ButtonTag.Enabled = true;
			}
		}

		private void ButtonTag_MouseHover(object sender, EventArgs e)
		{
		}

		private void ButtonTag_MouseLeave(object sender, EventArgs e)
		{
		}

		private void ButtonVideoTag_MouseHover(object sender, EventArgs e)
		{
		}

		private void ButtonVideoTag_MouseLeave(object sender, EventArgs e)
		{
		}
	}
}
