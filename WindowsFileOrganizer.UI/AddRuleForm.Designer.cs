namespace WindowsFileOrganizer.UI
{
    partial class AddRuleForm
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
            lblTitle = new Label();
            lblFolderName = new Label();
            pnlFolderInput = new Panel();
            txtFolderName = new TextBox();
            lblExtensions = new Label();
            pnlExtensionsInput = new Panel();
            txtExtensions = new TextBox();
            lblValidationError = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            pnlFolderInput.SuspendLayout();
            pnlExtensionsInput.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(240, 242, 246);
            lblTitle.Location = new Point(34, 34);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(219, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Custom Rule";
            // 
            // lblFolderName
            // 
            lblFolderName.AutoSize = true;
            lblFolderName.Font = new Font("Segoe UI", 9F);
            lblFolderName.ForeColor = Color.FromArgb(160, 165, 178);
            lblFolderName.Location = new Point(34, 104);
            lblFolderName.Margin = new Padding(4, 0, 4, 0);
            lblFolderName.Name = "lblFolderName";
            lblFolderName.Size = new Size(167, 25);
            lblFolderName.TabIndex = 1;
            lblFolderName.Text = "Target Folder Name";
            // 
            // pnlFolderInput
            // 
            pnlFolderInput.BackColor = Color.FromArgb(36, 36, 43);
            pnlFolderInput.Controls.Add(txtFolderName);
            pnlFolderInput.Location = new Point(34, 139);
            pnlFolderInput.Margin = new Padding(4, 5, 4, 5);
            pnlFolderInput.Name = "pnlFolderInput";
            pnlFolderInput.Padding = new Padding(14, 14, 14, 10);
            pnlFolderInput.Size = new Size(531, 56);
            pnlFolderInput.TabIndex = 2;
            // 
            // txtFolderName
            // 
            txtFolderName.BackColor = Color.FromArgb(36, 36, 43);
            txtFolderName.BorderStyle = BorderStyle.None;
            txtFolderName.Dock = DockStyle.Fill;
            txtFolderName.Font = new Font("Segoe UI", 9.5F);
            txtFolderName.ForeColor = Color.FromArgb(232, 234, 240);
            txtFolderName.Location = new Point(14, 14);
            txtFolderName.Margin = new Padding(4, 5, 4, 5);
            txtFolderName.Name = "txtFolderName";
            txtFolderName.PlaceholderText = "e.g. Audio, Videos, Projects";
            txtFolderName.Size = new Size(503, 26);
            txtFolderName.TabIndex = 0;
            // 
            // lblExtensions
            // 
            lblExtensions.AutoSize = true;
            lblExtensions.Font = new Font("Segoe UI", 9F);
            lblExtensions.ForeColor = Color.FromArgb(160, 165, 178);
            lblExtensions.Location = new Point(34, 224);
            lblExtensions.Margin = new Padding(4, 0, 4, 0);
            lblExtensions.Name = "lblExtensions";
            lblExtensions.Size = new Size(284, 25);
            lblExtensions.TabIndex = 3;
            lblExtensions.Text = "File Extensions (comma separated)";
            // 
            // pnlExtensionsInput
            // 
            pnlExtensionsInput.BackColor = Color.FromArgb(36, 36, 43);
            pnlExtensionsInput.Controls.Add(txtExtensions);
            pnlExtensionsInput.Location = new Point(34, 259);
            pnlExtensionsInput.Margin = new Padding(4, 5, 4, 5);
            pnlExtensionsInput.Name = "pnlExtensionsInput";
            pnlExtensionsInput.Padding = new Padding(14, 14, 14, 10);
            pnlExtensionsInput.Size = new Size(531, 56);
            pnlExtensionsInput.TabIndex = 4;
            // 
            // txtExtensions
            // 
            txtExtensions.BackColor = Color.FromArgb(36, 36, 43);
            txtExtensions.BorderStyle = BorderStyle.None;
            txtExtensions.Dock = DockStyle.Fill;
            txtExtensions.Font = new Font("Segoe UI", 9.5F);
            txtExtensions.ForeColor = Color.FromArgb(232, 234, 240);
            txtExtensions.Location = new Point(14, 14);
            txtExtensions.Margin = new Padding(4, 5, 4, 5);
            txtExtensions.Name = "txtExtensions";
            txtExtensions.PlaceholderText = "e.g. .mp3, .wav, .flac";
            txtExtensions.Size = new Size(503, 26);
            txtExtensions.TabIndex = 0;
            // 
            // lblValidationError
            // 
            lblValidationError.AutoSize = true;
            lblValidationError.Font = new Font("Segoe UI", 8.5F);
            lblValidationError.ForeColor = Color.FromArgb(248, 113, 113);
            lblValidationError.Location = new Point(34, 330);
            lblValidationError.Margin = new Padding(4, 0, 4, 0);
            lblValidationError.MaximumSize = new Size(531, 0);
            lblValidationError.Name = "lblValidationError";
            lblValidationError.Size = new Size(0, 23);
            lblValidationError.TabIndex = 5;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(42, 42, 50);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(58, 58, 68);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 52, 62);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(232, 234, 240);
            btnCancel.Location = new Point(271, 386);
            btnCancel.Margin = new Padding(4, 5, 4, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(138, 56);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(59, 130, 246);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(77, 144, 250);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(422, 386);
            btnSave.Margin = new Padding(4, 5, 4, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(142, 56);
            btnSave.TabIndex = 7;
            btnSave.Text = "Add Rule";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // AddRuleForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 27, 31);
            CancelButton = btnCancel;
            ClientSize = new Size(600, 476);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblValidationError);
            Controls.Add(pnlExtensionsInput);
            Controls.Add(lblExtensions);
            Controls.Add(pnlFolderInput);
            Controls.Add(lblFolderName);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9F);
            ForeColor = Color.FromArgb(232, 234, 240);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddRuleForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Rule";
            pnlFolderInput.ResumeLayout(false);
            pnlFolderInput.PerformLayout();
            pnlExtensionsInput.ResumeLayout(false);
            pnlExtensionsInput.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFolderName;
        private System.Windows.Forms.Panel pnlFolderInput;
        private System.Windows.Forms.TextBox txtFolderName;
        private System.Windows.Forms.Label lblExtensions;
        private System.Windows.Forms.Panel pnlExtensionsInput;
        private System.Windows.Forms.TextBox txtExtensions;
        private System.Windows.Forms.Label lblValidationError;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}