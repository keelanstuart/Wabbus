namespace Wabbus
{
	partial class ReportBrowser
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
			DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportBrowser));
			_statusStrip = new StatusStrip();
			toolStripStatusLabelCount = new ToolStripStatusLabel();
			_mainLayout = new TableLayoutPanel();
			_controlLayout = new TableLayoutPanel();
			ComboOutputFolder = new ComboBox();
			BrowseOutputFolderButton = new Button();
			EditFilter = new TextBox();
			ClearFilterButton = new Button();
			ReportGrid = new DataGridView();
			_toolTip = new ToolTip(components);
			toolTipScreenshot = new ToolTip(components);
			toolTipVideo = new ToolTip(components);
			_statusStrip.SuspendLayout();
			_mainLayout.SuspendLayout();
			_controlLayout.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)ReportGrid).BeginInit();
			SuspendLayout();
			// 
			// _statusStrip
			// 
			_statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabelCount });
			_statusStrip.Location = new Point(0, 398);
			_statusStrip.Name = "_statusStrip";
			_statusStrip.Size = new Size(639, 22);
			_statusStrip.TabIndex = 2;
			_statusStrip.Text = "statusStrip1";
			// 
			// toolStripStatusLabelCount
			// 
			toolStripStatusLabelCount.Name = "toolStripStatusLabelCount";
			toolStripStatusLabelCount.Size = new Size(0, 17);
			// 
			// _mainLayout
			// 
			_mainLayout.ColumnCount = 1;
			_mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			_mainLayout.Controls.Add(_controlLayout, 0, 0);
			_mainLayout.Controls.Add(ReportGrid, 0, 1);
			_mainLayout.Dock = DockStyle.Fill;
			_mainLayout.Location = new Point(0, 0);
			_mainLayout.Margin = new Padding(0);
			_mainLayout.Name = "_mainLayout";
			_mainLayout.RowCount = 2;
			_mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
			_mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			_mainLayout.Size = new Size(639, 398);
			_mainLayout.TabIndex = 0;
			// 
			// _controlLayout
			// 
			_controlLayout.ColumnCount = 4;
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
			_controlLayout.Controls.Add(ComboOutputFolder, 0, 0);
			_controlLayout.Controls.Add(BrowseOutputFolderButton, 1, 0);
			_controlLayout.Controls.Add(EditFilter, 2, 0);
			_controlLayout.Controls.Add(ClearFilterButton, 3, 0);
			_controlLayout.Dock = DockStyle.Fill;
			_controlLayout.Location = new Point(6, 6);
			_controlLayout.Margin = new Padding(6);
			_controlLayout.Name = "_controlLayout";
			_controlLayout.RowCount = 1;
			_controlLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			_controlLayout.Size = new Size(627, 24);
			_controlLayout.TabIndex = 0;
			// 
			// ComboOutputFolder
			// 
			ComboOutputFolder.Dock = DockStyle.Fill;
			ComboOutputFolder.DropDownWidth = 300;
			ComboOutputFolder.IntegralHeight = false;
			ComboOutputFolder.Location = new Point(4, 0);
			ComboOutputFolder.Margin = new Padding(4, 0, 6, 0);
			ComboOutputFolder.MaxDropDownItems = 10;
			ComboOutputFolder.Name = "ComboOutputFolder";
			ComboOutputFolder.Size = new Size(284, 23);
			ComboOutputFolder.TabIndex = 1;
			_toolTip.SetToolTip(ComboOutputFolder, "The folder where new reports are stored and what the browser displays");
			// 
			// BrowseOutputFolderButton
			// 
			BrowseOutputFolderButton.Dock = DockStyle.Fill;
			BrowseOutputFolderButton.Location = new Point(294, 0);
			BrowseOutputFolderButton.Margin = new Padding(0, 0, 8, 0);
			BrowseOutputFolderButton.Name = "BrowseOutputFolderButton";
			BrowseOutputFolderButton.Size = new Size(74, 24);
			BrowseOutputFolderButton.TabIndex = 2;
			BrowseOutputFolderButton.Text = "Browse";
			BrowseOutputFolderButton.UseVisualStyleBackColor = true;
			BrowseOutputFolderButton.Click += BrowseOutputFolderButton_Click;
			// 
			// EditFilter
			// 
			EditFilter.Dock = DockStyle.Fill;
			EditFilter.Location = new Point(384, 0);
			EditFilter.Margin = new Padding(8, 0, 6, 0);
			EditFilter.Name = "EditFilter";
			EditFilter.PlaceholderText = "Filter reports...";
			EditFilter.Size = new Size(166, 23);
			EditFilter.TabIndex = 3;
			_toolTip.SetToolTip(EditFilter, "Filter the reports below by keyword or creator");
			// 
			// ClearFilterButton
			// 
			ClearFilterButton.Dock = DockStyle.Fill;
			ClearFilterButton.Location = new Point(556, 0);
			ClearFilterButton.Margin = new Padding(0, 0, 4, 0);
			ClearFilterButton.Name = "ClearFilterButton";
			ClearFilterButton.Size = new Size(67, 24);
			ClearFilterButton.TabIndex = 4;
			ClearFilterButton.Text = "Clear";
			ClearFilterButton.UseVisualStyleBackColor = true;
			ClearFilterButton.Click += ClearFilterButton_Click;
			// 
			// ReportGrid
			// 
			ReportGrid.AllowUserToAddRows = false;
			ReportGrid.AllowUserToDeleteRows = false;
			ReportGrid.AllowUserToOrderColumns = true;
			ReportGrid.BorderStyle = BorderStyle.Fixed3D;
			dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = SystemColors.Control;
			dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
			dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
			dataGridViewCellStyle1.SelectionForeColor = SystemColors.WindowText;
			dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			ReportGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			ReportGrid.Dock = DockStyle.Fill;
			ReportGrid.EnableHeadersVisualStyles = false;
			ReportGrid.GridColor = SystemColors.Control;
			ReportGrid.Location = new Point(0, 36);
			ReportGrid.Margin = new Padding(0);
			ReportGrid.Name = "ReportGrid";
			ReportGrid.ReadOnly = true;
			ReportGrid.RowHeadersVisible = false;
			ReportGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			ReportGrid.ShowCellErrors = false;
			ReportGrid.ShowCellToolTips = false;
			ReportGrid.ShowEditingIcon = false;
			ReportGrid.ShowRowErrors = false;
			ReportGrid.Size = new Size(639, 362);
			ReportGrid.StandardTab = true;
			ReportGrid.TabIndex = 0;
			// 
			// toolTipScreenshot
			// 
			toolTipScreenshot.AutomaticDelay = 1500;
			toolTipScreenshot.AutoPopDelay = 15000;
			toolTipScreenshot.BackColor = Color.DarkRed;
			toolTipScreenshot.ForeColor = Color.LemonChiffon;
			toolTipScreenshot.InitialDelay = 1500;
			toolTipScreenshot.IsBalloon = true;
			toolTipScreenshot.ReshowDelay = 800;
			toolTipScreenshot.ToolTipTitle = "Wabbus";
			// 
			// toolTipVideo
			// 
			toolTipVideo.AutomaticDelay = 1500;
			toolTipVideo.AutoPopDelay = 15000;
			toolTipVideo.BackColor = Color.Navy;
			toolTipVideo.ForeColor = Color.AliceBlue;
			toolTipVideo.InitialDelay = 1500;
			toolTipVideo.IsBalloon = true;
			toolTipVideo.ReshowDelay = 800;
			toolTipVideo.ToolTipTitle = "Wabbus";
			// 
			// ReportBrowser
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(639, 420);
			Controls.Add(_mainLayout);
			Controls.Add(_statusStrip);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "ReportBrowser";
			Text = "Wabbus Report Browser";
			_statusStrip.ResumeLayout(false);
			_statusStrip.PerformLayout();
			_mainLayout.ResumeLayout(false);
			_controlLayout.ResumeLayout(false);
			_controlLayout.PerformLayout();
			((System.ComponentModel.ISupportInitialize)ReportGrid).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private StatusStrip _statusStrip;
		private TableLayoutPanel _mainLayout;
		private TableLayoutPanel _controlLayout;
		private ComboBox ComboOutputFolder;
		private Button BrowseOutputFolderButton;
		private TextBox EditFilter;
		private Button ClearFilterButton;
		private DataGridView ReportGrid;
		private ToolTip _toolTip;
		private ToolStripStatusLabel toolStripStatusLabelCount;
		private ToolTip toolTipScreenshot;
		private ToolTip toolTipVideo;

	}
}