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

using Microsoft.CodeAnalysis.CSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Wabbus;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace Wabbus
{
	public partial class PluginWizardDlg : Form
	{
		public PluginWizardDlg()
		{
			InitializeComponent();

			 textBoxSourcePath.Text = Path.Combine(
				Path.Combine(
					Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Wabbus"),
					"Plugins",
					"myNewPlugin.cs");

			textBoxName.Text = "My New Plugin";
			textBoxWindowTitle.Text = "Partial Titlebar Text";
		}

		public static string MakeIdentifier(string input)
		{
			if (string.IsNullOrWhiteSpace(input))
				return "_";

			var sb = new StringBuilder();

			// First character
			char first = input[0];

			if (char.IsLetter(first) || first == '_')
				sb.Append(first);
			else
				sb.Append('_');

			// Remaining characters
			for (int i = 1; i < input.Length; i++)
			{
				char c = input[i];

				if (char.IsLetterOrDigit(c) || c == '_')
					sb.Append(c);
				else
					sb.Append('_');
			}

			string result = sb.ToString();

			// Handle keywords
			if (SyntaxFacts.GetKeywordKind(result) != SyntaxKind.None)
				result = "@" + result;

			return result;
		}

		private void buttonGenerate_Click(object sender, EventArgs e)
		{
			string sourcepath = textBoxSourcePath.Text;
			if (string.IsNullOrEmpty(sourcepath))
			{
				MessageBox.Show("You must provide a path to a C# source file that will be filled with the plugin boilerplate code.", "Wabbus Plugin Wizard Error", MessageBoxButtons.OK);
				return;
			}

			string title = textBoxWindowTitle.Text;
			if (string.IsNullOrEmpty(title))
			{
				MessageBox.Show("You must provide a window title - this is the window you want to attach Wabbus to.", "Wabbus Plugin Wizard Error", MessageBoxButtons.OK);
				return;
			}

			if (File.Exists(sourcepath))
			{
				if (MessageBox.Show("\"" + sourcepath + "\" already exists. Overwrite?", "Wabbus Plugin Wizard Confirm Overwrite", MessageBoxButtons.YesNo) == DialogResult.No)
					return;
			}

			string name = textBoxName.Text;
			string classname = MakeIdentifier(Guid.NewGuid().ToString());
			string code = PluginBoilerplateGenerator.Generate(classname, name, title);

			bool created = true;
			try
			{
				File.WriteAllText(sourcepath, code);
			}
#pragma warning disable CS0168
			catch (Exception ex)
			{
				created = false;
			}
#pragma warning restore CS0168
			finally
			{
				if (created)
				{
					if (MessageBox.Show("Successfuly generated your plugin! Would you like to open it now?", "Wabbus Plugin Wizard", MessageBoxButtons.YesNo) == DialogResult.Yes)
					{
						Process.Start(new ProcessStartInfo
						{
							FileName = sourcepath,
							UseShellExecute = true
						});
					}
					Close();
				}
				else
				{
					MessageBox.Show("There was an error writing to your file - is it open or read-only?", "Wabbus Plugin Wizard Error", MessageBoxButtons.OK);
				}
			}
		}

		private void buttonClose_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void buttonBrowseSource_Click(object sender, EventArgs e)
		{
			using var dialog = new OpenFileDialog();

			dialog.Filter = "C# source files (*.cs)|*.cs|All files (*.*)|*.*";
			dialog.FilterIndex = 1;
			dialog.RestoreDirectory = false;
			dialog.FileName = Path.GetFileName(textBoxSourcePath.Text);
			dialog.Multiselect = false;
			dialog.InitialDirectory = Path.GetDirectoryName(textBoxSourcePath.Text);

			if (dialog.ShowDialog() == DialogResult.OK)
				textBoxSourcePath.Text = dialog.FileName;
		}
	}
}
