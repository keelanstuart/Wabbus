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

using System.Diagnostics;
using System.Net;
using System.Text;
using System.Text.Json;

namespace Wabbus
{
	public static class Export
	{
		public static void Html(IEnumerable<Report> reports, string outputHtmlPath)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(outputHtmlPath) ?? ".");

			static string H(string? s) => WebUtility.HtmlEncode(s ?? "");

			static string FileUri(string path)
			{
				if (string.IsNullOrWhiteSpace(path))
					return "";

				return new Uri(Path.GetFullPath(path)).AbsoluteUri;
			}

			static string PrettyJsonOrText(string text)
			{
				if (string.IsNullOrWhiteSpace(text))
					return "";

				try
				{
					using var doc = JsonDocument.Parse(text);
					return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions
					{
						WriteIndented = true
					});
				}
				catch
				{
					return text;
				}
			}

			var sb = new StringBuilder();

			sb.AppendLine("<!doctype html>");
			sb.AppendLine("<html>");
			sb.AppendLine("<head>");
			sb.AppendLine("<meta charset=\"utf-8\">");
			sb.AppendLine("<title>Wabbus Report Export</title>");
			sb.AppendLine("""
		<style>
		body {
			font-family: Segoe UI, Arial, sans-serif;
			margin: 32px;
			color: #222;
			background: #f5f5f5;
		}
		h1 { margin-bottom: 4px; }
		.export-meta { color: #666; margin-bottom: 24px; }
		.report {
			background: white;
			border: 1px solid #ccc;
			border-radius: 10px;
			padding: 18px;
			margin: 0 0 24px 0;
			box-shadow: 0 2px 8px rgba(0,0,0,0.08);
			page-break-inside: avoid;
		}
		.report-header {
			display: flex;
			justify-content: space-between;
			gap: 16px;
			border-bottom: 1px solid #ddd;
			padding-bottom: 8px;
			margin-bottom: 12px;
		}
		.report-title {
			font-size: 1.2em;
			font-weight: 600;
		}
		.report-type {
			color: #555;
		}
		.path-value {
			font-family: Consolas, monospace;
			font-size: 0.95em;
		}
		.meta-grid {
			display: grid;
			grid-template-columns: 140px 1fr;
			gap: 4px 12px;
			margin-bottom: 14px;
		}
		.meta-label {
			font-weight: 600;
			color: #555;
		}
		.transcript {
			white-space: pre-wrap;
			background: #fafafa;
			border: 1px solid #ddd;
			border-radius: 6px;
			padding: 10px;
		}
		.meta-grid div,
		.transcript,
		pre {
			overflow-wrap: break-word;
			word-wrap: break-word;
			word-break: break-word;
		}
		.screenshot {
			max-width: 100%;
			max-height: 520px;
			border: 1px solid #ccc;
			border-radius: 6px;
			margin: 8px 0;
		}
		.media {
			margin-top: 12px;
		}
		audio, video {
			display: block;
			max-width: 100%;
			margin: 8px 0;
		}
		pre {
			white-space: pre-wrap;
			word-break: break-word;
			background: #f7f7f7;
			border: 1px solid #ddd;
			border-radius: 6px;
			padding: 10px;
		}
		a { color: #0645ad; }
		@media print {
			body { background: white; margin: 0.5in; }
			.report { box-shadow: none; border-color: #999; }
			video, audio { display: none; }
			.no-print { display: none; }
		}
		</style>
		""");
			sb.AppendLine("</head>");
			sb.AppendLine("<body>");

			var reportList = reports.ToList();

			sb.AppendLine("<h1>Wabbus Report Export</h1>");
			sb.AppendLine($"<div class=\"export-meta\">Exported {DateTime.Now:yyyy-MM-dd HH:mm:ss} &mdash; {reportList.Count} report(s)</div>");

			foreach (var r in reportList)
			{
				string audio = r.AudioPath;
				string screenshot = r.ScreenshotPath;
				string video = r.VideoPath;

				bool hasAudio = File.Exists(audio);
				bool hasScreenshot = File.Exists(screenshot);
				bool hasVideo = File.Exists(video);

				sb.AppendLine("<section class=\"report\">");

				sb.AppendLine("<div class=\"report-header\">");
				sb.AppendLine($"<div class=\"report-title\">Report #{r.Id}</div>");
				sb.AppendLine($"<div class=\"report-type\">{H(r.GetReportTypeName(r._report_type))}</div>");
				sb.AppendLine("</div>");

				sb.AppendLine("<div class=\"meta-grid\">");
				sb.AppendLine($"<div class=\"meta-label\">Created</div><div>{H(r.CreationTimeUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"))}</div>");
				sb.AppendLine($"<div class=\"meta-label\">Creator</div><div>{H(r.Creator)}</div>");
				sb.AppendLine($"<div class=\"meta-label\">Machine</div><div>{H(r.MachineName)}</div>");
				sb.AppendLine($"<div class=\"meta-label\">Window</div><div>{H(r.WindowTitle)}</div>");
				sb.AppendLine($"<div class=\"meta-label\">Base media path</div><div class=\"path-value\">{H(r._base_media_path)}</div>");
				sb.AppendLine("</div>");

				sb.AppendLine("<h3>Transcript</h3>");
				sb.AppendLine($"<div class=\"transcript\">{H(r.Transcript)}</div>");

				sb.AppendLine("<h3>Media</h3>");
				sb.AppendLine("<div class=\"media\">");

				if (hasScreenshot)
				{
					sb.AppendLine("<div class=\"media\">");
					sb.AppendLine($"<a href=\"{FileUri(screenshot)}\"><img class=\"screenshot\" src=\"{FileUri(screenshot)}\" alt=\"Screenshot for report {r.Id}\"></a>");
					sb.AppendLine("</div>");
				}

				if (hasAudio)
				{
					sb.AppendLine($"<div class=\"no-print\"><a href=\"{FileUri(audio)}\">Audio file</a></div>");
					sb.AppendLine($"<audio controls src=\"{FileUri(audio)}\"></audio>");
				}

				if (hasVideo)
				{
					sb.AppendLine($"<div class=\"no-print\"><a href=\"{FileUri(video)}\">Video file</a></div>");
					sb.AppendLine($"<video controls src=\"{FileUri(video)}\"></video>");
				}

				sb.AppendLine("</div>");

				if (r._plugin_metadata != null && r._plugin_metadata.Count > 0)
				{
					sb.AppendLine("<h3>Plugin Metadata</h3>");

					foreach (var item in r._plugin_metadata)
					{
						// if the plugin is loaded, use it's name and not just the Guid
						var plugin = Program._pluginManager.GetPlugin(item.Item1);
						var plugin_name = (plugin != null) ? plugin.Name : "Unknown Plug-in";

						sb.AppendLine($"<h4>{plugin_name} ({H(item.Item1.ToString())})</h4>");
						sb.AppendLine($"<pre>{H(PrettyJsonOrText(item.Item2))}</pre>");
					}
				}

				sb.AppendLine("</section>");
			}

			sb.AppendLine("</body>");
			sb.AppendLine("</html>");

			File.WriteAllText(outputHtmlPath, sb.ToString(), Encoding.UTF8);
		}
	}
}