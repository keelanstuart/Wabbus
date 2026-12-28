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
using System.IO;
using System.Windows.Input;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.Mime.MediaTypeNames;
using static Wabbus.Report;

namespace Wabbus
{

	public static class Db
	{
		public static event Action? ReportsChanged;

		public static void Init(string dbPath)
		{
			var dir = Path.GetDirectoryName(dbPath)!;
			Directory.CreateDirectory(dir);

			var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			if (conn != null)
			{
				conn.Open();

				// *********************************************************

				var cmd_create_reports_table = conn.CreateCommand();
				cmd_create_reports_table.CommandText =
					"CREATE TABLE IF NOT EXISTS reports (" +
					" id INTEGER PRIMARY KEY AUTOINCREMENT," +
					" report_type INTEGER," +
					" creation_time_utc TEXT NOT NULL," +
					" creator TEXT NOT NULL," +
					" machine_name TEXT NOT NULL," +
					" window_title TEXT," +
					" base_media_path TEXT," +
					" transcript TEXT" +
					");";

				cmd_create_reports_table.ExecuteNonQuery();


				// *********************************************************

				using var cmd_create_metadata_table = conn.CreateCommand();
				cmd_create_metadata_table.CommandText =
					"CREATE TABLE IF NOT EXISTS plugin_metadata (" +
					" report_id INTEGER PRIMARY KEY," +
					" plugin_guid TEXT NOT NULL," +
					" metadata TEXT," +
					" FOREIGN KEY (report_id) REFERENCES reports(id) ON DELETE CASCADE" +
					");";

				cmd_create_metadata_table.ExecuteNonQuery();


				// *********************************************************

				using var cmd_create_supplemental1_table = conn.CreateCommand();
				cmd_create_supplemental1_table.CommandText =
					"CREATE TABLE IF NOT EXISTS supplemental1 (" +
					" report_id INTEGER PRIMARY KEY," +
					" summary TEXT," +
					" bgcolor TEXT," +
					" FOREIGN KEY (report_id) REFERENCES reports(id) ON DELETE CASCADE" +
					");";

				cmd_create_supplemental1_table.ExecuteNonQuery();


				conn.Close();
			}
		}

		public static long InsertReport(string dbPath, Report report)
		{
			using var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			conn.Open();

			using var tx = conn.BeginTransaction();
			long report_id;

			try
			{
				// ***********************************************
				// insert the report

				using var insert_report_cmd = conn.CreateCommand();
				insert_report_cmd.Transaction = tx;

				insert_report_cmd.CommandText =
					"INSERT INTO reports (" +
					" report_type," +
					" creation_time_utc," +
					" creator," +
					" machine_name," +
					" window_title," +
					" base_media_path," +
					" transcript" +
					") VALUES (" +
					" $report_type," +
					" $creation_time_utc," +
					" $creator," +
					" $machine_name," +
					" $window_title," +
					" $base_media_path," +
					" $transcript" +
					"); " +
					"SELECT last_insert_rowid();";

				insert_report_cmd.Parameters.AddWithValue("$report_type", report._report_type);
				insert_report_cmd.Parameters.AddWithValue("$creation_time_utc", report._creation_time_utc.ToString("o"));
				insert_report_cmd.Parameters.AddWithValue("$creator", report._creator ?? "");
				insert_report_cmd.Parameters.AddWithValue("$machine_name", report._machine_name ?? "");
				insert_report_cmd.Parameters.AddWithValue("$window_title", report._window_title ?? "");
				insert_report_cmd.Parameters.AddWithValue("$base_media_path", report._base_media_path ?? "");
				insert_report_cmd.Parameters.AddWithValue("$transcript", report._transcript ?? "");

				report_id = (long)(insert_report_cmd.ExecuteScalar() ?? 0);

				// ***********************************************
				// insert the summary

				var supplemental1_cmd = conn.CreateCommand();
				supplemental1_cmd.Transaction = tx;

				supplemental1_cmd.CommandText =
					"INSERT INTO supplemental1 (report_id, summary, bgcolor) " +
					"VALUES ($report_id, $summary, $bgcolor);";

				string c = $"#{report._bgcolor.ToArgb():X8}";

				supplemental1_cmd.Parameters.AddWithValue("$report_id", report_id);
				supplemental1_cmd.Parameters.AddWithValue("$summary", report._summary);
				supplemental1_cmd.Parameters.AddWithValue("$bgcolor", c);

				supplemental1_cmd.ExecuteNonQuery();

				// ***********************************************
				// insert any metadata

				if (report._plugin_metadata != null)
				{
					foreach (var item in report._plugin_metadata)
					{
						using var insert_metadata_cmd = conn.CreateCommand();
						insert_metadata_cmd.Transaction = tx;

						insert_metadata_cmd.CommandText =
							"INSERT INTO plugin_metadata (" +
							" report_id," +
							" plugin_guid," +
							" metadata" +
							") VALUES (" +
							" $report_id," +
							" $plugin_guid," +
							" $metadata" +
							");";

						insert_metadata_cmd.Parameters.AddWithValue("$report_id", report_id);
						insert_metadata_cmd.Parameters.AddWithValue("$plugin_guid", item.Item1.ToString());
						insert_metadata_cmd.Parameters.AddWithValue("$metadata", item.Item2 ?? "");

						insert_metadata_cmd.ExecuteNonQuery();
					}
				}

				tx.Commit();
			}
			catch
			{
				tx.Rollback();
				throw;
			}

			ReportsChanged?.Invoke();

			return report_id;
		}

