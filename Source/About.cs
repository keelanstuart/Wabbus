using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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
	}
}
