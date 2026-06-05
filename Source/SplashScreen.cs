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

using System.ComponentModel;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using static Wabbus.Program;

namespace Wabbus;

public sealed class SplashScreen : Form
{
	private Bitmap? _bitmap;
	private double _alpha;
	private readonly System.Windows.Forms.Timer _timer = new();

	private enum Phase
	{
		FadeIn,
		Hold,
		FadeOut
	}

	private Phase _phase = Phase.FadeIn;
	private string _status = "";
	private DateTime _holdStart;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public int FadeIntervalMs { get; set; } = 25;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public double FadeStep { get; set; } = 0.08;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[Browsable(false)]
	public Image? SplashImage
	{
		get => _bitmap;
		set
		{
			_bitmap?.Dispose();
			_bitmap = value == null ? null : To32BppPArgbBitmap(value);

			if (_bitmap != null)
			{
				ClientSize = _bitmap.Size;
				StartPosition = FormStartPosition.CenterScreen;
				UpdateSplash();
			}
		}
	}

	public SplashScreen()
	{
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.CenterScreen;

		_timer.Tick += (_, _) => OnTimerTick();
	}

	private IReadOnlyList<StartupTask>? _tasks;
	private CancellationToken _ct;

	public static void ShowWhileDoing(IReadOnlyList<StartupTask> tasks, CancellationToken ct)
	{
		using var splash = new SplashScreen()
		{
			FadeIntervalMs = 25,
			FadeStep = 0.08,
			SplashImage = Properties.Resources.Image_Splash
		};

		splash._tasks = tasks;
		splash._ct = ct;

		Application.Run(splash);
	}

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams cp = base.CreateParams;
			cp.ExStyle |= Win32.WS_EX_LAYERED;
			return cp;
		}
	}

	protected override async void OnShown(EventArgs e)
	{
		base.OnShown(e);

		_alpha = 0.0;
		_phase = Phase.FadeIn;

		_timer.Interval = FadeIntervalMs;
		_timer.Start();

		UpdateSplash();

		BeginInvoke(new Action(async () =>
		{
			try
			{
				foreach (var task in _tasks ?? [])
				{
					_status = task.TaskName;

					await task.RunAsync(_ct);
				}

				_phase = Phase.FadeOut;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Wabbus Startup Error");
				Close();
			}
		}));
	}

	private void OnTimerTick()
	{
		switch (_phase)
		{
			case Phase.FadeIn:
				_alpha += FadeStep;
				if (_alpha >= 1.0)
				{
					_alpha = 1.0;
					_phase = Phase.Hold;
					_holdStart = DateTime.Now;
				}
				break;

			case Phase.Hold:
				break;

			case Phase.FadeOut:
				_alpha -= FadeStep;
				if (_alpha <= 0.0)
				{
					_alpha = 0.0;
					_timer.Stop();
					Close();
					return;
				}
				break;
		}

		UpdateSplash();
	}

	private void UpdateSplash()
	{
		if (_bitmap == null || !IsHandleCreated)
			return;

		using Bitmap composed = new(_bitmap.Width, _bitmap.Height + 28, PixelFormat.Format32bppPArgb);

		using (Graphics g = Graphics.FromImage(composed))
		{
			var rect = new Rectangle(20, composed.Height - 28, _bitmap.Width - 40, 28);

			using var brush = new SolidBrush(Color.FromArgb(220, Color.Black));
			g.FillRectangle(brush, rect);

			TextRenderer.DrawText(
				g,
				_status,
				new Font("Segoe UI", 10, FontStyle.Bold),
				rect,
				Color.White,
				TextFormatFlags.HorizontalCenter |
				TextFormatFlags.VerticalCenter |
				TextFormatFlags.EndEllipsis);

			g.DrawImage(_bitmap, 0, 0);
		}

		byte alpha = (byte)Math.Clamp(_alpha * 255.0, 0.0, 255.0);
		SetLayeredBitmap(composed, alpha);
	}

	private static Bitmap To32BppPArgbBitmap(Image image)
	{
		Bitmap bitmap = new(image.Width, image.Height, PixelFormat.Format32bppPArgb);

		using Graphics g = Graphics.FromImage(bitmap);
		g.Clear(Color.Transparent);
		g.DrawImage(image, 0, 0, image.Width, image.Height);

		return bitmap;
	}

	private void SetLayeredBitmap(Bitmap bitmap, byte alpha)
	{
		IntPtr screenDc = Win32.GetDC(IntPtr.Zero);
		IntPtr memDc = Win32.CreateCompatibleDC(screenDc);
		IntPtr hBitmap = IntPtr.Zero;
		IntPtr oldBitmap = IntPtr.Zero;

		try
		{
			hBitmap = bitmap.GetHbitmap(Color.FromArgb(0));
			oldBitmap = Win32.SelectObject(memDc, hBitmap);

			Size size = bitmap.Size;
			Point source = Point.Empty;
			Point destination = Location;

			Win32.BLENDFUNCTION blend = new()
			{
				BlendOp = Win32.AC_SRC_OVER,
				BlendFlags = 0,
				SourceConstantAlpha = alpha,
				AlphaFormat = Win32.AC_SRC_ALPHA
			};

			Win32.UpdateLayeredWindow(
				Handle,
				screenDc,
				ref destination,
				ref size,
				memDc,
				ref source,
				0,
				ref blend,
				Win32.ULW_ALPHA);
		}
		finally
		{
			if (oldBitmap != IntPtr.Zero)
				Win32.SelectObject(memDc, oldBitmap);

			if (hBitmap != IntPtr.Zero)
				Win32.DeleteObject(hBitmap);

			Win32.DeleteDC(memDc);
			Win32.ReleaseDC(IntPtr.Zero, screenDc);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_timer.Dispose();
			_bitmap?.Dispose();
		}

		base.Dispose(disposing);
	}
}