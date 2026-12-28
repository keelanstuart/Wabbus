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

using Microsoft.CodeAnalysis;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Automation;
using static System.Net.Mime.MediaTypeNames;
using static Win32;

namespace Wabbus
{
	public class CaptureSession
	{
		private static CaptureSession? ActiveSession = null;
		private static List<CaptureSession> PendingSessions = new List<CaptureSession>();
		private static Mutex? _sessionMutex;

		public static bool InitializeSystem()
		{
			const string mutexName = @"Global\Wabbus_Session";

			bool createdNew;
			_sessionMutex = new Mutex(initiallyOwned: false, name: mutexName, createdNew: out createdNew);

			return createdNew;
		}

		public static void ShutdownSystem()
		{
			// The active sessions will remove themselves as they finish... wait until they're all done.
			while (PendingSessions.Count > 0)
				Thread.Sleep(100);

			_sessionMutex?.Dispose();
		}

		public enum VideoMode
		{
			None,
			Screenshot,
			Video
		}

		public enum AudioMode
		{
			None,
			Speech,
			Text
		}

		protected string _dbpath;
		protected string _media_path;
		protected VideoMode _video_mode;
		protected AudioMode _audio_mode;
		protected DateTime _time;
		protected IntPtr _hwnd = 0;

		private WaveInEvent? _waveIn = null;
		private WaveFileWriter? _writer = null;

		private readonly ScreenCapture _screenCap = new();
		private CancellationTokenSource? _captureCts;
		private List<Tuple<Guid, string>> _pluginMetadata = new();

		private string _screenshotPath = "";
		private string _videoPath = "";
		private string _audioPath = "";

		public enum WabbusMedia
		{
			Screenshot,
			Video,
			Audio,
			Transcript
		}

		private static string[] ExtList = { ".png", ".mp4", ".wav", ".txt" };

		public int DurationInSeconds()
		{
			TimeSpan elapsed = DateTime.UtcNow.Subtract(_time);
			return (int)elapsed.TotalSeconds;
		}

		public CaptureSession(string dbpath, AudioMode audio_mode, VideoMode video_mode)
		{
			_dbpath = dbpath;

			string? dir;
			dir = Path.GetDirectoryName(_dbpath);
			if (dir == null)
				dir = "";
			_media_path = Path.Combine(dir, "wabbus.media");
			_audio_mode = audio_mode;
			_video_mode = video_mode;
			_time = DateTime.UtcNow;

			Directory.CreateDirectory(_media_path);
			_audioPath = GetMediaPath(WabbusMedia.Audio);
			_screenshotPath = GetMediaPath(WabbusMedia.Screenshot);
			_videoPath = GetMediaPath(WabbusMedia.Video);

			if (_audio_mode != AudioMode.None)
			{
				_waveIn = new WaveInEvent
				{
					WaveFormat = new WaveFormat(16000, 1)
				};

				_writer = new WaveFileWriter(_audioPath, _waveIn.WaveFormat);

				_waveIn.DataAvailable += (_, e) =>
				{
					_writer?.Write(e.Buffer, 0, e.BytesRecorded);
					_writer?.Flush();
				};
			}
		}

		protected string GetBaseMediaFilename()
		{
			return ("wabbuscap_" + Environment.UserName + _time.ToString("_yyyyMMdd_HHmmss_fffffff", CultureInfo.InvariantCulture));
		}

		public string GetMediaPath(WabbusMedia type)
		{
			return Path.Combine(_media_path, GetBaseMediaFilename() + ExtList[(int)type]);
		}

