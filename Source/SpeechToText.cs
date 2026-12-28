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
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Wabbus;

namespace Wabbus
{
	namespace SpeechToText
	{
		public static class Summarizer
		{
			public static string CleanInput(string input)
			{
				if (string.IsNullOrWhiteSpace(input))
					return string.Empty;

				// Normalize line endings
				input = input.Replace("\r\n", "\n")
							 .Replace('\r', '\n');

				// Split into lines, trim, remove empties
				var lines = input
					.Split('\n', StringSplitOptions.RemoveEmptyEntries)
					.Select(line => line.Trim())
					.Where(line => !string.IsNullOrWhiteSpace(line));

				return string.Join(" ", lines);
			}

			public static async Task<string> TrySummarizeAsync(string txtPath)
			{
				if (string.IsNullOrWhiteSpace(txtPath) || !File.Exists(txtPath))
					return "";

				string text = await File.ReadAllTextAsync(txtPath, Encoding.UTF8).ConfigureAwait(false);
				string cleaned_text = CleanInput(text);

				try
				{
					string sumPath = Path.ChangeExtension(txtPath, string.Empty) + "summary.txt";

					var psi = new ProcessStartInfo
					{
						FileName = "cmd.exe",
						UseShellExecute = false,
						RedirectStandardOutput = true,
						RedirectStandardError = true,
						CreateNoWindow = true
					};

					psi.ArgumentList.Add("/c");
					psi.ArgumentList.Add("llama-cli");
					psi.ArgumentList.Add("-m");
					psi.ArgumentList.Add(Program._settings.SummarizationModel);
					psi.ArgumentList.Add("-sys");
					psi.ArgumentList.Add(
						"You rewrite prompts as more concise, but no less factual phrases. " +
						"Remove filler and expletives, but retain important objects, concepts, and verbs. " +
						"Output only the rewritten text; no commentary or explanations. " +
						"If the prompt is already in a compact form, return it directly.");
					psi.ArgumentList.Add("--simple-io");
					psi.ArgumentList.Add("--no-display-prompt");
					psi.ArgumentList.Add("--log-disable");
					psi.ArgumentList.Add("--no-perf");
					psi.ArgumentList.Add("--single-turn");
					psi.ArgumentList.Add("--no-warmup");
					psi.ArgumentList.Add("-p");
					psi.ArgumentList.Add(cleaned_text);

					using var process = Process.Start(psi)!;
					var error = await process.StandardError.ReadToEndAsync();
					var output = await process.StandardOutput.ReadToEndAsync();
					await process.WaitForExitAsync();

					int summaryEnd = output.LastIndexOf('[');
					if (summaryEnd == -1)
						return cleaned_text;

					int transcriptionPos = output.LastIndexOf(cleaned_text, summaryEnd - 1, StringComparison.InvariantCultureIgnoreCase);
					int summaryStart;

					if (transcriptionPos != -1)
					{
						summaryStart = transcriptionPos + cleaned_text.Length;
					}
					else
					{
						const string truncatedMarker = "(truncated)";

						int truncatedPos = output.LastIndexOf(truncatedMarker, summaryEnd - 1, StringComparison.InvariantCultureIgnoreCase);
						if (truncatedPos == -1)
							return cleaned_text;

						summaryStart = truncatedPos + truncatedMarker.Length;
					}

					string summary = output.Substring(summaryStart, summaryEnd - summaryStart).Trim();
					await File.WriteAllTextAsync(sumPath, summary);

					return summary;
				}
				catch
				{
					return cleaned_text;
				}
			}
		}

		public static class Whisper
		{
			public static async Task<string> TryTranscribeAsync(string wavPath, string txtPath)
			{
				try
				{
					// remove the extension
					string tp = Path.ChangeExtension(txtPath, null);

					if (string.IsNullOrWhiteSpace(wavPath) || !File.Exists(wavPath))
						return "";

					// Decide paths
					string whisperExe = @"whisper.cpp\whisper-cli.exe";
					string modelPath = Program._settings.LanguageModel;

					if (string.IsNullOrWhiteSpace(whisperExe) || !File.Exists(whisperExe))
						return "";

					if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(@"whisper.cpp\" + modelPath))
						return "";

					// Remove old output if present to avoid reading stale text
					try { File.Delete(txtPath); } catch { }

					// Quote arguments safely
					static string Q(string s) => "\"" + s.Replace("\"", "\\\"") + "\"";

					int threads = Math.Clamp(Environment.ProcessorCount / 2, 1, 16);
					string args =
						$"-t {threads} -m {Q(modelPath)} " +
						$"-f {Q(wavPath)} " +
						"-otxt " +
						$"-of {Q(tp)}";

					var (exitCode, stdout, stderr) = await Helper.RunProcessAsync(whisperExe, args).ConfigureAwait(false);

					if (exitCode != 0)
						return $"Transcription error: {exitCode}";

					// Wait briefly for file to appear
					for (int i = 0; i < 20 && !File.Exists(txtPath); i++)
						await Task.Delay(10).ConfigureAwait(false);

					if (!File.Exists(txtPath))
						return "";

					// Read transcript
					var text = await File.ReadAllTextAsync(txtPath, Encoding.UTF8).ConfigureAwait(false);
					return text.Trim();
				}
				catch (OperationCanceledException)
				{
					return "";
				}
				catch
				{
					return "";
				}
			}
		}
    }
}
