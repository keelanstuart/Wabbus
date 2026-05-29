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
			label3 = new Label();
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
			WabbusLink.Location = new Point(174, 219);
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
			label1.Location = new Point(148, 134);
			label1.Name = "label1";
			label1.Size = new Size(278, 17);
			label1.TabIndex = 2;
			label1.Text = "Wabbus. Funny Name. Seriously Fast Testing.";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(148, 160);
			label2.Name = "label2";
			label2.Size = new Size(225, 15);
			label2.TabIndex = 3;
			label2.Text = "Wabbus, Copyright © 2026, Keelan Stuart";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(148, 177);
			label3.Name = "label3";
			label3.Size = new Size(107, 15);
			label3.TabIndex = 4;
			label3.Text = "All Rights Reserved";
			// 
			// About
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(440, 241);
			Controls.Add(label3);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(WabbusLink);
			Controls.Add(pictureBox1);
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Name = "About";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "About Wabbus";
			((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private PictureBox pictureBox1;
		private LinkLabel WabbusLink;
		private Label label1;
		private Label label2;
		private Label label3;
	}
}