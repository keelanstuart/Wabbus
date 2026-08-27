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
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Forms;
using static Win32;

internal static class Win32
{
	public const int SM_CXSCREEN = 0;
	public const int SM_CYSCREEN = 1;
	public const int SM_CYCAPTION = 4;
	public const int SM_CXSIZE = 30;
	public const int SM_CYSMCAPTION = 51;

	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(int nIndex);

	[DllImport("user32.dll")]
	public static extern int GetSystemMetricsForDpi(int nIndex, int DPI);

	[DllImport("user32.dll")]
	public static extern uint GetDpiForWindow(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern bool SetCursorPos(int X, int Y);

	[DllImport("user32.dll")]
	public static extern bool ClipCursor(ref RECT lpRect);

	[DllImport("user32.dll")]
	public static extern bool ClipCursor(IntPtr lpRect);

	[StructLayout(LayoutKind.Sequential)]
	public struct RECT
	{
		public int Left;
		public int Top;
		public int Right;
		public int Bottom;
	}

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

	public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

	[DllImport("user32.dll")]
	public static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	public static extern int GetWindowTextLength(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern bool IsWindowVisible(IntPtr hWnd);

	[DllImport("kernel32.dll")]
	public static extern bool AllocConsole();

	[DllImport("kernel32.dll")]
	public static extern bool FreeConsole();

	[DllImport("kernel32.dll")]
	public static extern IntPtr GetConsoleWindow();

	[DllImport("user32.dll")]
	public static extern bool BlockInput(bool fBlockIt);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	public static extern bool SetForegroundWindow(IntPtr hWnd);

	public const int SW_HIDE = 0;
	public const int SW_RESTORE = 9;
	public const int SW_SHOW = 5;

	[DllImport("user32.dll")]
	public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

	[DllImport("user32.dll")]
	public static extern bool IsIconic(IntPtr hWnd); // minimized?

	[DllImport("user32.dll")]
	public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

	public const int GA_PARENT = 1;
	public const int GA_ROOT = 2;
	public const int GA_ROOTOWNER = 3;

	[DllImport("user32.dll", SetLastError = true)]
	public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

	[StructLayout(LayoutKind.Sequential)]
	public struct POINT
	{
		public int X;
		public int Y;
	}

	[DllImport("user32.dll")]
	public static extern IntPtr WindowFromPoint(POINT Point);

	public const int WS_EX_LAYERED = 0x00080000;
	public const int ULW_ALPHA = 0x00000002;
	public const byte AC_SRC_OVER = 0x00;
	public const byte AC_SRC_ALPHA = 0x01;

	[StructLayout(LayoutKind.Sequential)]
	public struct BLENDFUNCTION
	{
		public byte BlendOp;
		public byte BlendFlags;
		public byte SourceConstantAlpha;
		public byte AlphaFormat;
	}

	[DllImport("user32.dll", SetLastError = true)]
	public static extern bool UpdateLayeredWindow(
		IntPtr hwnd,
		IntPtr hdcDst,
		ref Point pptDst,
		ref Size psize,
		IntPtr hdcSrc,
		ref Point pptSrc,
		int crKey,
		ref BLENDFUNCTION pblend,
		int dwFlags);

	[DllImport("user32.dll")]
	public static extern IntPtr GetDC(IntPtr hWnd);

	[DllImport("user32.dll")]
	public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

	[DllImport("gdi32.dll")]
	public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

	[DllImport("gdi32.dll")]
	public static extern bool DeleteDC(IntPtr hDC);

	[DllImport("gdi32.dll")]
	public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

	[DllImport("gdi32.dll")]
	public static extern bool DeleteObject(IntPtr hObject);

	[DllImport("user32.dll")]
	public static extern IntPtr GetDesktopWindow();

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindowDC(IntPtr hWnd);

	[DllImport("gdi32.dll")]
	public static extern bool BitBlt(
		IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight,
		IntPtr hdcSrc, int nXSrc, int nYSrc, CopyPixelOperation dwRop);

	[StructLayout(LayoutKind.Sequential)]
	public struct CURSORINFO
	{
		public int cbSize;
		public int flags;
		public IntPtr hCursor;
		public POINT ptScreenPos;
	}

	public const int CURSOR_SHOWING = 0x00000001;

	[DllImport("user32.dll")]
	public static extern bool GetCursorInfo(ref CURSORINFO pci);

	[DllImport("user32.dll")]
	public static extern bool DrawIcon(IntPtr hDC, int X, int Y, IntPtr hIcon);

	[DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
	public static extern void SHParseDisplayName(string name, IntPtr bindingContext, out IntPtr pidl, uint sfgaoIn, out uint psfgaoOut);

	[DllImport("shell32.dll", PreserveSig = false)]
	public static extern void SHOpenFolderAndSelectItems(IntPtr pidlFolder, uint cidl, IntPtr[] apidl, uint dwFlags);

	[DllImport("ole32.dll")]
	public static extern void CoTaskMemFree(IntPtr pv);

	public const int MOVEFILE_DELAY_UNTIL_REBOOT = 0x000004;

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern bool MoveFileEx(
		string lpExistingFileName,
		string? lpNewFileName,
		int dwFlags);

	public const int GWL_STYLE = -16;
	public const int GWL_EXSTYLE = -20;

	public const long WS_CAPTION = 0x00C00000L;
	public const long WS_EX_TOOLWINDOW = 0x00000080L;

	public const uint GW_HWNDNEXT = 2;
	public const uint GW_OWNER = 4;

	[DllImport("user32.dll")]
	public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

	[DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
	public static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

	[DllImport("user32.dll")]
	public static extern IntPtr GetTopWindow(IntPtr hWnd);

	public const int DWMWA_CLOAKED = 14;

	[DllImport("dwmapi.dll")]
	public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

	[DllImport("user32.dll")]
	public static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);
}

internal static class Helper
{
	public static DateTime TryParseDateTime(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
			return DateTime.MinValue;

		if (DateTime.TryParse(
			s,
			CultureInfo.InvariantCulture,
			DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
			out var dt))
		{
			return dt;
		}

		if (DateTime.TryParse(
			s,
			CultureInfo.CurrentCulture,
			DateTimeStyles.AssumeLocal,
			out dt))
		{
			return dt.ToUniversalTime();
		}

		return DateTime.MinValue;
	}


	// For transcripts, we want to make sure that the text doesn't contain line breaks or extra spaces
	public static string CompactLines(string text)
	{
		if (string.IsNullOrEmpty(text))
			return text;

		var result = new StringBuilder(text.Length);
		bool newline = false;

		foreach (char c in text)
		{
			if (c == '\r' || c == '\n')
			{
				newline = true;
				continue;
			}

			if (newline)
			{
				// Don't add another space if there's already one there.
				if (result.Length > 0 && result[result.Length - 1] != ' ')
					result.Append(' ');

				newline = false;
			}

			result.Append(c);
		}

		return result.ToString().Trim();
	}


	public static AutomationElement? FindWindowByTitle(string title)
	{
		var desktop = AutomationElement.RootElement;

		var windows = desktop.FindAll(
			TreeScope.Children,
			new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Window));

		for (int i = 0; i < windows.Count; i++)
		{
			var w = windows[i];
			var name = "";
			try
			{
				name = w.Current.Name ?? "";
			}
			catch
			{
				name = "";
			}

			if (name.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0)
				return w;
		}

		return null;
	}


	public static IntPtr FindTopLevelWindowByPartialTitle(string titlePart)
	{
		IntPtr found = IntPtr.Zero;

		Win32.EnumWindows((hWnd, lParam) =>
		{
			if (!Win32.IsWindowVisible(hWnd))
				return true;

			// Ignore owned/pop-up helper windows.
			if (Win32.GetWindow(hWnd, Win32.GW_OWNER) != IntPtr.Zero)
				return true;

			long style = Win32.GetWindowLongPtr(hWnd, Win32.GWL_STYLE).ToInt64();
			long exstyle = Win32.GetWindowLongPtr(hWnd, Win32.GWL_EXSTYLE).ToInt64();

			// Must look like a "real" top-level framed window.
			bool hasCaption =
				(style & Win32.WS_CAPTION) == Win32.WS_CAPTION;

			//if (!hasCaption)
			//	return true;

			// Skip tool windows / tooltips / floating junk.
			bool isToolWindow =
				(exstyle & Win32.WS_EX_TOOLWINDOW) == Win32.WS_EX_TOOLWINDOW;

			if (isToolWindow)
				return true;

			var sb = new StringBuilder(512);
			Win32.GetWindowText(hWnd, sb, sb.Capacity);

			var title = sb.ToString();

			if (!string.IsNullOrWhiteSpace(title) &&
				title.IndexOf(titlePart, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				found = hWnd;
				return false;
			}

			return true;
		}, IntPtr.Zero);

		return found;
	}


	public static bool IsOwnedBy(IntPtr hwnd, IntPtr possibleOwner)
	{
		for (IntPtr owner = hwnd; owner != IntPtr.Zero; owner = Win32.GetWindow(owner, Win32.GW_OWNER))
		{
			if (owner == possibleOwner)
				return true;
		}

		return false;
	}


	public static bool IsSameWindowFamily(IntPtr target, IntPtr test)
	{
		if (target == IntPtr.Zero || test == IntPtr.Zero)
			return false;

		if (target == test)
			return true;

		if (Win32.IsChild(target, test))
			return true;

		if (Win32.GetAncestor(test, Win32.GA_ROOT) == target)
			return true;

		if (IsOwnedBy(test, target))
			return true;

		if (Win32.GetAncestor(test, Win32.GA_ROOTOWNER) == target)
			return true;

		return false;
	}


	public static async Task<(int ExitCode, string StdOut, string StdErr)> RunProcessAsync(
        string exePath,
        string arguments,
        CancellationToken ct = default)
    {
        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            WorkingDirectory = Path.GetDirectoryName(exePath) ?? Environment.CurrentDirectory
        };

        var process = new Process { StartInfo = psi, EnableRaisingEvents = true };

        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        // If canceled, try to kill whisper so it doesn't keep running
        var reg = ct.Register(() =>
        {
            try
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
            catch
            {
                /* ignore */
            }
        });

        await process.WaitForExitAsync(ct).ConfigureAwait(false);

        var output = await outputTask.ConfigureAwait(false);
        var error = await errorTask.ConfigureAwait(false);

        return (process.ExitCode, output, error);
    }


	public static bool RunProcessAndWait(string exe, string args)
	{
		using Process p = new Process();

		p.StartInfo = new ProcessStartInfo
		{
			FileName = exe,
			Arguments = args,
			UseShellExecute = false,
			CreateNoWindow = false
		};

		p.Start();

		p.WaitForExit();

		return p.ExitCode == 0;
	}


	public static bool IsWingetPackageInstalled(string packageId)
	{
		try
		{
			using var p = new Process();

			p.StartInfo = new ProcessStartInfo
			{
				FileName = "winget",
				Arguments = $"list --id \"{packageId}\" --exact --accept-source-agreements",
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			};

			p.Start();

			Task<string> outputTask = p.StandardOutput.ReadToEndAsync();
			Task<string> errorTask = p.StandardError.ReadToEndAsync();

			if (!p.WaitForExit(15000))
			{
				try { p.Kill(entireProcessTree: true); } catch { }
				return false;
			}

			string output = outputTask.Result;
			string error = errorTask.Result;

			return p.ExitCode == 0 &&
				   output.Contains(packageId, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}


	public static Bitmap CreateScaledBitmap(Image src, int w, int h, bool saturate_alpha = false)
    {
        var bmp = new Bitmap(w, h);
        bmp.SetResolution(src.HorizontalResolution, src.VerticalResolution);

        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        g.DrawImage(src, new Rectangle(0, 0, w, h));

		if (saturate_alpha)
		{
			for (int y = 0; y < bmp.Height; ++y)
			{
				for (int x = 0; x < bmp.Width; ++x)
				{
					Color c = bmp.GetPixel(x, y);

					// saturate alpha
					Color satch = Color.FromArgb((c.A >= 128) ? 255 : 0, c.R, c.G, c.B);

					bmp.SetPixel(x, y, satch);
				}
			}
		}

		return bmp;
    }


	static int ClampByte(float v) => Math.Max(0, Math.Min(255, (int)v));


	public static Bitmap CreateDesaturatedBitmap(Image src, float red = 1.0f, float green = 1.0f, float blue = 1.0f, float alpha = 1.0f)
	{
		using Bitmap srcBmp = new Bitmap(src);

		Bitmap dst = new Bitmap(
			srcBmp.Width,
			srcBmp.Height,
			PixelFormat.Format32bppPArgb);

		for (int y = 0; y < srcBmp.Height; ++y)
		{
			for (int x = 0; x < srcBmp.Width; ++x)
			{
				Color c = srcBmp.GetPixel(x, y);

				float grey = (0.299f * (float)c.R) + (0.587f * (float)c.G) + (0.114f * (float)c.B);

				Color inv = Color.FromArgb(
					ClampByte((float)c.A * alpha),
					ClampByte(grey * red),
					ClampByte(grey * green),
					ClampByte(grey * blue));

				dst.SetPixel(x, y, inv);
			}
		}

		return dst;
	}


	public static Bitmap CreateHoverBitmap(Image src)
	{
		Bitmap srcBmp = new Bitmap(src);

		Bitmap dst = new Bitmap(
			srcBmp.Width,
			srcBmp.Height,
			PixelFormat.Format32bppPArgb);

		for (int y = 0; y < srcBmp.Height; ++y)
		{
			for (int x = 0; x < srcBmp.Width; ++x)
			{
				Color c = srcBmp.GetPixel(x, y);

				// Preserve fully opaque pixels.
				if (c.A >= 250)
				{
					dst.SetPixel(x, y, c);
					continue;
				}

				// Invert only partially transparent pixels.
				Color inv = Color.FromArgb(c.A, 255 - c.R, 255 - c.G, 255 - c.B);

				dst.SetPixel(x, y, inv);
			}
		}

		return dst;
	}


	public static IntPtr GetWindowAtScreenPoint(int x, int y)
	{
		return Win32.WindowFromPoint(new POINT { X = x, Y = y });
	}


	/// True if the foreground (active) window's top-level root window == targetHwnd's top-level root window.
	public static bool IsTargetWindowForeground(IntPtr targetHwnd)
	{
		if (targetHwnd == IntPtr.Zero)
			return false;

		var fg = GetForegroundWindow();
		if (fg == IntPtr.Zero)
			return false;

		var fgRoot = Win32.GetAncestor(fg, Win32.GA_ROOT);
		var targetRoot = Win32.GetAncestor(targetHwnd, Win32.GA_ROOT);

		return fgRoot == targetRoot;
	}

	/// True if the foreground window belongs to the same process as targetHwnd.
	public static bool IsTargetProcessForeground(IntPtr targetHwnd)
	{
		if (targetHwnd == IntPtr.Zero)
			return false;

		var fg = GetForegroundWindow();
		if (fg == IntPtr.Zero)
			return false;

		Win32.GetWindowThreadProcessId(fg, out var fgPid);
		Win32.GetWindowThreadProcessId(targetHwnd, out var targetPid);

		return (fgPid != 0) && (fgPid == targetPid);
	}


	public static void BringWindowToFront(AutomationElement window)
	{
		if (window == null)
			throw new ArgumentNullException(nameof(window));

		// UIA restore/show if available
		if (window.TryGetCurrentPattern(WindowPattern.Pattern, out var wpObj))
		{
			var wp = (WindowPattern)wpObj;
			try
			{
				// If minimized, restore
				if (wp.Current.WindowVisualState == WindowVisualState.Minimized)
					wp.SetWindowVisualState(WindowVisualState.Normal);
			}
			catch
			{
				// ignore and fall back to Win32
			}
		}

		// Win32 fallback/assist
		var hwnd = new IntPtr(window.Current.NativeWindowHandle);
		if (hwnd == IntPtr.Zero)
		{
			// Still try UIA focus
			try { window.SetFocus(); } catch { }
			return;
		}

		if (Win32.IsIconic(hwnd))
			Win32.ShowWindow(hwnd, Win32.SW_RESTORE);
		else
			Win32.ShowWindow(hwnd, Win32.SW_SHOW);

		Win32.SetForegroundWindow(hwnd);

		// UIA focus helps keyboard focus land correctly
		try { window.SetFocus(); } catch { }
	}


	public static string MakeUniqueFilename(string path)
	{
		if (!File.Exists(path) && !Directory.Exists(path))
			return path;

		string dir = Path.GetDirectoryName(path) ?? "";
		string name = Path.GetFileNameWithoutExtension(path);
		string ext = Path.GetExtension(path);

		for (int i = 1; ; i++)
		{
			string candidate = Path.Combine(dir, $"{name} ({i}){ext}");

			if (!File.Exists(candidate) && !Directory.Exists(candidate))
			{
				return candidate;
			}
		}
	}


	public static void ExplorerSelectFiles(IEnumerable<string> files)
	{
		var fileList = files
			.Where(File.Exists)
			.Select(Path.GetFullPath)
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();

		if (fileList.Count == 0)
			return;

		string folder = Path.GetDirectoryName(fileList[0])!;

		// Explorer can only select files from one folder at a time.
		fileList = fileList
			.Where(f =>	string.Equals(Path.GetDirectoryName(f),folder, StringComparison.OrdinalIgnoreCase)).ToList();

		IntPtr folderPidl = IntPtr.Zero;
		var itemPidls = new List<IntPtr>();

		try
		{
			uint attrs;

			// parse the folder
			SHParseDisplayName(folder, IntPtr.Zero, out folderPidl, 0, out attrs);

			// parse each file
			foreach (var file in fileList)
			{
				SHParseDisplayName(file, IntPtr.Zero, out IntPtr filePidl, 0, out attrs);

				itemPidls.Add(filePidl);
			}

			SHOpenFolderAndSelectItems(folderPidl, (uint)itemPidls.Count, itemPidls.ToArray(), 0);
		}
		finally
		{
			if (folderPidl != IntPtr.Zero)
				CoTaskMemFree(folderPidl);

			foreach (var pidl in itemPidls)
			{
				if (pidl != IntPtr.Zero)
					CoTaskMemFree(pidl);
			}
		}
	}


	public static bool IsReasonableTargetWindow(IntPtr hwnd)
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
		if (Win32.DwmGetWindowAttribute(hwnd, Win32.DWMWA_CLOAKED, out int cloaked, sizeof(int)) == 0 && cloaked != 0)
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
}

public static class InputHelper
{
    private const int INPUT_MOUSE = 0;
    private const int INPUT_KEYBOARD = 1;

    private const uint MOUSEEVENTF_MOVE = 0x0001;
    private const uint MOUSEEVENTF_ABSOLUTE = 0x8000;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;

    private const uint KEYEVENTF_KEYUP = 0x0002;

    public const ushort VK_DOWN = 0x28;
    public const ushort VK_RETURN = 0x0D;
    public const ushort VK_CONTROL = 0x11;
    public const ushort VK_C = 0x43;
    public const ushort VK_V = 0x56;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public int type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    private static INPUT MouseMoveAbs(int absX, int absY) =>
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT
                {
                    dx = absX,
                    dy = absY,
                    dwFlags = MOUSEEVENTF_MOVE | MOUSEEVENTF_ABSOLUTE
                }
            }
        };

    private static INPUT MouseRightDown() =>
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_RIGHTDOWN }
            }
        };

    private static INPUT MouseRightUp() =>
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_RIGHTUP }
            }
        };

    private static INPUT MouseLeftDown() =>
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTDOWN }
            }
        };

    private static INPUT MouseLeftUp() =>
        new INPUT
        {
            type = INPUT_MOUSE,
            U = new InputUnion
            {
                mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTUP }
            }
        };

    private static INPUT KeyDown(ushort vk) =>
        new INPUT
        {
            type = INPUT_KEYBOARD,
            U = new InputUnion
            {
                ki = new KEYBDINPUT { wVk = vk }
            }
        };

    private static INPUT KeyUp(ushort vk) =>
        new INPUT
        {
            type = INPUT_KEYBOARD,
            U = new InputUnion
            {
                ki = new KEYBDINPUT { wVk = vk, dwFlags = KEYEVENTF_KEYUP }
            }
        };

    public static void SynthesizeLeftClick()
    {
        INPUT[] inputs = new[]
        {
            MouseLeftDown(),
            MouseLeftUp()
        };

        for (int i = 0; i < inputs.Length; i++)
        {
            var single = new INPUT[] { inputs[i] };
            SendInput(1, single, Marshal.SizeOf<INPUT>());
            Thread.Sleep(50);
        }
    }

    public static void SynthesizeRightClick()
    {
        INPUT[] inputs = new[]
        {
            MouseRightDown(),
            MouseRightUp()
        };

        for (int i = 0; i < inputs.Length; i++)
        {
            var single = new INPUT[] { inputs[i] };
            SendInput(1, single, Marshal.SizeOf<INPUT>());
            Thread.Sleep(50);
        }
    }
    public static void SynthesizeKeypress(ushort [] vk)
    {
        for (int i = 0; i < vk.Length; i++)
        {
            var single = new INPUT[] { KeyDown(vk[i]) };
            SendInput(1, single, Marshal.SizeOf<INPUT>());
            Thread.Sleep(50);
        }

        for (int i = 0; i < vk.Length; i++)
        {
            var single = new INPUT[] { KeyUp(vk[i]) };
            SendInput(1, single, Marshal.SizeOf<INPUT>());
            Thread.Sleep(50);
        }
    }
}
