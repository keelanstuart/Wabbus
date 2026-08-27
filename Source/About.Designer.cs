namespace Wabbus
{
	partial class About
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			pictureBox1 = new PictureBox();
			WabbusLink = new LinkLabel();
			label1 = new Label();
			label2 = new Label();
			((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
			SuspendLayout();
			// 
			// pictureBox1
			// 
			pictureBox1.Image = Properties.Resources.Image_Splash;
			pictureBox1.Location = new Point(-3, -3);
			pictureBox1.Name = "pictureBox1";
			pictureBox1.Size = new Size(373, 237);
			pictureBox1.TabIndex = 0;
			pictureBox1.TabStop = false;
			// 
			// WabbusLink
			// 
			WabbusLink.AutoSize = true;
			WabbusLink.Location = new Point(170, 241);
			WabbusLink.Name = "WabbusLink";
			WabbusLink.Size = new Size(114, 15);
			WabbusLink.TabIndex = 1;
			WabbusLink.TabStop = true;
			WabbusLink.Text = "Wabbus on the Web";
			WabbusLink.LinkClicked += WabbusLink_LinkClicked;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
			label1.Location = new Point(148, 131);
			label1.Name = "label1";
			label1.Size = new Size(278, 17);
			label1.TabIndex = 2;
			label1.Text = "Wabbus. Funny Name. Seriously Fast Testing.";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(147, 157);
			label2.Name = "label2";
			label2.Size = new Size(277, 60);
			label2.TabIndex = 3;
			label2.Text = "Wabbus' source code is licensed under MPL-2.0.\n\nThe Wabbus name, logo, artwork, and branding are\nCopyright © 2026 Keelan Stuart. All rights reserved.";
			// 
			// About
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(441, 265);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(WabbusLink);
			Controls.Add(pictureBox1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Name = "About";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "About Wabbus";
			Shown += About_Shown;
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox pictureBox1;
		private LinkLabel WabbusLink;
		private Label label1;
		private Label label2;
	}
}