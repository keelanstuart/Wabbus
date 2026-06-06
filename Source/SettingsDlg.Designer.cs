namespace Wabbus
{
	partial class SettingsDlg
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsDlg));
			label1 = new Label();
			textBoxWindowTitle = new ComboBox();
			checkBoxSTT = new CheckBox();
			panelSTT = new Panel();
			checkBoxSummarize = new CheckBox();
			buttonBrowseSTTModel = new Button();
			textBoxSTTModel = new TextBox();
			label2 = new Label();
			buttonClose = new Button();
			label3 = new Label();
			buttonPluginWizard = new Button();
			buttonAddPlugin = new Button();
			buttonRemovePlugin = new Button();
			listPlugins = new DataGridView();
			ColEnabled = new DataGridViewCheckBoxColumn();
			ColLoaded = new DataGridViewTextBoxColumn();
			ColSource = new DataGridViewTextBoxColumn();
			ColName = new DataGridViewTextBoxColumn();
			ColReload = new DataGridViewButtonColumn();
			ColEdit = new DataGridViewButtonColumn();
			buttonPickWindow = new Button();
			panelSTT.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)listPlugins).BeginInit();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(11, 17);
			label1.Name = "label1";
			label1.Size = new Size(111, 15);
			label1.TabIndex = 100;
			label1.Text = "Target Window Title";
			// 
			// textBoxWindowTitle
			// 
			textBoxWindowTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			textBoxWindowTitle.Location = new Point(128, 14);
			textBoxWindowTitle.Name = "textBoxWindowTitle";
			textBoxWindowTitle.Size = new Size(341, 23);
			textBoxWindowTitle.TabIndex = 2;
			// 
			// checkBoxSTT
			// 
			checkBoxSTT.AutoSize = true;
			checkBoxSTT.Checked = true;
			checkBoxSTT.CheckState = CheckState.Checked;
			checkBoxSTT.Location = new Point(34, 56);
			checkBoxSTT.Name = "checkBoxSTT";
			checkBoxSTT.Padding = new Padding(5, 0, 0, 0);
			checkBoxSTT.Size = new Size(108, 19);
			checkBoxSTT.TabIndex = 3;
			checkBoxSTT.Text = "Speech To Text";
			checkBoxSTT.UseVisualStyleBackColor = true;
			checkBoxSTT.CheckedChanged += checkBoxSTT_CheckedChanged;
			// 
			// panelSTT
			// 
			panelSTT.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			panelSTT.BorderStyle = BorderStyle.FixedSingle;
			panelSTT.Controls.Add(checkBoxSummarize);
			panelSTT.Controls.Add(buttonBrowseSTTModel);
			panelSTT.Controls.Add(textBoxSTTModel);
			panelSTT.Controls.Add(label2);
			panelSTT.Location = new Point(11, 63);
			panelSTT.Name = "panelSTT";
			panelSTT.Size = new Size(488, 103);
			panelSTT.TabIndex = 10;
			// 
			// checkBoxSummarize
			// 
			checkBoxSummarize.AutoSize = true;
			checkBoxSummarize.Location = new Point(16, 61);
			checkBoxSummarize.Name = "checkBoxSummarize";
			checkBoxSummarize.Size = new Size(356, 19);
			checkBoxSummarize.TabIndex = 6;
			checkBoxSummarize.Text = "Summarize Transcriptions (May Require Substantial Download)";
			checkBoxSummarize.UseVisualStyleBackColor = true;
			// 
			// buttonBrowseSTTModel
			// 
			buttonBrowseSTTModel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			buttonBrowseSTTModel.Location = new Point(408, 22);
			buttonBrowseSTTModel.Name = "buttonBrowseSTTModel";
			buttonBrowseSTTModel.Size = new Size(62, 25);
			buttonBrowseSTTModel.TabIndex = 5;
			buttonBrowseSTTModel.Text = "Browse";
			buttonBrowseSTTModel.UseVisualStyleBackColor = true;
			// 
			// textBoxSTTModel
			// 
			textBoxSTTModel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			textBoxSTTModel.Location = new Point(104, 23);
			textBoxSTTModel.Name = "textBoxSTTModel";
			textBoxSTTModel.Size = new Size(298, 23);
			textBoxSTTModel.TabIndex = 4;
			textBoxSTTModel.TextChanged += textBoxSTTModel_TextChanged;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(16, 26);
			label2.Name = "label2";
			label2.Size = new Size(82, 15);
			label2.TabIndex = 100;
			label2.Text = "Speech Model";
			// 
			// buttonClose
			// 
			buttonClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			buttonClose.Location = new Point(425, 388);
			buttonClose.Name = "buttonClose";
			buttonClose.Size = new Size(75, 23);
			buttonClose.TabIndex = 11;
			buttonClose.Text = "Close";
			buttonClose.UseVisualStyleBackColor = true;
			buttonClose.Click += buttonClose_Click;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(11, 198);
			label3.Name = "label3";
			label3.Size = new Size(46, 15);
			label3.TabIndex = 102;
			label3.Text = "Plugins";
			// 
			// buttonPluginWizard
			// 
			buttonPluginWizard.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			buttonPluginWizard.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			buttonPluginWizard.ForeColor = Color.RoyalBlue;
			buttonPluginWizard.Location = new Point(355, 189);
			buttonPluginWizard.Name = "buttonPluginWizard";
			buttonPluginWizard.Size = new Size(145, 28);
			buttonPluginWizard.TabIndex = 9;
			buttonPluginWizard.Text = "\U0001f9d9‍♂️ Plugin Wizard";
			buttonPluginWizard.UseVisualStyleBackColor = true;
			buttonPluginWizard.Click += buttonPluginWizard_Click;
			// 
			// buttonAddPlugin
			// 
			buttonAddPlugin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			buttonAddPlugin.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			buttonAddPlugin.ForeColor = Color.ForestGreen;
			buttonAddPlugin.Location = new Point(285, 189);
			buttonAddPlugin.Name = "buttonAddPlugin";
			buttonAddPlugin.Size = new Size(29, 26);
			buttonAddPlugin.TabIndex = 7;
			buttonAddPlugin.Text = "➕";
			buttonAddPlugin.UseVisualStyleBackColor = true;
			buttonAddPlugin.Click += buttonAddPlugin_Click;
			// 
			// buttonRemovePlugin
			// 
			buttonRemovePlugin.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			buttonRemovePlugin.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
			buttonRemovePlugin.ForeColor = Color.DarkRed;
			buttonRemovePlugin.Location = new Point(320, 189);
			buttonRemovePlugin.Name = "buttonRemovePlugin";
			buttonRemovePlugin.Size = new Size(29, 26);
			buttonRemovePlugin.TabIndex = 8;
			buttonRemovePlugin.Text = "➖";
			buttonRemovePlugin.UseVisualStyleBackColor = true;
			buttonRemovePlugin.Click += buttonRemovePlugin_Click;
			// 
			// listPlugins
			// 
			listPlugins.AllowUserToAddRows = false;
			listPlugins.AllowUserToDeleteRows = false;
			listPlugins.AllowUserToResizeRows = false;
			listPlugins.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			listPlugins.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
			listPlugins.BackgroundColor = SystemColors.ControlLight;
			listPlugins.BorderStyle = BorderStyle.Fixed3D;
			listPlugins.CausesValidation = false;
			listPlugins.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			listPlugins.Columns.AddRange(new DataGridViewColumn[] { ColEnabled, ColLoaded, ColSource, ColName, ColReload, ColEdit });
			listPlugins.EditMode = DataGridViewEditMode.EditOnEnter;
			listPlugins.GridColor = SystemColors.ControlLight;
			listPlugins.Location = new Point(12, 223);
			listPlugins.Name = "listPlugins";
			listPlugins.RowHeadersVisible = false;
			listPlugins.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			listPlugins.ShowCellErrors = false;
			listPlugins.ShowEditingIcon = false;
			listPlugins.ShowRowErrors = false;
			listPlugins.Size = new Size(487, 147);
			listPlugins.TabIndex = 10;
			// 
			// ColEnabled
			// 
			ColEnabled.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			ColEnabled.FillWeight = 1F;
			ColEnabled.Frozen = true;
			ColEnabled.HeaderText = "✔";
			ColEnabled.MinimumWidth = 30;
			ColEnabled.Name = "ColEnabled";
			ColEnabled.Resizable = DataGridViewTriState.False;
			ColEnabled.SortMode = DataGridViewColumnSortMode.Automatic;
			ColEnabled.Width = 30;
			// 
			// ColLoaded
			// 
			ColLoaded.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			ColLoaded.FillWeight = 1F;
			ColLoaded.Frozen = true;
			ColLoaded.HeaderText = "⚡";
			ColLoaded.MinimumWidth = 30;
			ColLoaded.Name = "ColLoaded";
			ColLoaded.ReadOnly = true;
			ColLoaded.Resizable = DataGridViewTriState.False;
			ColLoaded.Width = 30;
			// 
			// ColSource
			// 
			ColSource.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			ColSource.FillWeight = 65F;
			ColSource.HeaderText = "Source";
			ColSource.MinimumWidth = 100;
			ColSource.Name = "ColSource";
			// 
			// ColName
			// 
			ColName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			ColName.FillWeight = 35F;
			ColName.HeaderText = "Name";
			ColName.MinimumWidth = 80;
			ColName.Name = "ColName";
			// 
			// ColReload
			// 
			ColReload.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			ColReload.FillWeight = 1F;
			ColReload.HeaderText = "↻";
			ColReload.MinimumWidth = 30;
			ColReload.Name = "ColReload";
			ColReload.UseColumnTextForButtonValue = true;
			ColReload.Width = 30;
			// 
			// ColEdit
			// 
			ColEdit.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			ColEdit.FillWeight = 1F;
			ColEdit.HeaderText = "✏";
			ColEdit.MinimumWidth = 30;
			ColEdit.Name = "ColEdit";
			ColEdit.UseColumnTextForButtonValue = true;
			ColEdit.Width = 30;
			// 
			// buttonPickWindow
			// 
			buttonPickWindow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			buttonPickWindow.Font = new Font("Webdings", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 2);
			buttonPickWindow.ForeColor = SystemColors.ControlText;
			buttonPickWindow.Location = new Point(475, 12);
			buttonPickWindow.Name = "buttonPickWindow";
			buttonPickWindow.Size = new Size(29, 26);
			buttonPickWindow.TabIndex = 103;
			buttonPickWindow.Text = "2";
			buttonPickWindow.UseVisualStyleBackColor = true;
			buttonPickWindow.Click += buttonPickWindow_Click;
			// 
			// SettingsDlg
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(511, 420);
			Controls.Add(buttonPickWindow);
			Controls.Add(listPlugins);
			Controls.Add(buttonRemovePlugin);
			Controls.Add(buttonAddPlugin);
			Controls.Add(buttonPluginWizard);
			Controls.Add(label3);
			Controls.Add(buttonClose);
			Controls.Add(checkBoxSTT);
			Controls.Add(panelSTT);
			Controls.Add(textBoxWindowTitle);
			Controls.Add(label1);
			DoubleBuffered = true;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MinimumSize = new Size(527, 236);
			Name = "SettingsDlg";
			Text = "Wabbus Settings";
			FormClosed += SettingsDlg_FormClosed;
			panelSTT.ResumeLayout(false);
			panelSTT.PerformLayout();
			((System.ComponentModel.ISupportInitialize)listPlugins).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private ComboBox textBoxWindowTitle;
		private CheckBox checkBoxSTT;
		private Panel panelSTT;
		private Button buttonBrowseSTTModel;
		private TextBox textBoxSTTModel;
		private Label label2;
		private Button buttonClose;
		private Label label3;
		private Button buttonPluginWizard;
		private Button buttonAddPlugin;
		private Button buttonRemovePlugin;
		private DataGridView listPlugins;
		private DataGridViewCheckBoxColumn ColEnabled;
		private DataGridViewTextBoxColumn ColLoaded;
		private DataGridViewTextBoxColumn ColSource;
		private DataGridViewTextBoxColumn ColName;
		private DataGridViewButtonColumn ColReload;
		private DataGridViewButtonColumn ColEdit;
		private CheckBox checkBoxSummarize;
		private Button buttonPickWindow;
	}
}