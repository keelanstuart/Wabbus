<p>
  <img src="./Images/Splash.png" align="left" width="30%" />
  It may have a silly name, but Wabbus is a seriously low-friction capture system that lets users instantly record voice,
  screenshots, video, and plugin-defined metadata directly from live software and visualizers to create richly searchable
  reports that preserve the context needed for testing, debugging, analysis, and AI-assisted workflows.
  <br><br>
  Its unique ability
  to attach record buttons to any window makes Wabbus a powerful experience acquisition tool, where the cost of preserving a
  moment of interest is little more than the time it takes to describe it.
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
    <li>...Even application-specific metadata!</li>
  </ul>
  Literally anything that's important - in context! See a UI problem? Click Wabbus' video tag button and speak into your
  microphone. Describe the problem out loud as you demonstrate it. When finished, click the button again and voila! Wabbus
  will collect your audio, video, a screenshot, and optionally transcribe and summarize your words, then store it all in a
  SQLite database.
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
</p>
<br>
<h2>So, how's Wabbus work <i>exactly</i>?</h2>
<p>
  <img src="./Images/Example_SystemTray.png" align="right" width="20%" />
  Wabbus lives on your system tray... by right-clicking the Wabbus icon and using the context menu there, you can access
  the settings dialog, change the output folder, and toggle visibility for Wabbus' two main components: the <b>Action Panel</b>
  (the buttons that attach to applications) and the <b>Report Browser</b> that lets you review reports. When you start
  developing plug-ins, there's also a Debug Console.
</p>
