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
using System.DirectoryServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;

namespace Wabbus;

public sealed class ScreenCapture : IDisposable
{
    private bool _disposed;

    private Bitmap[] _bitmap;

    private const uint _bitmapCount = 2;
    private const uint _frameRate = 8;

    private Process? _ffmpeg = null;
    private System.IO.Stream? _stream = null;
    private Task? _streamTask = null;
    private CancellationTokenSource? _streamCTS = null;

    private List<string> _errors = new List<string>();
    private readonly object _ffmpegLogLock = new();

    string _videoPath = "";

    public ScreenCapture()
    {
        _bitmap = new Bitmap[_bitmapCount];
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        try
        {
            _streamCTS?.Cancel();
            _stream?.Close();
            _ffmpeg?.Kill(entireProcessTree: true);
        }
        catch
        {
        }

        _streamCTS?.Dispose();
        _stream?.Dispose();
        _ffmpeg?.Dispose();

        for (uint i = 0; i < _bitmapCount; i++)
        {
            _bitmap[i]?.Dispose();
            _bitmap[i] = null!;
        }

        GC.SuppressFinalize(this);
    }

    public void CaptureScreenRect(System.Drawing.Rectangle rect, bool mouse_on, uint index = 0)
    {
        index %= _bitmapCount;

        // NOTE:
        // - This is a simple prototype capture method.
        // - Some GPU-rendered surfaces may capture black. If that happens, switch to Windows Graphics Capture.
        var desktopWnd = Win32.GetDesktopWindow();
        IntPtr hdcSrc = Win32.GetWindowDC(desktopWnd);

        try
        {
			int w = rect.Width;
			int h = rect.Height;

            if ((_bitmap[index] == null) || (_bitmap[index].Size != rect.Size))
            {
                _bitmap[index]?.Dispose();
                _bitmap[index] = new Bitmap(w, h, PixelFormat.Format24bppRgb);
            }

            using var g = Graphics.FromImage(_bitmap[index]);
            IntPtr hdcDest = g.GetHdc();

            try
            {
                // CaptureBlt includes layered windows in many cases.
                bool ok = Win32.BitBlt(
					hdcDest, 0, 0, rect.Width, rect.Height,
					hdcSrc, rect.X, rect.Y,
                    CopyPixelOperation.SourceCopy | CopyPixelOperation.CaptureBlt);

                var ci = new Win32.CURSORINFO();
                ci.cbSize = Marshal.SizeOf<Win32.CURSORINFO>();

                if (Win32.GetCursorInfo(ref ci) && (ci.flags & Win32.CURSOR_SHOWING) != 0)
                {
                    int x = ci.ptScreenPos.X - rect.X;
                    int y = ci.ptScreenPos.Y - rect.Y;

                    Win32.DrawIcon(hdcDest, x, y, ci.hCursor);
                }
            }
            finally
            {
                g.ReleaseHdc(hdcDest);
            }
        }
        finally
        {
            Win32.ReleaseDC(desktopWnd, hdcSrc);
        }
    }

    public void WriteBitmap(string outputPngPath, uint index = 0)
    {
        index %= _bitmapCount;

        _bitmap[index]?.Save(outputPngPath, ImageFormat.Png);
    }

    private void StreamFrame(Stream str, uint index)
    {
        index %= _bitmapCount;

        var rect = new System.Drawing.Rectangle(0, 0, _bitmap[index].Width, _bitmap[index].Height);
        var data = _bitmap[index].LockBits(rect, ImageLockMode.ReadOnly, _bitmap[index].PixelFormat);

        try
        {
            int stride = data.Stride;
            int widthBytes = _bitmap[index].Width * 3;
            int h = _bitmap[index].Height;

            unsafe
            {
                byte *scan0 = (byte *)data.Scan0;

                for (int y = 0; y < h; y++)
                {
                    var row = new ReadOnlySpan<byte>(scan0 + y * stride, widthBytes);
                    str.Write(row);
                }
            }
        }
        finally
        {
            _bitmap[index].UnlockBits(data);
        }
    }


