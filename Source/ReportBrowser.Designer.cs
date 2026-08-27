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
			SettingsButton = new Button();
			ComboOutputFolder = new ComboBox();
			BrowseOutputFolderButton = new Button();
			EditFilter = new TextBox();
			ClearFilterButton = new Button();
			ExportButton = new Button();
			LockButton = new Button();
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
			_statusStrip.Location = new Point(0, 415);
			_statusStrip.Name = "_statusStrip";
			_statusStrip.Size = new Size(779, 22);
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
			_mainLayout.Size = new Size(779, 415);
			_mainLayout.TabIndex = 0;
			// 
			// _controlLayout
			// 
			_controlLayout.ColumnCount = 7;
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.55556F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.4444427F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			_controlLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			_controlLayout.Controls.Add(SettingsButton, 6, 0);
			_controlLayout.Controls.Add(ComboOutputFolder, 0, 0);
			_controlLayout.Controls.Add(BrowseOutputFolderButton, 1, 0);
			_controlLayout.Controls.Add(EditFilter, 2, 0);
			_controlLayout.Controls.Add(ClearFilterButton, 3, 0);
			_controlLayout.Controls.Add(ExportButton, 4, 0);
			_controlLayout.Controls.Add(LockButton, 5, 0);
			_controlLayout.Dock = DockStyle.Fill;
			_controlLayout.Location = new Point(6, 6);
			_controlLayout.Margin = new Padding(6);
			_controlLayout.Name = "_controlLayout";
			_controlLayout.RowCount = 1;
			_controlLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			_controlLayout.Size = new Size(767, 24);
			_controlLayout.TabIndex = 0;
			// 
			// SettingsButton
			// 
			SettingsButton.Dock = DockStyle.Fill;
			SettingsButton.Font = new Font("Segoe UI Emoji", 8F);
			SettingsButton.Location = new Point(735, 0);
			SettingsButton.Margin = new Padding(4, 0, 4, 0);
			SettingsButton.Name = "SettingsButton";
			SettingsButton.Size = new Size(28, 24);
			SettingsButton.TabIndex = 7;
			SettingsButton.Text = "⚙";
			_toolTip.SetToolTip(SettingsButton, "Open the settings dialog");
			SettingsButton.UseVisualStyleBackColor = true;
			SettingsButton.Click += SettingsButton_Click;
			// 
			// ComboOutputFolder
			// 
			ComboOutputFolder.Dock = DockStyle.Fill;
			ComboOutputFolder.DropDownWidth = 300;
			ComboOutputFolder.IntegralHeight = false;
			ComboOutputFolder.Location = new Point(4, 0);
			ComboOutputFolder.Margin = new Padding(4, 0, 1, 0);
			ComboOutputFolder.MaxDropDownItems = 10;
			ComboOutputFolder.Name = "ComboOutputFolder";
			ComboOutputFolder.Size = new Size(323, 23);
			ComboOutputFolder.TabIndex = 1;
			_toolTip.SetToolTip(ComboOutputFolder, "The folder where new reports are stored and what the browser displays");
			// 
			// BrowseOutputFolderButton
			// 
			BrowseOutputFolderButton.Dock = DockStyle.Fill;
			BrowseOutputFolderButton.Location = new Point(328, 0);
			BrowseOutputFolderButton.Margin = new Padding(0, 0, 10, 0);
			BrowseOutputFolderButton.Name = "BrowseOutputFolderButton";
			BrowseOutputFolderButton.Size = new Size(25, 24);
			BrowseOutputFolderButton.TabIndex = 2;
			BrowseOutputFolderButton.Text = "...";
			_toolTip.SetToolTip(BrowseOutputFolderButton, "Browse for the output folder");
			BrowseOutputFolderButton.UseVisualStyleBackColor = true;
			BrowseOutputFolderButton.Click += BrowseOutputFolderButton_Click;
			// 
			// EditFilter
			// 
			EditFilter.Dock = DockStyle.Fill;
			EditFilter.Location = new Point(363, 0);
			EditFilter.Margin = new Padding(0, 0, 1, 0);
			EditFilter.Name = "EditFilter";
			EditFilter.PlaceholderText = "Filter reports...";
			EditFilter.Size = new Size(262, 23);
			EditFilter.TabIndex = 3;
			_toolTip.SetToolTip(EditFilter, "Filter the reports below by keyword or creator");
			// 
			// ClearFilterButton
			// 
			ClearFilterButton.Dock = DockStyle.Fill;
			ClearFilterButton.Location = new Point(626, 0);
			ClearFilterButton.Margin = new Padding(0, 0, 10, 0);
			ClearFilterButton.Name = "ClearFilterButton";
			ClearFilterButton.Size = new Size(25, 24);
			ClearFilterButton.TabIndex = 4;
			ClearFilterButton.Text = "✖";
			_toolTip.SetToolTip(ClearFilterButton, "Clear the filter");
			ClearFilterButton.UseVisualStyleBackColor = true;
			ClearFilterButton.Click += ClearFilterButton_Click;
			// 
			// ExportButton
			// 
			ExportButton.Dock = DockStyle.Fill;
			ExportButton.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			ExportButton.Location = new Point(665, 0);
			ExportButton.Margin = new Padding(4, 0, 4, 0);
			ExportButton.Name = "ExportButton";
			ExportButton.Size = new Size(27, 24);
			ExportButton.TabIndex = 5;
			ExportButton.Text = "↘";
			_toolTip.SetToolTip(ExportButton, "Export the current selection(s)");
			ExportButton.UseVisualStyleBackColor = true;
			ExportButton.Click += ExportButton_Click;
			// 
			// LockButton
			// 
			LockButton.Dock = DockStyle.Fill;
			LockButton.Font = new Font("Webdings", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 2);
			LockButton.Location = new Point(700, 0);
			LockButton.Margin = new Padding(4, 0, 4, 0);
			LockButton.Name = "LockButton";
			LockButton.Size = new Size(27, 24);
			LockButton.TabIndex = 6;
			LockButton.Text = "Ï";
			LockButton.UseVisualStyleBackColor = true;
			LockButton.Click += LockButton_Click;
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
			ReportGrid.Size = new Size(779, 379);
			ReportGrid.StandardTab = true;
			ReportGrid.TabIndex = 0;
			ReportGrid.CellPainting += ReportGrid_CellPainting;
			// 
			// _toolTip
			// 
			_toolTip.AutoPopDelay = 5000;
			_toolTip.InitialDelay = 500;
			_toolTip.ReshowDelay = 100;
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
			ClientSize = new Size(779, 437);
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
		private Button LockButton;
		private Button ExportButton;
		private DataGridView ReportGrid;
		private ToolTip _toolTip;
		private ToolStripStatusLabel toolStripStatusLabelCount;
		private ToolTip toolTipScreenshot;
		private ToolTip toolTipVideo;
		private Button SettingsButton;
	}
}