namespace Wabbus
{
	partial class PluginWizardDlg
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PluginWizardDlg));
			label1 = new Label();
			textBoxName = new TextBox();
			textBoxWindowTitle = new TextBox();
			label2 = new Label();
			buttonGenerate = new Button();
			buttonClose = new Button();
			textBox1 = new TextBox();
			textBoxSourcePath = new TextBox();
			label3 = new Label();
			buttonBrowseSource = new Button();
			SuspendLayout();
			// 
			// label1
			// 
			label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			label1.AutoSize = true;
			label1.Location = new Point(14, 253);
			label1.Name = "label1";
			label1.Size = new Size(76, 15);
			label1.TabIndex = 0;
			label1.Text = "Plugin Name";
			// 
			// textBoxName
			// 
			textBoxName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			textBoxName.Location = new Point(101, 250);
			textBoxName.Name = "textBoxName";
			textBoxName.Size = new Size(480, 23);
			textBoxName.TabIndex = 1;
			// 
			// textBoxWindowTitle
			// 
			textBoxWindowTitle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			textBoxWindowTitle.Location = new Point(101, 281);
			textBoxWindowTitle.Name = "textBoxWindowTitle";
			textBoxWindowTitle.Size = new Size(480, 23);
			textBoxWindowTitle.TabIndex = 3;
			// 
			// label2
			// 
			label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			label2.AutoSize = true;
			label2.Location = new Point(14, 284);
			label2.Name = "label2";
			label2.Size = new Size(76, 15);
			label2.TabIndex = 2;
			label2.Text = "Window Title";
			// 
			// buttonGenerate
			// 
			buttonGenerate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			buttonGenerate.Location = new Point(504, 322);
			buttonGenerate.Name = "buttonGenerate";
			buttonGenerate.Size = new Size(75, 23);
			buttonGenerate.TabIndex = 7;
			buttonGenerate.Text = "Generate";
			buttonGenerate.UseVisualStyleBackColor = true;
			buttonGenerate.Click += buttonGenerate_Click;
			// 
			// buttonClose
			// 
			buttonClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			buttonClose.Location = new Point(423, 322);
			buttonClose.Name = "buttonClose";
			buttonClose.Size = new Size(75, 23);
			buttonClose.TabIndex = 8;
			buttonClose.Text = "Close";
			buttonClose.UseVisualStyleBackColor = true;
			buttonClose.Click += buttonClose_Click;
			// 
			// textBox1
			// 
			textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			textBox1.BackColor = SystemColors.Info;
			textBox1.BorderStyle = BorderStyle.FixedSingle;
			textBox1.Enabled = false;
			textBox1.Location = new Point(14, 12);
			textBox1.Multiline = true;
			textBox1.Name = "textBox1";
			textBox1.ReadOnly = true;
			textBox1.Size = new Size(567, 192);
			textBox1.TabIndex = 9;
			textBox1.TabStop = false;
			textBox1.Text = resources.GetString("textBox1.Text");
			// 
			// textBoxSourcePath
			// 
			textBoxSourcePath.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			textBoxSourcePath.Location = new Point(101, 219);
			textBoxSourcePath.Name = "textBoxSourcePath";
			textBoxSourcePath.Size = new Size(412, 23);
			textBoxSourcePath.TabIndex = 11;
			// 
			// label3
			// 
			label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			label3.AutoSize = true;
			label3.Location = new Point(14, 222);
			label3.Name = "label3";
			label3.Size = new Size(64, 15);
			label3.TabIndex = 10;
			label3.Text = "Source File";
			// 
			// buttonBrowseSource
			// 
			buttonBrowseSource.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			buttonBrowseSource.Location = new Point(519, 219);
			buttonBrowseSource.Name = "buttonBrowseSource";
			buttonBrowseSource.Size = new Size(62, 23);
			buttonBrowseSource.TabIndex = 12;
			buttonBrowseSource.Text = "Browse";
			buttonBrowseSource.UseVisualStyleBackColor = true;
			buttonBrowseSource.Click += buttonBrowseSource_Click;
			// 
			// PluginWizardDlg
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(593, 357);
			Controls.Add(buttonBrowseSource);
			Controls.Add(textBoxSourcePath);
			Controls.Add(label3);
			Controls.Add(textBox1);
			Controls.Add(buttonGenerate);
			Controls.Add(buttonClose);
			Controls.Add(textBoxWindowTitle);
			Controls.Add(label2);
			Controls.Add(textBoxName);
			Controls.Add(label1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MinimumSize = new Size(609, 396);
			Name = "PluginWizardDlg";
			Text = "Wabbus Plugin Wizard";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private TextBox textBoxName;
		private TextBox textBoxWindowTitle;
		private Label label2;
		private Button buttonGenerate;
		private Button buttonClose;
		private TextBox textBox1;
		private TextBox textBoxSourcePath;
		private Label label3;
		private Button buttonBrowseSource;
	}
}