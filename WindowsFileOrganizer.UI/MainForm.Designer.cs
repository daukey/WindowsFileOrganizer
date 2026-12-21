namespace WindowsFileOrganizer.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            btnNavHistory = new Button();
            btnNavRules = new Button();
            btnNavFiles = new Button();
            pnlBrand = new Panel();
            lblAppSub = new Label();
            lblAppName = new Label();
            pnlSidebarBorder = new Panel();
            pnlStatusBar = new Panel();
            lblStatusText = new Label();
            pnlStatusTopBorder = new Panel();
            pnlContent = new Panel();
            pnlFilesView = new Panel();
            pnlFilesGridContainer = new Panel();
            dgvFiles = new DataGridView();
            colFileName = new DataGridViewTextBoxColumn();
            colExtension = new DataGridViewTextBoxColumn();
            colTargetFolder = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlFilesActionBar = new Panel();
            btnMoveFiles = new Button();
            btnUndo = new Button();
            lblFilesSummary = new Label();
            pnlActionTopBorder = new Panel();
            pnlFolderBar = new Panel();
            btnScan = new Button();
            btnBrowse = new Button();
            pnlPathInput = new Panel();
            txtFolderPath = new TextBox();
            pnlFilesHeader = new Panel();
            lblFilesSubtitle = new Label();
            lblFilesTitle = new Label();
            pnlRulesView = new Panel();
            pnlRulesGridContainer = new Panel();
            dgvRules = new DataGridView();
            colRuleActive = new DataGridViewCheckBoxColumn();
            colRuleFolder = new DataGridViewTextBoxColumn();
            colRuleExtensions = new DataGridViewTextBoxColumn();
            colRuleDescription = new DataGridViewTextBoxColumn();
            pnlRulesHeader = new Panel();
            btnAddRule = new Button();
            btnRemoveRule = new Button();
            lblRulesSubtitle = new Label();
            lblRulesTitle = new Label();
            pnlHistoryView = new Panel();
            pnlHistoryGridContainer = new Panel();
            dgvHistory = new DataGridView();
            colHistoryTime = new DataGridViewTextBoxColumn();
            colHistoryAction = new DataGridViewTextBoxColumn();
            colHistoryDetails = new DataGridViewTextBoxColumn();
            colHistoryResult = new DataGridViewTextBoxColumn();
            pnlHistoryHeader = new Panel();
            btnClearHistory = new Button();
            lblHistorySubtitle = new Label();
            lblHistoryTitle = new Label();
            fbdFolder = new FolderBrowserDialog();
            pnlSidebar.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlStatusBar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlFilesView.SuspendLayout();
            pnlFilesGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            pnlFilesActionBar.SuspendLayout();
            pnlFolderBar.SuspendLayout();
            pnlPathInput.SuspendLayout();
            pnlFilesHeader.SuspendLayout();
            pnlRulesView.SuspendLayout();
            pnlRulesGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRules).BeginInit();
            pnlRulesHeader.SuspendLayout();
            pnlHistoryView.SuspendLayout();
            pnlHistoryGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlHistoryHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 20, 23);
            pnlSidebar.Controls.Add(btnNavHistory);
            pnlSidebar.Controls.Add(btnNavRules);
            pnlSidebar.Controls.Add(btnNavFiles);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Controls.Add(pnlSidebarBorder);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(4, 5, 4, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(300, 1016);
            pnlSidebar.TabIndex = 0;
            // 
            // btnNavHistory
            // 
            btnNavHistory.BackColor = Color.FromArgb(20, 20, 23);
            btnNavHistory.Cursor = Cursors.Hand;
            btnNavHistory.Dock = DockStyle.Top;
            btnNavHistory.FlatAppearance.BorderSize = 0;
            btnNavHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 56);
            btnNavHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 33, 40);
            btnNavHistory.FlatStyle = FlatStyle.Flat;
            btnNavHistory.Font = new Font("Segoe UI", 9.5F);
            btnNavHistory.ForeColor = Color.FromArgb(154, 158, 172);
            btnNavHistory.Location = new Point(0, 282);
            btnNavHistory.Margin = new Padding(4, 5, 4, 5);
            btnNavHistory.Name = "btnNavHistory";
            btnNavHistory.Padding = new Padding(29, 0, 0, 0);
            btnNavHistory.Size = new Size(299, 74);
            btnNavHistory.TabIndex = 4;
            btnNavHistory.Text = "History";
            btnNavHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnNavHistory.UseVisualStyleBackColor = false;
            btnNavHistory.Click += btnNavHistory_Click;
            // 
            // btnNavRules
            // 
            btnNavRules.BackColor = Color.FromArgb(20, 20, 23);
            btnNavRules.Cursor = Cursors.Hand;
            btnNavRules.Dock = DockStyle.Top;
            btnNavRules.FlatAppearance.BorderSize = 0;
            btnNavRules.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 56);
            btnNavRules.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 33, 40);
            btnNavRules.FlatStyle = FlatStyle.Flat;
            btnNavRules.Font = new Font("Segoe UI", 9.5F);
            btnNavRules.ForeColor = Color.FromArgb(154, 158, 172);
            btnNavRules.Location = new Point(0, 208);
            btnNavRules.Margin = new Padding(4, 5, 4, 5);
            btnNavRules.Name = "btnNavRules";
            btnNavRules.Padding = new Padding(29, 0, 0, 0);
            btnNavRules.Size = new Size(299, 74);
            btnNavRules.TabIndex = 3;
            btnNavRules.Text = "Rules";
            btnNavRules.TextAlign = ContentAlignment.MiddleLeft;
            btnNavRules.UseVisualStyleBackColor = false;
            btnNavRules.Click += btnNavRules_Click;
            // 
            // btnNavFiles
            // 
            btnNavFiles.BackColor = Color.FromArgb(37, 37, 45);
            btnNavFiles.Cursor = Cursors.Hand;
            btnNavFiles.Dock = DockStyle.Top;
            btnNavFiles.FlatAppearance.BorderSize = 0;
            btnNavFiles.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 46, 56);
            btnNavFiles.FlatAppearance.MouseOverBackColor = Color.FromArgb(33, 33, 40);
            btnNavFiles.FlatStyle = FlatStyle.Flat;
            btnNavFiles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNavFiles.ForeColor = Color.FromArgb(240, 242, 246);
            btnNavFiles.Location = new Point(0, 134);
            btnNavFiles.Margin = new Padding(4, 5, 4, 5);
            btnNavFiles.Name = "btnNavFiles";
            btnNavFiles.Padding = new Padding(29, 0, 0, 0);
            btnNavFiles.Size = new Size(299, 74);
            btnNavFiles.TabIndex = 2;
            btnNavFiles.Text = "Files";
            btnNavFiles.TextAlign = ContentAlignment.MiddleLeft;
            btnNavFiles.UseVisualStyleBackColor = false;
            btnNavFiles.Click += btnNavFiles_Click;
            // 
            // pnlBrand
            // 
            pnlBrand.Controls.Add(lblAppSub);
            pnlBrand.Controls.Add(lblAppName);
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(0, 0);
            pnlBrand.Margin = new Padding(4, 5, 4, 5);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(299, 134);
            pnlBrand.TabIndex = 1;
            // 
            // lblAppSub
            // 
            lblAppSub.AutoSize = true;
            lblAppSub.Font = new Font("Segoe UI", 8.5F);
            lblAppSub.ForeColor = Color.FromArgb(130, 134, 148);
            lblAppSub.Location = new Point(30, 74);
            lblAppSub.Margin = new Padding(4, 0, 4, 0);
            lblAppSub.Name = "lblAppSub";
            lblAppSub.Size = new Size(128, 23);
            lblAppSub.TabIndex = 1;
            lblAppSub.Text = "Windows Utility";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblAppName.ForeColor = Color.FromArgb(240, 242, 246);
            lblAppName.Location = new Point(29, 34);
            lblAppName.Margin = new Padding(4, 0, 4, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(163, 31);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "File Organizer";
            // 
            // pnlSidebarBorder
            // 
            pnlSidebarBorder.BackColor = Color.FromArgb(44, 44, 52);
            pnlSidebarBorder.Dock = DockStyle.Right;
            pnlSidebarBorder.Location = new Point(299, 0);
            pnlSidebarBorder.Margin = new Padding(4, 5, 4, 5);
            pnlSidebarBorder.Name = "pnlSidebarBorder";
            pnlSidebarBorder.Size = new Size(1, 1016);
            pnlSidebarBorder.TabIndex = 0;
            // 
            // pnlStatusBar
            // 
            pnlStatusBar.BackColor = Color.FromArgb(20, 20, 23);
            pnlStatusBar.Controls.Add(lblStatusText);
            pnlStatusBar.Controls.Add(pnlStatusTopBorder);
            pnlStatusBar.Dock = DockStyle.Bottom;
            pnlStatusBar.Location = new Point(0, 1016);
            pnlStatusBar.Margin = new Padding(4, 5, 4, 5);
            pnlStatusBar.Name = "pnlStatusBar";
            pnlStatusBar.Size = new Size(1458, 50);
            pnlStatusBar.TabIndex = 1;
            // 
            // lblStatusText
            // 
            lblStatusText.AutoSize = true;
            lblStatusText.Font = new Font("Segoe UI", 8.5F);
            lblStatusText.ForeColor = Color.FromArgb(148, 152, 166);
            lblStatusText.Location = new Point(22, 11);
            lblStatusText.Margin = new Padding(4, 0, 4, 0);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(231, 23);
            lblStatusText.TabIndex = 1;
            lblStatusText.Text = "Select a folder to get started.";
            // 
            // pnlStatusTopBorder
            // 
            pnlStatusTopBorder.BackColor = Color.FromArgb(44, 44, 52);
            pnlStatusTopBorder.Dock = DockStyle.Top;
            pnlStatusTopBorder.Location = new Point(0, 0);
            pnlStatusTopBorder.Margin = new Padding(4, 5, 4, 5);
            pnlStatusTopBorder.Name = "pnlStatusTopBorder";
            pnlStatusTopBorder.Size = new Size(1458, 1);
            pnlStatusTopBorder.TabIndex = 0;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(27, 27, 31);
            pnlContent.Controls.Add(pnlFilesView);
            pnlContent.Controls.Add(pnlRulesView);
            pnlContent.Controls.Add(pnlHistoryView);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(300, 0);
            pnlContent.Margin = new Padding(4, 5, 4, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1158, 1016);
            pnlContent.TabIndex = 2;
            // 
            // pnlFilesView
            // 
            pnlFilesView.BackColor = Color.FromArgb(27, 27, 31);
            pnlFilesView.Controls.Add(pnlFilesGridContainer);
            pnlFilesView.Controls.Add(pnlFilesActionBar);
            pnlFilesView.Controls.Add(pnlFolderBar);
            pnlFilesView.Controls.Add(pnlFilesHeader);
            pnlFilesView.Dock = DockStyle.Fill;
            pnlFilesView.Location = new Point(0, 0);
            pnlFilesView.Margin = new Padding(4, 5, 4, 5);
            pnlFilesView.Name = "pnlFilesView";
            pnlFilesView.Size = new Size(1158, 1016);
            pnlFilesView.TabIndex = 0;
            // 
            // pnlFilesGridContainer
            // 
            pnlFilesGridContainer.Controls.Add(dgvFiles);
            pnlFilesGridContainer.Dock = DockStyle.Fill;
            pnlFilesGridContainer.Location = new Point(0, 218);
            pnlFilesGridContainer.Margin = new Padding(4, 5, 4, 5);
            pnlFilesGridContainer.Name = "pnlFilesGridContainer";
            pnlFilesGridContainer.Padding = new Padding(40, 14, 40, 20);
            pnlFilesGridContainer.Size = new Size(1158, 692);
            pnlFilesGridContainer.TabIndex = 3;
            // 
            // dgvFiles
            // 
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.AllowUserToResizeRows = false;
            dgvFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFiles.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvFiles.BorderStyle = BorderStyle.None;
            dgvFiles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFiles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(34, 34, 40);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(156, 163, 175);
            dataGridViewCellStyle1.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(34, 34, 40);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(156, 163, 175);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvFiles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvFiles.ColumnHeadersHeight = 40;
            dgvFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvFiles.Columns.AddRange(new DataGridViewColumn[] { colFileName, colExtension, colTargetFolder, colStatus });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(30, 30, 35);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(232, 234, 240);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(42, 52, 71);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(245, 247, 250);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvFiles.DefaultCellStyle = dataGridViewCellStyle2;
            dgvFiles.Dock = DockStyle.Fill;
            dgvFiles.EnableHeadersVisualStyles = false;
            dgvFiles.GridColor = Color.FromArgb(44, 44, 52);
            dgvFiles.Location = new Point(40, 14);
            dgvFiles.Margin = new Padding(4, 5, 4, 5);
            dgvFiles.MultiSelect = false;
            dgvFiles.Name = "dgvFiles";
            dgvFiles.ReadOnly = true;
            dgvFiles.RowHeadersVisible = false;
            dgvFiles.RowHeadersWidth = 51;
            dgvFiles.RowTemplate.Height = 38;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.Size = new Size(1078, 658);
            dgvFiles.TabIndex = 0;
            // 
            // colFileName
            // 
            colFileName.FillWeight = 38F;
            colFileName.HeaderText = "File Name";
            colFileName.MinimumWidth = 6;
            colFileName.Name = "colFileName";
            colFileName.ReadOnly = true;
            // 
            // colExtension
            // 
            colExtension.FillWeight = 14F;
            colExtension.HeaderText = "Type";
            colExtension.MinimumWidth = 6;
            colExtension.Name = "colExtension";
            colExtension.ReadOnly = true;
            // 
            // colTargetFolder
            // 
            colTargetFolder.FillWeight = 28F;
            colTargetFolder.HeaderText = "Destination Folder";
            colTargetFolder.MinimumWidth = 6;
            colTargetFolder.Name = "colTargetFolder";
            colTargetFolder.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.FillWeight = 20F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // pnlFilesActionBar
            // 
            pnlFilesActionBar.BackColor = Color.FromArgb(27, 27, 31);
            pnlFilesActionBar.Controls.Add(btnMoveFiles);
            pnlFilesActionBar.Controls.Add(btnUndo);
            pnlFilesActionBar.Controls.Add(lblFilesSummary);
            pnlFilesActionBar.Controls.Add(pnlActionTopBorder);
            pnlFilesActionBar.Dock = DockStyle.Bottom;
            pnlFilesActionBar.Location = new Point(0, 910);
            pnlFilesActionBar.Margin = new Padding(4, 5, 4, 5);
            pnlFilesActionBar.Name = "pnlFilesActionBar";
            pnlFilesActionBar.Size = new Size(1158, 106);
            pnlFilesActionBar.TabIndex = 2;
            // 
            // btnMoveFiles
            // 
            btnMoveFiles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMoveFiles.BackColor = Color.FromArgb(59, 130, 246);
            btnMoveFiles.Cursor = Cursors.Hand;
            btnMoveFiles.Enabled = false;
            btnMoveFiles.FlatAppearance.BorderSize = 0;
            btnMoveFiles.FlatAppearance.MouseOverBackColor = Color.FromArgb(77, 144, 250);
            btnMoveFiles.FlatStyle = FlatStyle.Flat;
            btnMoveFiles.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMoveFiles.ForeColor = Color.White;
            btnMoveFiles.Location = new Point(906, 21);
            btnMoveFiles.Margin = new Padding(4, 5, 4, 5);
            btnMoveFiles.Name = "btnMoveFiles";
            btnMoveFiles.Size = new Size(211, 64);
            btnMoveFiles.TabIndex = 3;
            btnMoveFiles.Text = "Nothing to Move";
            btnMoveFiles.UseVisualStyleBackColor = false;
            btnMoveFiles.Click += btnMoveFiles_Click;
            // 
            // btnUndo
            // 
            btnUndo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUndo.BackColor = Color.FromArgb(42, 42, 50);
            btnUndo.Cursor = Cursors.Hand;
            btnUndo.Enabled = false;
            btnUndo.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnUndo.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 52, 62);
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUndo.ForeColor = Color.FromArgb(232, 234, 240);
            btnUndo.Location = new Point(749, 21);
            btnUndo.Margin = new Padding(4, 5, 4, 5);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(142, 64);
            btnUndo.TabIndex = 2;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = false;
            btnUndo.Click += btnUndo_Click;
            // 
            // lblFilesSummary
            // 
            lblFilesSummary.AutoSize = true;
            lblFilesSummary.Font = new Font("Segoe UI", 9F);
            lblFilesSummary.ForeColor = Color.FromArgb(148, 152, 166);
            lblFilesSummary.Location = new Point(40, 40);
            lblFilesSummary.Margin = new Padding(4, 0, 4, 0);
            lblFilesSummary.Name = "lblFilesSummary";
            lblFilesSummary.Size = new Size(191, 25);
            lblFilesSummary.TabIndex = 1;
            lblFilesSummary.Text = "No folder scanned yet.";
            // 
            // pnlActionTopBorder
            // 
            pnlActionTopBorder.BackColor = Color.FromArgb(44, 44, 52);
            pnlActionTopBorder.Dock = DockStyle.Top;
            pnlActionTopBorder.Location = new Point(0, 0);
            pnlActionTopBorder.Margin = new Padding(4, 5, 4, 5);
            pnlActionTopBorder.Name = "pnlActionTopBorder";
            pnlActionTopBorder.Size = new Size(1158, 1);
            pnlActionTopBorder.TabIndex = 0;
            // 
            // pnlFolderBar
            // 
            pnlFolderBar.Controls.Add(btnScan);
            pnlFolderBar.Controls.Add(btnBrowse);
            pnlFolderBar.Controls.Add(pnlPathInput);
            pnlFolderBar.Dock = DockStyle.Top;
            pnlFolderBar.Location = new Point(0, 124);
            pnlFolderBar.Margin = new Padding(4, 5, 4, 5);
            pnlFolderBar.Name = "pnlFolderBar";
            pnlFolderBar.Size = new Size(1158, 94);
            pnlFolderBar.TabIndex = 1;
            // 
            // btnScan
            // 
            btnScan.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnScan.BackColor = Color.FromArgb(42, 42, 50);
            btnScan.Cursor = Cursors.Hand;
            btnScan.Enabled = false;
            btnScan.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnScan.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 52, 62);
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnScan.ForeColor = Color.FromArgb(232, 234, 240);
            btnScan.Location = new Point(980, 16);
            btnScan.Margin = new Padding(4, 5, 4, 5);
            btnScan.Name = "btnScan";
            btnScan.Size = new Size(138, 60);
            btnScan.TabIndex = 2;
            btnScan.Text = "Scan";
            btnScan.UseVisualStyleBackColor = false;
            btnScan.Click += btnScan_Click;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.BackColor = Color.FromArgb(42, 42, 50);
            btnBrowse.Cursor = Cursors.Hand;
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnBrowse.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 52, 62);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBrowse.ForeColor = Color.FromArgb(232, 234, 240);
            btnBrowse.Location = new Point(814, 16);
            btnBrowse.Margin = new Padding(4, 5, 4, 5);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(151, 60);
            btnBrowse.TabIndex = 1;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // pnlPathInput
            // 
            pnlPathInput.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlPathInput.BackColor = Color.FromArgb(36, 36, 43);
            pnlPathInput.Controls.Add(txtFolderPath);
            pnlPathInput.Location = new Point(40, 16);
            pnlPathInput.Margin = new Padding(4, 5, 4, 5);
            pnlPathInput.Name = "pnlPathInput";
            pnlPathInput.Padding = new Padding(18, 15, 18, 10);
            pnlPathInput.Size = new Size(760, 60);
            pnlPathInput.TabIndex = 0;
            // 
            // txtFolderPath
            // 
            txtFolderPath.BackColor = Color.FromArgb(36, 36, 43);
            txtFolderPath.BorderStyle = BorderStyle.None;
            txtFolderPath.Dock = DockStyle.Fill;
            txtFolderPath.Font = new Font("Segoe UI", 9.5F);
            txtFolderPath.ForeColor = Color.FromArgb(232, 234, 240);
            txtFolderPath.Location = new Point(18, 15);
            txtFolderPath.Margin = new Padding(4, 5, 4, 5);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.PlaceholderText = "No folder selected...";
            txtFolderPath.ReadOnly = true;
            txtFolderPath.Size = new Size(724, 26);
            txtFolderPath.TabIndex = 0;
            // 
            // pnlFilesHeader
            // 
            pnlFilesHeader.Controls.Add(lblFilesSubtitle);
            pnlFilesHeader.Controls.Add(lblFilesTitle);
            pnlFilesHeader.Dock = DockStyle.Top;
            pnlFilesHeader.Location = new Point(0, 0);
            pnlFilesHeader.Margin = new Padding(4, 5, 4, 5);
            pnlFilesHeader.Name = "pnlFilesHeader";
            pnlFilesHeader.Size = new Size(1158, 124);
            pnlFilesHeader.TabIndex = 0;
            // 
            // lblFilesSubtitle
            // 
            lblFilesSubtitle.AutoSize = true;
            lblFilesSubtitle.Font = new Font("Segoe UI", 9F);
            lblFilesSubtitle.ForeColor = Color.FromArgb(148, 152, 166);
            lblFilesSubtitle.Location = new Point(41, 75);
            lblFilesSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblFilesSubtitle.Name = "lblFilesSubtitle";
            lblFilesSubtitle.Size = new Size(415, 25);
            lblFilesSubtitle.TabIndex = 1;
            lblFilesSubtitle.Text = "Choose a folder to preview and organize your files.";
            // 
            // lblFilesTitle
            // 
            lblFilesTitle.AutoSize = true;
            lblFilesTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblFilesTitle.ForeColor = Color.FromArgb(240, 242, 246);
            lblFilesTitle.Location = new Point(40, 26);
            lblFilesTitle.Margin = new Padding(4, 0, 4, 0);
            lblFilesTitle.Name = "lblFilesTitle";
            lblFilesTitle.Size = new Size(77, 40);
            lblFilesTitle.TabIndex = 0;
            lblFilesTitle.Text = "Files";
            // 
            // pnlRulesView
            // 
            pnlRulesView.BackColor = Color.FromArgb(27, 27, 31);
            pnlRulesView.Controls.Add(pnlRulesGridContainer);
            pnlRulesView.Controls.Add(pnlRulesHeader);
            pnlRulesView.Dock = DockStyle.Fill;
            pnlRulesView.Location = new Point(0, 0);
            pnlRulesView.Margin = new Padding(4, 5, 4, 5);
            pnlRulesView.Name = "pnlRulesView";
            pnlRulesView.Size = new Size(1158, 1016);
            pnlRulesView.TabIndex = 1;
            pnlRulesView.Visible = false;
            // 
            // pnlRulesGridContainer
            // 
            pnlRulesGridContainer.Controls.Add(dgvRules);
            pnlRulesGridContainer.Dock = DockStyle.Fill;
            pnlRulesGridContainer.Location = new Point(0, 124);
            pnlRulesGridContainer.Margin = new Padding(4, 5, 4, 5);
            pnlRulesGridContainer.Name = "pnlRulesGridContainer";
            pnlRulesGridContainer.Padding = new Padding(40, 20, 40, 40);
            pnlRulesGridContainer.Size = new Size(1158, 892);
            pnlRulesGridContainer.TabIndex = 1;
            // 
            // dgvRules
            // 
            dgvRules.AllowUserToAddRows = false;
            dgvRules.AllowUserToDeleteRows = false;
            dgvRules.AllowUserToResizeRows = false;
            dgvRules.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRules.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvRules.BorderStyle = BorderStyle.None;
            dgvRules.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRules.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRules.ColumnHeadersHeight = 40;
            dgvRules.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRules.Columns.AddRange(new DataGridViewColumn[] { colRuleActive, colRuleFolder, colRuleExtensions, colRuleDescription });
            dgvRules.Dock = DockStyle.Fill;
            dgvRules.EnableHeadersVisualStyles = false;
            dgvRules.GridColor = Color.FromArgb(44, 44, 52);
            dgvRules.Location = new Point(40, 20);
            dgvRules.Margin = new Padding(4, 5, 4, 5);
            dgvRules.MultiSelect = false;
            dgvRules.Name = "dgvRules";
            dgvRules.RowHeadersVisible = false;
            dgvRules.RowHeadersWidth = 51;
            dgvRules.RowTemplate.Height = 38;
            dgvRules.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRules.Size = new Size(1078, 832);
            dgvRules.TabIndex = 0;
            // 
            // colRuleActive
            // 
            colRuleActive.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colRuleActive.HeaderText = "Active";
            colRuleActive.MinimumWidth = 6;
            colRuleActive.Name = "colRuleActive";
            colRuleActive.Width = 68;
            // 
            // colRuleFolder
            // 
            colRuleFolder.FillWeight = 25F;
            colRuleFolder.HeaderText = "Target Folder";
            colRuleFolder.MinimumWidth = 6;
            colRuleFolder.Name = "colRuleFolder";
            colRuleFolder.ReadOnly = true;
            // 
            // colRuleExtensions
            // 
            colRuleExtensions.FillWeight = 38F;
            colRuleExtensions.HeaderText = "Extensions";
            colRuleExtensions.MinimumWidth = 6;
            colRuleExtensions.Name = "colRuleExtensions";
            colRuleExtensions.ReadOnly = true;
            // 
            // colRuleDescription
            // 
            colRuleDescription.FillWeight = 37F;
            colRuleDescription.HeaderText = "Description";
            colRuleDescription.MinimumWidth = 6;
            colRuleDescription.Name = "colRuleDescription";
            colRuleDescription.ReadOnly = true;
            // 
            // pnlRulesHeader
            // 
            pnlRulesHeader.Controls.Add(btnAddRule);
            pnlRulesHeader.Controls.Add(btnRemoveRule);
            pnlRulesHeader.Controls.Add(lblRulesSubtitle);
            pnlRulesHeader.Controls.Add(lblRulesTitle);
            pnlRulesHeader.Dock = DockStyle.Top;
            pnlRulesHeader.Location = new Point(0, 0);
            pnlRulesHeader.Margin = new Padding(4, 5, 4, 5);
            pnlRulesHeader.Name = "pnlRulesHeader";
            pnlRulesHeader.Size = new Size(1158, 124);
            pnlRulesHeader.TabIndex = 0;
            // 
            // btnAddRule
            // 
            btnAddRule.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddRule.BackColor = Color.FromArgb(59, 130, 246);
            btnAddRule.Cursor = Cursors.Hand;
            btnAddRule.FlatAppearance.BorderSize = 0;
            btnAddRule.FlatAppearance.MouseOverBackColor = Color.FromArgb(77, 144, 250);
            btnAddRule.FlatStyle = FlatStyle.Flat;
            btnAddRule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddRule.ForeColor = Color.White;
            btnAddRule.Location = new Point(946, 34);
            btnAddRule.Margin = new Padding(4, 5, 4, 5);
            btnAddRule.Name = "btnAddRule";
            btnAddRule.Size = new Size(171, 60);
            btnAddRule.TabIndex = 2;
            btnAddRule.Text = "+ Add Rule";
            btnAddRule.UseVisualStyleBackColor = false;
            btnAddRule.Click += btnAddRule_Click;
            // 
            // btnRemoveRule
            // 
            btnRemoveRule.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveRule.BackColor = Color.FromArgb(42, 42, 50);
            btnRemoveRule.Cursor = Cursors.Hand;
            btnRemoveRule.Enabled = false;
            btnRemoveRule.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnRemoveRule.FlatAppearance.MouseOverBackColor = Color.FromArgb(72, 38, 42);
            btnRemoveRule.FlatStyle = FlatStyle.Flat;
            btnRemoveRule.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemoveRule.ForeColor = Color.FromArgb(232, 234, 240);
            btnRemoveRule.Location = new Point(665, 25);
            btnRemoveRule.Margin = new Padding(4, 4, 4, 4);
            btnRemoveRule.Name = "btnRemoveRule";
            btnRemoveRule.Size = new Size(150, 45);
            btnRemoveRule.TabIndex = 3;
            btnRemoveRule.Text = "Remove Rule";
            btnRemoveRule.UseVisualStyleBackColor = false;
            btnRemoveRule.Click += btnRemoveRule_Click;
            // 
            // lblRulesSubtitle
            // 
            lblRulesSubtitle.AutoSize = true;
            lblRulesSubtitle.Font = new Font("Segoe UI", 9F);
            lblRulesSubtitle.ForeColor = Color.FromArgb(148, 152, 166);
            lblRulesSubtitle.Location = new Point(41, 75);
            lblRulesSubtitle.Margin = new Padding(4, 0, 4, 0);
            lblRulesSubtitle.Name = "lblRulesSubtitle";
            lblRulesSubtitle.Size = new Size(362, 25);
            lblRulesSubtitle.TabIndex = 1;
            lblRulesSubtitle.Text = "Manage which file types go into each folder.";
            // 
            // lblRulesTitle
            // 
            lblRulesTitle.AutoSize = true;
            lblRulesTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblRulesTitle.ForeColor = Color.FromArgb(240, 242, 246);
            lblRulesTitle.Location = new Point(40, 26);
            lblRulesTitle.Margin = new Padding(4, 0, 4, 0);
            lblRulesTitle.Name = "lblRulesTitle";
            lblRulesTitle.Size = new Size(91, 40);
            lblRulesTitle.TabIndex = 0;
            lblRulesTitle.Text = "Rules";
            // 
            // pnlHistoryView
            // 
            pnlHistoryView.BackColor = Color.FromArgb(27, 27, 31);
            pnlHistoryView.Controls.Add(pnlHistoryGridContainer);
            pnlHistoryView.Controls.Add(pnlHistoryHeader);
            pnlHistoryView.Dock = DockStyle.Fill;
            pnlHistoryView.Location = new Point(0, 0);
            pnlHistoryView.Margin = new Padding(4, 5, 4, 5);
            pnlHistoryView.Name = "pnlHistoryView";
            pnlHistoryView.Size = new Size(1158, 1016);
            pnlHistoryView.TabIndex = 2;
            pnlHistoryView.Visible = false;
            // 
            // pnlHistoryGridContainer
            // 
            pnlHistoryGridContainer.Controls.Add(dgvHistory);
            pnlHistoryGridContainer.Dock = DockStyle.Fill;
            pnlHistoryGridContainer.Location = new Point(0, 124);
            pnlHistoryGridContainer.Margin = new Padding(4, 5, 4, 5);
            pnlHistoryGridContainer.Name = "pnlHistoryGridContainer";
            pnlHistoryGridContainer.Padding = new Padding(40, 20, 40, 40);
            pnlHistoryGridContainer.Size = new Size(1158, 892);
            pnlHistoryGridContainer.TabIndex = 1;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.FromArgb(30, 30, 35);
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHistory.ColumnHeadersHeight = 40;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHistoryTime, colHistoryAction, colHistoryDetails, colHistoryResult });
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.FromArgb(44, 44, 52);
            dgvHistory.Location = new Point(40, 20);
            dgvHistory.Margin = new Padding(4, 5, 4, 5);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.RowTemplate.Height = 38;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1078, 832);
            dgvHistory.TabIndex = 0;
            // 
            // colHistoryTime
            // 
            colHistoryTime.FillWeight = 16F;
            colHistoryTime.HeaderText = "Time";
            colHistoryTime.MinimumWidth = 6;
            colHistoryTime.Name = "colHistoryTime";
            colHistoryTime.ReadOnly = true;
            // 
            // colHistoryAction
            // 
            colHistoryAction.FillWeight = 20F;
            colHistoryAction.HeaderText = "Action";
            colHistoryAction.MinimumWidth = 6;
            colHistoryAction.Name = "colHistoryAction";
            colHistoryAction.ReadOnly = true;
            // 
            // colHistoryDetails
            // 
            colHistoryDetails.FillWeight = 46F;
            colHistoryDetails.HeaderText = "Details";
            colHistoryDetails.MinimumWidth = 6;
            colHistoryDetails.Name = "colHistoryDetails";
            colHistoryDetails.ReadOnly = true;
            // 
            // colHistoryResult
            // 
            colHistoryResult.FillWeight = 18F;
            colHistoryResult.HeaderText = "Result";
            colHistoryResult.MinimumWidth = 6;
            colHistoryResult.Name = "colHistoryResult";
            colHistoryResult.ReadOnly = true;
            // 
            // pnlHistoryHeader
            // 
            pnlHistoryHeader.Controls.Add(btnClearHistory);
            pnlHistoryHeader.Controls.Add(lblHistorySubtitle);
            pnlHistoryHeader.Controls.Add(lblHistoryTitle);
            pnlHistoryHeader.Dock = DockStyle.Top;
            pnlHistoryHeader.Location = new Point(0, 0);
            pnlHistoryHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHistoryHeader.Name = "pnlHistoryHeader";
            pnlHistoryHeader.Size = new Size(1158, 124);
            pnlHistoryHeader.TabIndex = 0;
            // 
            // btnClearHistory
            // 
            btnClearHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearHistory.BackColor = Color.FromArgb(42, 42, 50);
            btnClearHistory.Cursor = Cursors.Hand;
            btnClearHistory.Enabled = false;
            btnClearHistory.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnClearHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 52, 62);
            btnClearHistory.FlatStyle = FlatStyle.Flat;
            btnClearHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearHistory.ForeColor = Color.FromArgb(232, 234, 240);
            btnClearHistory.Location = new Point(946, 34);
            btnClearHistory.Margin = new Padding(4, 5, 4, 5);
            btnClearHistory.Name = "btnClearHistory";
            btnClearHistory.Size = new Size(171, 60);
            btnClearHistory.TabIndex = 2;
            btnClearHistory.Text = "Clear History";
            btnClearHistory.UseVisualStyleBackColor = false;
            btnClearHistory.Click += btnClearHistory_Click;
            // 
            // lblHistorySubtitle
            // 
            lblHistorySubtitle.AutoSize = true;
            lblHistorySubtitle.Font = new Font("Segoe UI", 9F);
            lblHistorySubtitle.ForeColor = Color.FromArgb(148, 152, 166);
            lblHistorySubtitle.Location = new Point(41, 75);
            lblHistorySubtitle.Margin = new Padding(4, 0, 4, 0);
            lblHistorySubtitle.Name = "lblHistorySubtitle";
            lblHistorySubtitle.Size = new Size(401, 25);
            lblHistorySubtitle.TabIndex = 1;
            lblHistorySubtitle.Text = "Move and undo actions from the current session.";
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.FromArgb(240, 242, 246);
            lblHistoryTitle.Location = new Point(40, 26);
            lblHistoryTitle.Margin = new Padding(4, 0, 4, 0);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(118, 40);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "History";
            // 
            // fbdFolder
            // 
            fbdFolder.Description = "Select a folder to organize";
            fbdFolder.UseDescriptionForTitle = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 27, 31);
            ClientSize = new Size(1458, 1066);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlStatusBar);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(232, 234, 240);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1248, 900);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Windows File Organizer";
            pnlSidebar.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            pnlStatusBar.ResumeLayout(false);
            pnlStatusBar.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlFilesView.ResumeLayout(false);
            pnlFilesGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            pnlFilesActionBar.ResumeLayout(false);
            pnlFilesActionBar.PerformLayout();
            pnlFolderBar.ResumeLayout(false);
            pnlPathInput.ResumeLayout(false);
            pnlPathInput.PerformLayout();
            pnlFilesHeader.ResumeLayout(false);
            pnlFilesHeader.PerformLayout();
            pnlRulesView.ResumeLayout(false);
            pnlRulesGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRules).EndInit();
            pnlRulesHeader.ResumeLayout(false);
            pnlRulesHeader.PerformLayout();
            pnlHistoryView.ResumeLayout(false);
            pnlHistoryGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            pnlHistoryHeader.ResumeLayout(false);
            pnlHistoryHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlSidebarBorder;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblAppSub;
        private System.Windows.Forms.Button btnNavFiles;
        private System.Windows.Forms.Button btnNavRules;
        private System.Windows.Forms.Button btnNavHistory;

        private System.Windows.Forms.Panel pnlStatusBar;
        private System.Windows.Forms.Panel pnlStatusTopBorder;
        private System.Windows.Forms.Label lblStatusText;

        private System.Windows.Forms.Panel pnlContent;

        private System.Windows.Forms.Panel pnlFilesView;
        private System.Windows.Forms.Panel pnlFilesHeader;
        private System.Windows.Forms.Label lblFilesTitle;
        private System.Windows.Forms.Label lblFilesSubtitle;
        private System.Windows.Forms.Panel pnlFolderBar;
        private System.Windows.Forms.Panel pnlPathInput;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.Panel pnlFilesActionBar;
        private System.Windows.Forms.Panel pnlActionTopBorder;
        private System.Windows.Forms.Label lblFilesSummary;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnMoveFiles;
        private System.Windows.Forms.Panel pnlFilesGridContainer;
        private System.Windows.Forms.DataGridView dgvFiles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFileName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExtension;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTargetFolder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        private System.Windows.Forms.Panel pnlRulesView;
        private System.Windows.Forms.Panel pnlRulesHeader;
        private System.Windows.Forms.Label lblRulesTitle;
        private System.Windows.Forms.Label lblRulesSubtitle;
        private System.Windows.Forms.Button btnAddRule;
        private System.Windows.Forms.Button btnRemoveRule;
        private System.Windows.Forms.Panel pnlRulesGridContainer;
        private System.Windows.Forms.DataGridView dgvRules;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colRuleActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRuleFolder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRuleExtensions;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRuleDescription;

        private System.Windows.Forms.Panel pnlHistoryView;
        private System.Windows.Forms.Panel pnlHistoryHeader;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.Label lblHistorySubtitle;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.Panel pnlHistoryGridContainer;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryDetails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryResult;

        private System.Windows.Forms.FolderBrowserDialog fbdFolder;
    }
}