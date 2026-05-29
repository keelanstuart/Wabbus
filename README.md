<p>
  <img src="./Images/Splash.png" align="left" width="30%" />
  It may have a silly name, but Wabbus is a seriously low-friction capture system that lets users instantly record voice,
  screenshots, video, and plugin-defined metadata directly from live software and visualizers to create richly searchable
  reports that preserve the context needed for testing, debugging, analysis, and AI-assisted workflows.
  <br><br>
  Its unique ability to attach record buttons to any window makes Wabbus a powerful moment capture tool, where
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
  Have more than one person testing? Point Wabbus at a shared network location and multiple users can add, review, and search
  reports simultaneously. Wabbus stores the network-qualified username, computer name, time, and window name for every
  capture. With its integrated, straightforward plug-in system, Wabbus can even store metadata like software versions,
  simulation parameters, or any other domain-specific values (like geospatial locations) that only <i>you</i> know about and
  find meaningful.
  <br><br>
  Best of all, with Wabbus' report browser, you can view all the reports and filter them by creator name, window title, or
  transcript content... and restore your application to a previous state (using your own metadata) with just a double-click.
  <br><br>
  Need a simple, portable way to send reports to others outside your organization? Export to HTML and print to PDF.
  <br>
  <a href="./Media/Example_ReportExport.pdf">Bob's your uncle</a>.
</p>
<br>

<h2>So, how's Wabbus work <i>exactly</i>?</h2>
<p>
  <img src="./Media/Example_SystemTray.png" align="right" width="20%" />
  Wabbus lives on your system tray... by right-clicking the Wabbus icon and using the context menu there, you can access
  the settings dialog, change the output folder, and toggle visibility for Wabbus' two main components: the <b>Action Panel</b>
  (the buttons that attach to applications) and the <b>Report Browser</b> that lets you review reports. When you start
  developing plug-ins, there's also a Debug Console. Wabbus can sit quietly in the background waiting for your target application to appear. The moment it does, the tag buttons attach themselves to the application's title bar.
</p>
<br>
<p>
  <img src="./Media/Example_TagButtons.png" align="left" width="45%" />
  Shown here attached to <a href="https://qgis.org">QGIS</a> (a FOSS geospatial software package), the <b>Action Panel</b> has the <b>Tag Buttons</b>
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
  <img src="./Media/Example_ReportBrowser.png" align="right" width="65%" />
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
  <img src="./Media/Example_Settings.png" width="48%" />
  <img src="./Media/Example_PluginWizard.png" width="48%" />
  <br><br>
  That's right: Wabbus can collect, store, and <i>re-</i>store your domain-specific metadata. Open the <b>Settings</b> dialog
  to access the plug-in list and generate new plug-ins using the <b>Plug-in Wizard</b>. Just provide a source file location,
  name, and partial title bar text (used to identify windows that you care about) and Wabbus will spit out boilerplate C# code for you.
  Your code is compiled and loaded on the fly, without the need for any external compilers or tools.
</p>
<br>
<p>
  You simply implement the interface below and Wabbus will do the rest.
  <br>

```csharp
public interface IWabbusPlugin
{
    [Description("A stable GUID for this plugin.")]
    System.Guid Guid { get; }

    [Description("A human-friendly display name for this plugin.")]
    string Name { get; }

    [Description("Returns true if the plugin handles a given window, false if it does not.")]
    bool CanHandleWindow(string windowTitle, IntPtr hwnd);

    [Description("Activates the plugin in capture mode; returns a string.")]
    string CaptureMetadata(IntPtr hwnd);

    [Description("Activates the plugin in use mode.")]
    void UseMetadata(IntPtr hwnd, string metadata);
}
```
</p>
<br>

<h2>"This is too good to be true. How much will a license cost me?"</h2>
<p>
  It's free! <i>(but you knew that, since you're here checking out the source!)</i>
  <br><br>
  Your legal department can rest easy; Wabbus is released under the Mozilla Public License 2.0 (MPL) to promote
  maximum adoption, build a healthy community, and ensure that your plug-ins remain <i>yours</i> and never
  become infected by an onerous license.
</p>
<br>

<h2>Consulting</h2>
<p>
  I am available to help you, or your organization, build plug-ins or to extend Wabbus. Please
  <a href="mailto:keelanstuart@gmail.com">contact me</a> to work something out.
</p>
