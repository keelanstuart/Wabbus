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

using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wabbus
{
	public class Report
	{
		public enum ReportType
		{
			Bug = 0,
			Suggestion,
			Question,
			Information,
			Praise,

			Unknown
		};

		public long _id = -1;
		public ReportType _report_type = 0;
		public DateTime _creation_time_utc;
		public string _creator = "";
		public string _machine_name = "";
		public string _window_title = "";
		public string _base_media_path = "";
		public string _transcript = "";
		public string _summary = "";
		public Color _bgcolor = Color.Empty;
		public List<Tuple<Guid, string>>? _plugin_metadata;

		public long Id
		{
			get => _id;
			set { _id = value; }
		}

		public DateTime CreationTimeUtc
		{
			get => _creation_time_utc;
			set {  _creation_time_utc = value; }
		}

		public string Creator
		{
			get => _creator;
			set { _creator = value; }
		}

		public string MachineName
		{
			get => _machine_name;
			set { _machine_name = value; }
		}

		public string WindowTitle
		{
			get => _window_title;
			set { _window_title = value; }
		}

		public string Transcript
		{
			get => _transcript;
			set { _transcript = value; }
		}

		public string Summary
		{
			get { return (_summary.Length > 0) ? _summary : _transcript; }
			set { _summary = value; }
		}

		public string AudioPath
		{
			get => _base_media_path + ".wav";
		}

		public string ScreenshotPath
		{
			get => _base_media_path + ".png";
		}

		public string VideoPath
		{
			get => _base_media_path + ".mp4";
		}

		public string TranscriptPath
		{
			get => _base_media_path + ".txt";
		}

		public string Details
		{
			get
			{
				string creation_time = CreationTimeUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
				return
					$"{Creator} @ {MachineName}\r\n" +
					$"{creation_time}\r\n" +
					$"{WindowTitle}";
			}
		}

		public Color BGColor
		{
			get => _bgcolor;
			set { _bgcolor = value; }
		}

		public Report()
		{
			_creation_time_utc = DateTime.UtcNow;
		}
	}
}
