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
		public static event Action? ReportInserted;

		public static void Init(string dbPath)
		{
			var dir = Path.GetDirectoryName(dbPath)!;
			Directory.CreateDirectory(dir);

			var conn = new SqliteConnection($"Data Source={dbPath}");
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


				conn.Close();
			}
		}


#if true
		public static void InsertReport(string dbPath, Report report)
		{
			using var conn = new SqliteConnection($"Data Source={dbPath}");
			conn.Open();

			using var tx = conn.BeginTransaction();

			try
			{
				using var cmdInsertReport = conn.CreateCommand();
				cmdInsertReport.Transaction = tx;

				cmdInsertReport.CommandText =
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

				cmdInsertReport.Parameters.AddWithValue("$report_type", report._report_type);
				cmdInsertReport.Parameters.AddWithValue("$creation_time_utc", report._creation_time_utc.ToString("o"));
				cmdInsertReport.Parameters.AddWithValue("$creator", report._creator ?? "");
				cmdInsertReport.Parameters.AddWithValue("$machine_name", report._machine_name ?? "");
				cmdInsertReport.Parameters.AddWithValue("$window_title", report._window_title ?? "");
				cmdInsertReport.Parameters.AddWithValue("$base_media_path", report._base_media_path ?? "");
				cmdInsertReport.Parameters.AddWithValue("$transcript", report._transcript ?? "");

				long reportId = (long)(cmdInsertReport.ExecuteScalar() ?? 0);

				if (report._plugin_metadata != null)
				{
					foreach (var item in report._plugin_metadata)
					{
						using var cmdInsertMetadata = conn.CreateCommand();
						cmdInsertMetadata.Transaction = tx;

						cmdInsertMetadata.CommandText =
							"INSERT INTO plugin_metadata (" +
							" report_id," +
							" plugin_guid," +
							" metadata" +
							") VALUES (" +
							" $report_id," +
							" $plugin_guid," +
							" $metadata" +
							");";

						cmdInsertMetadata.Parameters.AddWithValue("$report_id", reportId);
						cmdInsertMetadata.Parameters.AddWithValue("$plugin_guid", item.Item1.ToString());
						cmdInsertMetadata.Parameters.AddWithValue("$metadata", item.Item2 ?? "");

						cmdInsertMetadata.ExecuteNonQuery();
					}
				}

				tx.Commit();

				ReportInserted?.Invoke();
			}
			catch
			{
				tx.Rollback();
				throw;
			}
		}
#else
		public static void InsertReport(string dbPath, Report report)
		{
			var conn = new SqliteConnection($"Data Source={dbPath}");
			if (conn != null)
			{
				conn.Open();

				// get the last record id (sigh)
				// it can fail and throw, so catch exceptions (even if they're ignored)
				int id = 0;
				var query_get_id = conn.CreateCommand();
				query_get_id.CommandText = "SELECT id from reports ORDER BY id DESC LIMIT 1;";
				var id_reader = query_get_id.ExecuteReader();
				if (id_reader != null)
				{
					try
					{
						id_reader.Read();
						id = (int)id_reader.GetInt64(0);
					}
#pragma warning disable CS0168
					catch (Exception ex)
					{
						// We don't necessarily need to DO anything here, just don't unwind out of this function... id ==
					}
#pragma warning restore CS0168
				}

				// increment so the plugin metadata knows where to point
				id++;

				using (var tx = conn.BeginTransaction())
				{
					var cmd_insert_report = conn.CreateCommand();
					cmd_insert_report.CommandText =
						"INSERT INTO reports (" +
						" report_type," +
						" creation_time_utc, creator," +
						" machine_name, window_title," +
						" base_media_path, transcript" +
						") VALUES (" +
						" $report_type," +
						" $creation_time_utc, $creator," +
						" $machine_name, $window_title," +
						" $base_media_path, $transcript);";

					cmd_insert_report.Parameters.AddWithValue("$report_type", report._report_type);
					cmd_insert_report.Parameters.AddWithValue("$creation_time_utc", report._creation_time_utc.ToString("o"));
					cmd_insert_report.Parameters.AddWithValue("$creator", report._creator ?? "");
					cmd_insert_report.Parameters.AddWithValue("$machine_name", report._machine_name ?? "");
					cmd_insert_report.Parameters.AddWithValue("$window_title", report._window_title ?? "");
					cmd_insert_report.Parameters.AddWithValue("$base_media_path", report._base_media_path ?? "");
					cmd_insert_report.Parameters.AddWithValue("$transcript", report._transcript ?? "");

					cmd_insert_report.ExecuteNonQuery();

					if (report._plugin_metadata != null)
					{
						for (int i = 0; i < report._plugin_metadata.Count; i++)
						{
							var cmd_insert_metadata = conn.CreateCommand();
							cmd_insert_metadata.CommandText =
								"INSERT INTO plugin_metadata (" +
								" report_id," +
								" plugin_guid," +
								" metadata" +
								") VALUES (" +
								" $report_id," +
								" $plugin_guid," +
								" $metadata);";

							cmd_insert_metadata.Parameters.AddWithValue("$report_id", id);
							cmd_insert_metadata.Parameters.AddWithValue("$plugin_guid", report._plugin_metadata[i].Item1.ToString());
							cmd_insert_metadata.Parameters.AddWithValue("$metadata", report._plugin_metadata[i].Item2);

							cmd_insert_metadata.ExecuteNonQuery();
						}
					}

					tx.Commit();
				}

				ReportInserted?.Invoke();

				conn.Close();
			}
		}
#endif

		public static void DeleteById(string dbPath, long id)
		{
			using (var conn = new SqliteConnection($"Data Source={dbPath}"))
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
			Transcript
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

			var conn = new SqliteConnection($"Data Source={dbPath}");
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
					" r.transcript " +
					"FROM reports r ";

				if (!string.IsNullOrWhiteSpace(filter))
				{
					var terms = filter.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
					var whereParts = new List<string>();

					for (int i = 0; i < terms.Length; i++)
					{
						var param = $"$p{i}";

						whereParts.Add(
							"(" +
							$"r.transcript LIKE '%' || {param} || '%' " +
							$"OR r.creator LIKE '%' || {param} || '%' " +
							$"OR r.window_title LIKE '%' || {param} || '%' " +
							")");

						query_reports_cmd.Parameters.AddWithValue(param, terms[i]);
					}

					if (whereParts.Count > 0)
						reports_query_sql += "WHERE " + string.Join(" AND ", whereParts) + " ";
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

	}
}