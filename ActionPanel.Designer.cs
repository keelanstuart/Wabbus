namespace Wabbus
{
	partial class ActionPanel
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
			components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ActionPanel));
			ButtonTag = new Button();
			ButtonVideoTag = new Button();
			toolTipTag = new ToolTip(components);
			toolTipVideoTag = new ToolTip(components);
			SuspendLayout();
			// 
			// ButtonTag
			// 
			ButtonTag.BackColor = Color.Transparent;
			ButtonTag.Cursor = Cursors.Hand;
			ButtonTag.Dock = DockStyle.Left;
			ButtonTag.FlatAppearance.BorderSize = 0;
			ButtonTag.FlatAppearance.MouseOverBackColor = Color.MistyRose;
			ButtonTag.FlatStyle = FlatStyle.Flat;
			ButtonTag.Font = new Font("Wingdings", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 2);
			ButtonTag.ForeColor = Color.Transparent;
			ButtonTag.Image = Properties.Resources.Image_Tag;
			ButtonTag.Location = new Point(0, 0);
			ButtonTag.Margin = new Padding(0);
			ButtonTag.Name = "ButtonTag";
			ButtonTag.Size = new Size(126, 130);
			ButtonTag.TabIndex = 0;
			ButtonTag.TabStop = false;
			ButtonTag.UseVisualStyleBackColor = true;
			ButtonTag.Click += ButtonTag_Click;
			ButtonTag.MouseLeave += ButtonTag_MouseLeave;
			ButtonTag.MouseHover += ButtonTag_MouseHover;
			// 
			// ButtonVideoTag
			// 
			ButtonVideoTag.BackColor = Color.Transparent;
			ButtonVideoTag.Cursor = Cursors.Hand;
			ButtonVideoTag.Dock = DockStyle.Right;
			ButtonVideoTag.FlatAppearance.BorderSize = 0;
			ButtonVideoTag.FlatAppearance.MouseOverBackColor = Color.LightBlue;
			ButtonVideoTag.FlatStyle = FlatStyle.Flat;
			ButtonVideoTag.Font = new Font("Wingdings", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 2);
			ButtonVideoTag.ForeColor = Color.Transparent;
			ButtonVideoTag.Image = Properties.Resources.Image_VideoTag;
			ButtonVideoTag.Location = new Point(128, 0);
			ButtonVideoTag.Margin = new Padding(0);
			ButtonVideoTag.Name = "ButtonVideoTag";
			ButtonVideoTag.Size = new Size(128, 130);
			ButtonVideoTag.TabIndex = 1;
			ButtonVideoTag.TabStop = false;
			ButtonVideoTag.UseVisualStyleBackColor = true;
			ButtonVideoTag.Click += ButtonVideoTag_Click;
			ButtonVideoTag.MouseLeave += ButtonVideoTag_MouseLeave;
			ButtonVideoTag.MouseHover += ButtonVideoTag_MouseHover;
			// 
			// toolTipTag
			// 
			toolTipTag.AutomaticDelay = 1500;
			toolTipTag.AutoPopDelay = 15000;
			toolTipTag.BackColor = Color.DarkRed;
			toolTipTag.ForeColor = Color.LemonChiffon;
			toolTipTag.InitialDelay = 1500;
			toolTipTag.IsBalloon = true;
			toolTipTag.ReshowDelay = 800;
			toolTipTag.ToolTipTitle = "Wabbus";
			// 
			// toolTipVideoTag
			// 
			toolTipVideoTag.AutomaticDelay = 1500;
			toolTipVideoTag.AutoPopDelay = 15000;
			toolTipVideoTag.BackColor = Color.Navy;
			toolTipVideoTag.ForeColor = Color.AliceBlue;
			toolTipVideoTag.InitialDelay = 1500;
			toolTipVideoTag.IsBalloon = true;
			toolTipVideoTag.ReshowDelay = 800;
			toolTipVideoTag.ToolTipTitle = "Wabbus";
			// 
			// ActionPanel
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.Magenta;
			ClientSize = new Size(256, 130);
			ControlBox = false;
			Controls.Add(ButtonVideoTag);
			Controls.Add(ButtonTag);
			DoubleBuffered = true;
			FormBorderStyle = FormBorderStyle.None;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "ActionPanel";
			ShowIcon = false;
			ShowInTaskbar = false;
			SizeGripStyle = SizeGripStyle.Hide;
			Text = "ActionPanel";
			TopMost = true;
			TransparencyKey = Color.Magenta;
			ResumeLayout(false);
		}

		#endregion

		private Button ButtonTag;
		private Button ButtonVideoTag;
		private ToolTip toolTipTag;
		private ToolTip toolTipVideoTag;
	}
}