    public void CaptureScreenshot(System.Drawing.Rectangle rect, string outputPngPath)
    {
        try
        {
            CaptureScreenRect(rect, false, 0);

            WriteBitmap(outputPngPath);
            Console.WriteLine($"Saved Screenshot: {outputPngPath}\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"CaptureScreenshot exception: {ex.Data}\n");
            throw;
        }
	
		_ = EndVideoCaptureAsync("");
	}

	public void BeginVideoCapture(System.Drawing.Rectangle rect, string outputMp4Path, CancellationToken token = default)
    {
        EndVideoCaptureAsync("").GetAwaiter().GetResult();

        _streamCTS = token.CanBeCanceled
            ? CancellationTokenSource.CreateLinkedTokenSource(token)
            : new CancellationTokenSource();

        var captureToken = _streamCTS.Token;

        _videoPath = outputMp4Path;

        var outputPngPath = System.IO.Path.ChangeExtension(outputMp4Path, ".png");

        var psi = new ProcessStartInfo
        {
            FileName = "ffmpeg.exe",
            Arguments =
                $"-y " +
                $"-f rawvideo -pixel_format bgr24 -video_size {rect.Width}x{rect.Height} -framerate {_frameRate} -i - " +
                $"-c:v libx264 -pix_fmt yuv420p -crf 18 -preset fast " +
                $"\"{outputMp4Path}\"",
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };
        Console.WriteLine($"FFPMEG Arguments: {psi.Arguments}\n");

        var ffmpeg = Process.Start(psi)!;
        ffmpeg.ErrorDataReceived += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
            {
                Console.WriteLine(e.Data);
            }
        };
        ffmpeg.BeginErrorReadLine();
        var stream = ffmpeg.StandardInput.BaseStream;

        _ffmpeg = ffmpeg;
        _stream = stream;

        _streamTask = Task.Run(() =>
        {
            uint frames = 0;
            double seconds_per_frame = 1.0 / _frameRate;
            var sw = Stopwatch.StartNew();

            Console.WriteLine("Started Video Streaming");

            try
            {
                while (!captureToken.IsCancellationRequested)
                {
                    sw.Restart();

                    //captureToken.ThrowIfCancellationRequested();
                    CaptureScreenRect(rect, frames != 0, frames);

                    //captureToken.ThrowIfCancellationRequested();

                    if (frames == 0)
                        WriteBitmap(outputPngPath, frames);

                    //captureToken.ThrowIfCancellationRequested();
                    StreamFrame(stream, frames);

                    frames++;

                    var remainingMs = (seconds_per_frame * 1000.0) - sw.Elapsed.TotalMilliseconds;
                    if (remainingMs > 0)
                        captureToken.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(remainingMs));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"VideoCapture exception: {ex.Data}\n");
                throw;
            }
            finally
            {
                sw.Stop();
            }
        }, captureToken);
    }

    public static string InsertMux(string fullPath)
    {
        var dir = System.IO.Path.GetDirectoryName(fullPath);
        var name = System.IO.Path.GetFileNameWithoutExtension(fullPath);
        var ext = System.IO.Path.GetExtension(fullPath);
    
        var newName = $"{name}_mux{ext}";
    
        return string.IsNullOrEmpty(dir)
            ? newName
            : System.IO.Path.Combine(dir, newName);
    }
    
    public static double GetMediaDurationSeconds(string path)
    {
        var psi = new ProcessStartInfo
        {
            FileName = "ffprobe.exe",
            Arguments =
                $"-v error -show_entries format=duration " +
                $"-of default=noprint_wrappers=1:nokey=1 \"{path}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)!;

        process.ErrorDataReceived += (s, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
            {
                Console.WriteLine(e.Data);
            }
        };
        process.BeginErrorReadLine();

        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        if (!double.TryParse(output.Trim(), System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out double seconds))
        {
			seconds = 0.0;
        }

        return seconds;
    }

    private static void MuxAudioVideo(string videoPath, string audioPath)
    {
        if (!File.Exists(videoPath) || !File.Exists(audioPath))
            return;

        double videoDuration = GetMediaDurationSeconds(videoPath);
        double audioDuration = GetMediaDurationSeconds(audioPath);

		if ((videoDuration <= 0.0) || (audioDuration <= 0.0))
			return;

        string outputPath = InsertMux(videoPath);

        // At 8 fps the last frame alone can account for 125 ms of rounding.
        string videoOptions = "-c:v copy";
        if (Math.Abs(audioDuration - videoDuration) > 1.0 / _frameRate)
        {
            string scale = (audioDuration / videoDuration).ToString(CultureInfo.InvariantCulture);
            videoOptions = $"-filter:v setpts={scale}*PTS -c:v libx264 -pix_fmt yuv420p -crf 18 -preset fast";
        }

        var psi = new ProcessStartInfo
        {
            FileName = "ffmpeg.exe",
            Arguments =
                $"-y -i \"{videoPath}\" -i \"{audioPath}\" " +
                $"{videoOptions} " +
                "-c:a aac -b:a 192k " +
                $"\"{outputPath}\"",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(psi)!;

        process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
                Console.WriteLine(e.Data);
        };

        process.BeginErrorReadLine();

        _ = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            Console.Error.WriteLine($"Audio mux failed ({process.ExitCode}). Keeping original video and WAV.");
            File.Delete(outputPath);
            return;
        }

        File.Move(outputPath, videoPath, overwrite: true);
    }


    public async Task EndVideoCaptureAsync(string audioPath)
    {
        var cts = _streamCTS;
        var task = _streamTask;
        var stream = _stream;
        var ffmpeg = _ffmpeg;
        var videoPath = _videoPath;

        _streamCTS = null;
        _streamTask = null;
        _stream = null;
        _ffmpeg = null;
        _videoPath = "";

        if (cts == null)
            return;

		Console.WriteLine("Stopping Video Stream");

		cts.Cancel();

        try
        {
            if (task != null)
                await task;
        }
        catch (OperationCanceledException)
        {
        }
        catch (IOException)
        {
        }
        finally
        {
            // Signal EOF only once the writer has stopped using the pipe.
            stream?.Dispose();
            cts.Dispose();
        }

        Console.WriteLine("Stream Task done.");

        if (ffmpeg != null)
        {
            await Task.Run(() => ffmpeg.WaitForExit());
            ffmpeg.Dispose();
        }

        Console.WriteLine("FFMPEG done.");

        // The caller already runs off the UI thread. Finish before publishing the report.
        if (!string.IsNullOrWhiteSpace(videoPath) &&
            File.Exists(videoPath) &&
            File.Exists(audioPath))
        {
            MuxAudioVideo(videoPath, audioPath);
        }
    }
}
