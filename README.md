<p>
  <img src="./Images/Splash.png" align="left" width="30%" />
  It may have a silly name, but Wabbus is a seriously low-friction capture system that lets users instantly record voice,
  screenshots, video, and plugin-defined metadata directly from live software and visualizers to create richly searchable
  reports that preserve the context needed for testing, debugging, analysis, and AI-assisted workflows.
  <br><br>
  Its unique ability to attach record buttons to any window makes Wabbus a powerful experience acquisition tool, where
  the cost of preserving a moment of interest is little more than the time it takes to describe it.
</p>
<br clear="left" />

<h2>What do you mean "moment of interest"?</h2>
<p>
  <ul>
    <li>Defects</li>
    <li>Observations</li>
    <li>Requirements</li>
    <li>Usability issues</li>
    <li>AI training examples</li>
    <li>...other, super-secret, application-specific things that <b>only you</b> know about?!</li>
  </ul>
  <br>
  Wabbus has you covered. Literally anything that's important - in context! See a UI problem? Click Wabbus' video tag button
  and speak into your microphone. Describe the problem out loud as you demonstrate it. When finished, click the button again
  and voila! Wabbus will collect your audio, video, a screenshot, and optionally transcribe and summarize your words, then
  store it all in a SQLite database.
  <br><br>
  The important thing is that <b>you stored the moment without ever leaving the context</b>. No switching to
  some other application (or more than one!) to save images, no hand-written notes, and absolutely no breaking your flow.
</p>
<br>

<h2>Sharing is caring</h2>
<p>
  Have more than one person testing? Point Wabbus at a shared database and multiple users can add, review, and search
  reports simultaneously. Wabbus stores the network-qualified username, computer name, time, and window name for every
  capture. With its integrated, straightforward plug-in system, Wabbus can even store metadata like software versions,
  geospatial locations, simulation parameters, or any other domain-specific values that only <i>you</i> know about and
  find meaningful.
  <br><br>
  Best of all, with Wabbus' report browser, you can view all the reports and filter them by creator name, window title, or
  transcript content... and restore your application to a previous state (using your own metadata) with just a double-click.
  <br><br>
  Need a simple, portable way to send reports to others outside your organization? Export to HTML and print to PDF.
  <br>
  <a href="./Images/Example_ReportExport.pdf">Bob's your uncle</a>.
</p>
<br>
<h2>So, how's Wabbus work <i>exactly</i>?</h2>
<p>
  <img src="./Images/Example_SystemTray.png" align="right" width="20%" />
  Wabbus lives on your system tray... by right-clicking the Wabbus icon and using the context menu there, you can access
  the settings dialog, change the output folder, and toggle visibility for Wabbus' two main components: the <b>Action Panel</b>
  (the buttons that attach to applications) and the <b>Report Browser</b> that lets you review reports. When you start
  developing plug-ins, there's also a Debug Console. Wabbus could sit quietly, invisibly in the background, waiting for your
  application to pop up... and then <b><i>boom</i></b>! You see the tag buttons appear.
</p>
<br>
<p>
  <img src="./Images/Example_TagButtons.png" align="left" width="45%" />
  Shown here attached to <a href="qgis.org">QGIS</a> (a FOSS geospatial software package), the <b>Action Panel</b> has the <b>Tag Buttons</b>
  that let you start and stop recording. It normally sits just to the left of the Windows system buttons on an application
  window's title bar (it's adjustable, but we'll get to that later).
  <br><br>
  Once you click either the <b>Tag</b> or <b>Video Tag</b> button, it will begin to flash and the other button will be
  disabled, indicating that you are actively recording. Speak into your microphone and navigate / demonstrate within the
  application (when creating a <b>Video Tag</b>) and click the same button again when you are done. Wabbus limits your
  recordings to 60 seconds and will automatically stop recording after that time has elapsed if you forget to stop it yourself.
  <br><br>
  Once complete, your recording is processed in the background, transcribing the text of your audio and optionally
  generating a summary. That text, along with any media, is stored in a SQLite database file and an associated media folder,
  respectively.
</p>
<br>
<p>
  <img src="./Images/Example_ReportBrowser.png" align="right" width="65%" />
  To review your captures, open the <b>Report Browser</b>. It will display a thumbnail from your recording session, the
  transcription / summary, and temporo-spatial details like user and computer names, time, and window title. It can also
  open your visual media, play back your audio, and if you've written a plug-in, pass any captured metadata back to it,
  allowing you to restore state and reproduce exactly what the user saw.
  <br><br>
  In this QGIS example case, the viewport extents and zoom level are captured at record time and restored when you
  double-click on a row in the Report Browser. That's powerful.
</p>
<br>

<h2>Plug-ins, you say?</h2>
<p>
  <img src="./Images/Example_Settings.png" align="left" width="40%" />
  That's right: Wabbus does plug-ins, too. Open the <b>Settings</b> dialog to access the plug-in list and generate new
  plug-ins using the <b>Plug-in Wizard</b>. Just provide a source file location, name, and partial title bar text (used to
  identify windows that you care about) and Wabbus will spit out boilerplate C# code for you.
  <img src="./Images/Example_PluginWizard.png" align="right" width="40%" />
  <br>
  <br clear="right">
</p>
<div style="clear:both;"><p>
  <pre><code>
// Wabbus "My New Plugin" plugin, generated 5/29/2026 9:03:09 AM by keela

using System;
using System.Runtime;
using System.Text.Json;
using Wabbus;

namespace Wabbus.UserPlugins
{
	public sealed class _06ad87f_7b9f_4b7e_a16d_3125fb2357eb : Wabbus.IWabbusPlugin
	{

		// A sample data structure to de/serialize by your plugin
		protected struct myMetadata
		{
			public myMetadata() { }

			public string Foo { get; set; } = "";             // Sample string
			public DateTime Bar { get; set; } = DateTime.Now; // Sample DateTime

			// ... add or remove whatever you need
		};

		// A stable GUID for this plugin.
		public System.Guid Guid => new("7be8630f-cb68-4ac9-beba-9702de71ce63");

		// A human-friendly display name for this plugin.
		public string Name => "My New Plugin";

		// Returns true if the plugin handles a given window, false if it does not.
		public bool CanHandleWindow(string windowTitle, System.IntPtr hwnd)
		{
			// Return true if this plugin should handle the target window.
			// Example:
			return windowTitle.Contains("Partial Titlebar Text", StringComparison.OrdinalIgnoreCase);
		}

		// Activates the plugin in capture mode; returns a string (probably json). Called immediately before capture begins.
		public string CaptureMetadata(System.IntPtr hwnd)
		{
			// Called immediately before Wabbus begins recording.
			// Collect whatever application-specific data you need here.
			// Return JSON, XML, plain text, or any string format this plugin understands.

			myMetadata metadata = new myMetadata
			{
				Foo = "wabbus",
				Bar = DateTime.Now
			};

			return JsonSerializer.Serialize(metadata);
		}

		// Activates the plugin in use mode; takes the string from a previous CaptureMetadata call. Called when the user double-clicks a row in the Report Browser window.
		public void UseMetadata(System.IntPtr hwnd, string metadata)
		{
			// Called when the user double-clicks a report associated with this plugin.
			// Use the metadata previously returned by CaptureMetadata().

			if (string.IsNullOrWhiteSpace(metadata))
				return;

			myMetadata? d = JsonSerializer.Deserialize<myMetadata>(metadata);

			// Example:
			// Navigate the target application, restore context, etc.
		}

	}
}
  </code></pre>
</p></div>