		public static bool UpdateTranscript(string dbPath, long id, string transcript)
		{
			using var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			conn.Open();

			using var cmd = conn.CreateCommand();
			cmd.CommandText = "UPDATE reports SET transcript = $text WHERE id = $id;";
			cmd.Parameters.AddWithValue("$id", id);
			cmd.Parameters.AddWithValue("$text", transcript);
			if (cmd.ExecuteNonQuery() == 0)
				return false; // Deleted while Whisper was running.

			ReportsChanged?.Invoke();
			return true;
		}

		public static void DeleteById(string dbPath, long id)
		{
			using (var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10"))
			{
				conn.Open();

				using var cmd = conn.CreateCommand();
				cmd.CommandText = "DELETE FROM reports WHERE id = $id;";
				cmd.Parameters.AddWithValue("$id", id);

				cmd.ExecuteNonQuery();

				conn.Close();
			}
		}

		public enum OrdReport
		{
			Id = 0,
			ReportType,
			CreationTime,
			Creator,
			MachineName,
			WindowTitle,
			BaseMediaPath,
			Transcript,
			Summary,
			BGColor,
		}
		public enum OrdMetadata
		{
			PluginGuid = 0,
			Metadata
		}

		public static List<Report> QueryReports(string dbPath, string filter)
		{
			var results = new List<Report>();
			string dir = Path.GetDirectoryName(dbPath) ?? "";

			var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			if (conn != null)
			{
				conn.Open();

				var query_reports_cmd = conn.CreateCommand();

				string reports_query_sql =
					"SELECT " +
					" r.id," +
					" r.report_type," +
					" r.creation_time_utc," +
					" r.creator," +
					" r.machine_name," +
					" r.window_title," +
					" r.base_media_path," +
					" r.transcript, " +
					" s.summary, " +
					" s.bgcolor " +
					"FROM reports r " +
					"LEFT JOIN supplemental1 s ON s.report_id = r.id ";

				if (!string.IsNullOrWhiteSpace(filter))
				{
					var terms = filter.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					var filter_parts = new List<string>();

					for (int i = 0; i < terms.Length; i++)
					{
						var param = $"$p{i}";

						filter_parts.Add(
							"(" +
							$"r.transcript LIKE '%' || {param} || '%' " +
							$"OR s.summary LIKE '%' || {param} || '%' " +
							$"OR r.creator LIKE '%' || {param} || '%' " +
							$"OR r.window_title LIKE '%' || {param} || '%' " +
							")");

						query_reports_cmd.Parameters.AddWithValue(param, terms[i]);
					}

					if (filter_parts.Count > 0)
						reports_query_sql += "WHERE " + string.Join(" AND ", filter_parts) + " ";
				}

				reports_query_sql += "ORDER BY r.id DESC;";
				query_reports_cmd.CommandText = reports_query_sql;

				var report_reader = query_reports_cmd.ExecuteReader();
				if (report_reader != null)
				{
					while (report_reader.Read())
					{
						var report = new Report
						{
							Id = report_reader.GetInt64((int)OrdReport.Id),
						};

						report._report_type = (Report.ReportType)report_reader.GetInt64((int)OrdReport.ReportType);

						var creationTimeText = report_reader.IsDBNull((int)OrdReport.CreationTime) ? "" : report_reader.GetString((int)OrdReport.CreationTime);
						var creationTime = Helper.TryParseDateTime(creationTimeText);
						report.CreationTimeUtc = creationTime;

						report.Creator = report_reader.IsDBNull((int)OrdReport.Creator) ? "" : report_reader.GetString((int)OrdReport.Creator);

						report.MachineName = report_reader.IsDBNull((int)OrdReport.MachineName) ? "" : report_reader.GetString((int)OrdReport.MachineName);

						report.WindowTitle = report_reader.IsDBNull((int)OrdReport.WindowTitle) ? "" : report_reader.GetString((int)OrdReport.WindowTitle);

						report._base_media_path = Path.Combine(dir ?? "", report_reader.IsDBNull((int)OrdReport.BaseMediaPath) ? "" : report_reader.GetString((int)OrdReport.BaseMediaPath));

						report.Transcript = report_reader.IsDBNull((int)OrdReport.Transcript) ? "" : report_reader.GetString((int)OrdReport.Transcript);

						report.Summary = report_reader.IsDBNull((int)OrdReport.Summary) ? "" : report_reader.GetString((int)OrdReport.Summary);

						report.BGColor = report_reader.IsDBNull((int)OrdReport.BGColor) ?
							Color.Transparent :
							Color.FromArgb(unchecked((int)Convert.ToUInt32(report_reader.GetString((int)OrdReport.BGColor).TrimStart('#'), 16)));

						report._plugin_metadata = new List<Tuple<Guid, string>>();

						results.Add(report);
					}

					report_reader.Close();
				}

				// now that the reports are loaded, get the plugin metadata from the other table using the id
				foreach (var report in results)
				{
					var query_metadata_cmd = conn.CreateCommand();

					query_metadata_cmd.CommandText =
						"SELECT " +
						" m.plugin_guid," +
						" m.metadata " +
						$"FROM plugin_metadata m WHERE m.report_id={report.Id};";

					var metadata_reader = query_metadata_cmd.ExecuteReader();
					if (metadata_reader != null)
					{
						while (metadata_reader.Read())
						{
							string gs = metadata_reader.GetString((int)OrdMetadata.PluginGuid);
							string m = metadata_reader.IsDBNull((int)OrdMetadata.Metadata) ? "" : metadata_reader.GetString((int)OrdMetadata.Metadata);
							Guid g = new Guid();
							try
							{
								g = new Guid(gs);
							}
#pragma warning disable CS0168
							catch (Exception ex)
							{
							}
#pragma warning restore CS0168

							if (report._plugin_metadata != null)
								report._plugin_metadata.Add(new Tuple<Guid, string>(g, m));
						}
					}
				}

				conn.Close();
			}

			return results;
		}

		public static void UpdateBGColor(string dbPath, long report_id, Color bgcolor)
		{
			using var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			conn.Open();

			using var cmd = conn.CreateCommand();

			cmd.CommandText =
				"INSERT INTO supplemental1 (report_id, bgcolor) " +
				"VALUES ($report_id, $bgcolor) " +
				"ON CONFLICT(report_id) DO UPDATE SET " +
				"bgcolor = excluded.bgcolor;";

			string c = $"#{bgcolor.ToArgb():X8}";

			cmd.Parameters.AddWithValue("$report_id", report_id);
			cmd.Parameters.AddWithValue("$bgcolor", c);

			cmd.ExecuteNonQuery();
		}

		public static void UpdateSummary(string dbPath, long report_id, string summary)
		{
			using var conn = new SqliteConnection($"Data Source={dbPath};Default Timeout=10");
			conn.Open();

			using var cmd = conn.CreateCommand();

			cmd.CommandText =
				"INSERT INTO supplemental1 (report_id, summary) " +
				"SELECT id, $summary FROM reports WHERE id = $report_id " +
				"ON CONFLICT(report_id) DO UPDATE SET summary = excluded.summary;";

			cmd.Parameters.AddWithValue("$report_id", report_id);
			cmd.Parameters.AddWithValue("$summary", summary);

			if (cmd.ExecuteNonQuery() > 0)
				ReportsChanged?.Invoke();
		}
	}
}