		public bool BeginCapture()
		{
			if (PendingSessions.Contains(this))
				return false;

			_hwnd = Helper.FindTopLevelWindowByPartialTitle(Program._settings.TargetWindowTitle);
			if (_hwnd == IntPtr.Zero)
				return false;

			if (!Win32.GetWindowRect(_hwnd, out Win32.RECT r))
				return false;

			// Go through our loaded plugins and capture any applicable metadata and save it now
			for (var i = 0; i < Program._pluginManager.NumPlugins(); i++)
			{
				var plugin = Program._pluginManager.GetPlugin(i);
				if ((plugin != null) && (plugin._plugin != null) && plugin._plugin.CanHandleWindow(Program._settings.TargetWindowTitle, _hwnd))
				{
					try
					{
						string metadata = plugin._plugin.CaptureMetadata(_hwnd);
						_pluginMetadata.Add(new Tuple<Guid, string>(plugin._plugin.Guid, metadata));
					}
					catch (Exception ex)
					{
						Console.WriteLine($"Plugin \"{plugin.Name}\" failed: {ex.Message}");
					}
				}
			}

			// ensure an even width and height so that ffmpeg can process frames
			int w = (r.Right - r.Left) & ~0x1;
			int h = (r.Bottom - r.Top) & ~0x1;

			Rectangle rect = new(r.Left, r.Top, w, h);

			_sessionMutex?.WaitOne();
			try
			{
				ActiveSession = this;
				PendingSessions.Add(this);
			}
			finally
			{
				_sessionMutex?.ReleaseMutex();
			}

			_waveIn?.StartRecording();

			// Bring the window we want to the front
			Win32.SetForegroundWindow(_hwnd);

			if (_video_mode == VideoMode.Video)
			{
				_captureCts = new CancellationTokenSource();
				_screenCap.BeginVideoCapture(rect, _videoPath, _captureCts.Token);
			}
			else if (_video_mode == VideoMode.Screenshot)
			{
				_screenCap.CaptureScreenshot(rect, _screenshotPath);
			}

			return true;
		}


		public void EndCapture(Func<CaptureSession, Task> action_func)
		{
			if (PendingSessions.Contains(this) == false)
				return;

			TrayContext.ShowBalloonTip("Recording complete - a report will appear momentarily.", ToolTipIcon.Info);

			_waveIn?.StopRecording();
			_waveIn?.Dispose();
			_waveIn = null;

			_writer?.Dispose();
			_writer = null;

			_sessionMutex?.WaitOne();
			try
			{
				ActiveSession = null;
			}
			finally
			{
				_sessionMutex?.ReleaseMutex();
			}

			_ = Task.Run(async () =>
			{
				try
				{
					if (_video_mode == VideoMode.Video)
					{
						_captureCts?.Cancel();
						_captureCts?.Dispose();
						_captureCts = null;

						await _screenCap.EndVideoCaptureAsync(_audioPath);
					}

					await action_func(this);
				}
				finally
				{
					_sessionMutex?.WaitOne();
					try
					{
						PendingSessions.Remove(this);
					}
					finally
					{
						_sessionMutex?.ReleaseMutex();
					}

					_screenCap.Dispose();
				}
			});
		}

		public async Task CreateReportAsync()
		{
			string dbdir = Path.GetDirectoryName(_dbpath) ?? "";

			var report = new Report
			{
				// Fill this out from the session
				_report_type = Report.ReportType.Unknown,
				_creator = Environment.UserDomainName + @"\" + Environment.UserName,
				_machine_name = Environment.MachineName,
				_window_title = Program._settings.TargetWindowTitle,
				_base_media_path = Path.Combine(Path.GetRelativePath(dbdir, _media_path), GetBaseMediaFilename()),
				_plugin_metadata = _pluginMetadata
			};

			// EndCapture tracks this background task through shutdown. Publish playable
			// media first, then update the same row as each text stage finishes.
			long id = Db.InsertReport(_dbpath, report);
			if (!File.Exists(_audioPath))
				return;

			string path = GetMediaPath(WabbusMedia.Transcript);
			try
			{
				string transcript = await SpeechToText.Whisper.TryTranscribeAsync(_audioPath, path);
				if (!Db.UpdateTranscript(_dbpath, id, Helper.CompactLines(transcript)))
					return;

				if (Program._settings.EnableSummarization && !string.IsNullOrWhiteSpace(transcript) && File.Exists(path))
				{
					string summary = await SpeechToText.Summarizer.TrySummarizeAsync(path);
					Db.UpdateSummary(_dbpath, id, Helper.CompactLines(summary));
				}
			}
			finally
			{
				File.Delete(path);
			}
		}
	}
}
