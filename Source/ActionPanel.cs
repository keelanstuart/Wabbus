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
using Wabbus;

namespace Wabbus
{
	public sealed class CaptureButtonState
	{
		public Button Button { get; }
		public ButtonImageSet Images { get; }
		public Color OriginalBorderColor { get; }
		public Action ClickStopAction { get; }

		public CaptureButtonState(Button button, ButtonImageSet images,	Action clickStopAction)
		{
			Button = button;
			Images = images;
			OriginalBorderColor = button.FlatAppearance.BorderColor;
			ClickStopAction = clickStopAction;
		}

		public void ApplyImage(int side, ButtonImageSet.ColorMode mode)
		{
			Images.ApplyImage(side, mode);
		}

		public void SetWarningBorder(bool flash)
		{
			Button.FlatAppearance.BorderColor = flash ? Color.HotPink : OriginalBorderColor;
			Button.FlatAppearance.BorderSize = flash ? 2 : 0;
		}

		public void ResetVisuals(int side)
		{
			Images.ApplyImage(side, ButtonImageSet.ColorMode.Normal);
			Button.FlatAppearance.BorderColor = OriginalBorderColor;
			Button.FlatAppearance.BorderSize = 0;
		}
	}

	public partial class ActionPanel : Form
	{
		public float _scale = 1.0f;
		public int _btn_side;

		private readonly CaptureButtonState _tagButton;
		private readonly CaptureButtonState _videoButton;
		private CaptureButtonState? _activeButton;
		CaptureSession? _activeSession = null;

		private readonly System.Windows.Forms.Timer _repositionTimer;
		private readonly System.Windows.Forms.Timer _recordingTimer;

		bool _flash = false;

		public ActionPanel()
		{
			InitializeComponent();

			_tagButton = new CaptureButtonState(ButtonTag,
				new ButtonImageSet(ButtonTag, Properties.Resources.Image_Tag),
				() => ButtonTag_Click(ButtonTag, EventArgs.Empty));

			_videoButton = new CaptureButtonState(ButtonVideoTag,
				new ButtonImageSet(ButtonVideoTag, Properties.Resources.Image_VideoTag),
				() => ButtonVideoTag_Click(ButtonVideoTag, EventArgs.Empty));

			uint dpi = Win32.GetDpiForWindow(this.Handle);
			_scale = (float)dpi / 96f;

			_btn_side = Win32.GetSystemMetricsForDpi(Win32.SM_CYCAPTION, (int)dpi);

			_tagButton.ApplyImage(_btn_side, ButtonImageSet.ColorMode.Normal);
			ButtonTag.Size = new Size(_btn_side, _btn_side);
			toolTipTag.SetToolTip(ButtonTag, "Start / End Tag Capture");

			_videoButton.ApplyImage(_btn_side, ButtonImageSet.ColorMode.Normal);
			ButtonVideoTag.Size = new Size(_btn_side, _btn_side);
			toolTipVideoTag.SetToolTip(ButtonVideoTag, "Start / End Video Tag Capture");

			ClientSize = new Size(_btn_side * 2 + 2, _btn_side);

			_repositionTimer = new System.Windows.Forms.Timer();
			_repositionTimer.Interval = 100; // ms
			_repositionTimer.Tick += RepositionTimer_Tick;
			_repositionTimer.Start();

			_recordingTimer = new System.Windows.Forms.Timer();
			_recordingTimer.Interval = 500; // ms
			_recordingTimer.Tick += RecordingTimer_Tick;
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
			IntPtr hwnd;

			// this should never happen *right now*, but I may open it up at some point
			if (Program._settings.TargetWindowTitle.Length == 0)
			{
				for (hwnd = Win32.GetTopWindow(IntPtr.Zero);
					 hwnd != IntPtr.Zero;
					 hwnd = Win32.GetWindow(hwnd, Win32.GW_HWNDNEXT))
				{
					if (Helper.IsReasonableTargetWindow(hwnd))
						break;
				}

				if (hwnd == IntPtr.Zero)
					return false;
			}
			else
			{
				hwnd = Helper.FindTopLevelWindowByPartialTitle(Program._settings.TargetWindowTitle);
				if (hwnd == IntPtr.Zero)
					return false;

				if (Win32.IsIconic(hwnd))
					return false;
			}

			if (!Win32.GetWindowRect(hwnd, out Win32.RECT rect))
				return false;

			int dpi = (int)Win32.GetDpiForWindow(hwnd);

			int sysbuttonwidth = Win32.GetSystemMetrics(Win32.SM_CXSIZE);
			int titleheight = Win32.GetSystemMetrics(Win32.SM_CYCAPTION);

			int x = rect.Right - (sysbuttonwidth * 4) - Width + Program._settings.ActionPanel_XOfs;
			int y = rect.Top - ((sysbuttonwidth - titleheight) / 2) + Program._settings.ActionPanel_YOfs;

			IntPtr hwndAtPoint = Helper.GetWindowAtScreenPoint(x - 2, y);
			if (!Helper.IsSameWindowFamily(hwnd, hwndAtPoint))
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

		private void RecordingTimer_Tick(object? sender, EventArgs e)
		{
			if (_activeSession == null || _activeButton == null)
				return;

			_flash ^= true;

			int t = _activeSession.DurationInSeconds();

			var mode = _flash
				? ButtonImageSet.ColorMode.Green
				: ButtonImageSet.ColorMode.Normal;

			_activeButton.ApplyImage(_btn_side, mode);

			if (t > 45)
				_activeButton.SetWarningBorder(_flash);

			if (t > 60)
			{
				_recordingTimer.Stop();
				_activeButton.ClickStopAction();
			}
		}

		private void ToggleCapture(CaptureButtonState activeButton, Button otherButton,	CaptureSession.VideoMode videoMode)
		{
			CaptureSession.AudioMode audioMode = Program._settings.EnableTextToSpeech ?
				CaptureSession.AudioMode.Text : CaptureSession.AudioMode.Speech;

			if (_activeSession == null)
			{
				_activeSession = new CaptureSession(Program._settings.DatabasePath(), audioMode, videoMode);

				_activeSession.BeginCapture();

				_activeButton = activeButton;
				otherButton.Enabled = false;

				_recordingTimer.Start();

				activeButton.ApplyImage(_btn_side, ButtonImageSet.ColorMode.Green);
				_flash = true;
			}
			else
			{
				_activeSession.EndCapture(async session =>
				{
					await session.CreateReportAsync();
				});

				_activeSession = null;
				_activeButton = null;

				otherButton.Enabled = true;
				_recordingTimer.Stop();

				activeButton.ResetVisuals(_btn_side);
			}
		}

		private void ButtonTag_Click(object sender, EventArgs e)
		{
			ToggleCapture(
				_tagButton,
				ButtonVideoTag,
				CaptureSession.VideoMode.Screenshot);
		}

		private void ButtonVideoTag_Click(object sender, EventArgs e)
		{
			ToggleCapture(
				_videoButton,
				ButtonTag,
				CaptureSession.VideoMode.Video);
		}
	}
}
