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
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Wabbus;

namespace Wabbus
{
	public partial class About : Form
	{
		private TrayContext? _context = null;

		public About(TrayContext context)
		{
			_context = context;

			InitializeComponent();

			WabbusLink.Links.Clear();
			WabbusLink.Links.Add(0, WabbusLink.Text.Length, "https://github.com/keelanstuart/Wabbus");
		}

		private void WabbusLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
			{
				FileName = e.Link?.LinkData?.ToString(),
				UseShellExecute = true
			});
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			_context?.CloseAboutDialog();
			base.OnFormClosing(e);
		}

		private void About_Shown(object sender, EventArgs e)
		{
			string vs = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? ""; 
			if (vs.Length > 0)
				Text += $"  v{vs}";
		}
	}
}
