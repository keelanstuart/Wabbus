using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wabbus
{
	namespace SpeechToText
	{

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
					string whisperExe = "whisper-cli.exe";
					string modelPath = Program._settings.LanguageModel;

					if (string.IsNullOrWhiteSpace(whisperExe) || !File.Exists(whisperExe))
						return "";

					if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
						return "";

					// Remove old output if present to avoid reading stale text
					try { if (File.Exists(tp)) File.Delete(tp); } catch { }

					// Quote arguments safely
					static string Q(string s) => "\"" + s.Replace("\"", "\\\"") + "\"";

					// You can add options here: -l en, -nt, -mc, etc.
					string args =
						$"-m {Q(modelPath)} " +
						$"-f {Q(wavPath)} " +
						"-otxt " +
						$"-of {Q(tp)}";

					var (exitCode, stdout, stderr) = await Helper.RunProcessAsync(whisperExe, args).ConfigureAwait(false);

					if (exitCode != 0)
						return "";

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
