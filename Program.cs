using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Wabbus
{
	internal static class Program
	{
		public static Settings _settings = new Settings();

		public static TrayContext? _trayContext;

		public static PluginManager _pluginManager { get; } = new PluginManager();

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			if (!CaptureSession.InitializeSystem())
			{
				MessageBox.Show(
					"Wabbus is already running!",
					"Wabbus",
					MessageBoxButtons.OK,
					MessageBoxIcon.Information);

				return;
			}

			_settings = Settings.LoadOrCreate();

			ApplicationConfiguration.Initialize();
			Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			ShowSplash();

			TrayContext.SetConsoleVisible(_settings.ConsoleVisible);

			// Load enabled plugins now
			foreach (var plugin in _settings.Plugins)
			{
				if (plugin.Enabled)
					_pluginManager.LoadPlugin(plugin.Path);
			}

			Application.Run(_trayContext = new TrayContext());

			CaptureSession.ShutdownSystem();
		}

		private static void ShowSplash()
		{
			using var splash = new SplashScreen
			{
				FadeIntervalMs = 25,
				FadeStep = 0.08,
				HoldDurationMs = 1200,
				SplashImage = Properties.Resources.Image_Splash
			};

			Application.Run(splash);
		}
	}
}
