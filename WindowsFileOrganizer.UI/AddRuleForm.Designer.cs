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
            lblTitle.Location = new Point(27, 27);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(185, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Custom Rule";
            // 
            // lblFolderName
            // 
            lblFolderName.AutoSize = true;
            lblFolderName.Font = new Font("Segoe UI", 9F);
            lblFolderName.ForeColor = Color.FromArgb(160, 165, 178);
            lblFolderName.Location = new Point(27, 83);
            lblFolderName.Name = "lblFolderName";
            lblFolderName.Size = new Size(140, 20);
            lblFolderName.TabIndex = 1;
            lblFolderName.Text = "Target Folder Name";
            // 
            // pnlFolderInput
            // 
            pnlFolderInput.BackColor = Color.FromArgb(36, 36, 43);
            pnlFolderInput.Controls.Add(txtFolderName);
            pnlFolderInput.Location = new Point(27, 111);
            pnlFolderInput.Margin = new Padding(3, 4, 3, 4);
            pnlFolderInput.Name = "pnlFolderInput";
            pnlFolderInput.Padding = new Padding(11, 11, 11, 8);
            pnlFolderInput.Size = new Size(425, 45);
            pnlFolderInput.TabIndex = 2;
            // 
            // txtFolderName
            // 
            txtFolderName.BackColor = Color.FromArgb(36, 36, 43);
            txtFolderName.BorderStyle = BorderStyle.None;
            txtFolderName.Dock = DockStyle.Fill;
            txtFolderName.Font = new Font("Segoe UI", 9.5F);
            txtFolderName.ForeColor = Color.FromArgb(232, 234, 240);
            txtFolderName.Location = new Point(11, 11);
            txtFolderName.Margin = new Padding(3, 4, 3, 4);
            txtFolderName.Name = "txtFolderName";
            txtFolderName.PlaceholderText = "e.g. Audio, Videos, Projects";
            txtFolderName.Size = new Size(403, 22);
            txtFolderName.TabIndex = 0;
            // 
            // lblExtensions
            // 
            lblExtensions.AutoSize = true;
            lblExtensions.Font = new Font("Segoe UI", 9F);
            lblExtensions.ForeColor = Color.FromArgb(160, 165, 178);
            lblExtensions.Location = new Point(27, 179);
            lblExtensions.Name = "lblExtensions";
            lblExtensions.Size = new Size(239, 20);
            lblExtensions.TabIndex = 3;
            lblExtensions.Text = "File Extensions (comma separated)";
            // 
            // pnlExtensionsInput
            // 
            pnlExtensionsInput.BackColor = Color.FromArgb(36, 36, 43);
            pnlExtensionsInput.Controls.Add(txtExtensions);
            pnlExtensionsInput.Location = new Point(27, 207);
            pnlExtensionsInput.Margin = new Padding(3, 4, 3, 4);
            pnlExtensionsInput.Name = "pnlExtensionsInput";
            pnlExtensionsInput.Padding = new Padding(11, 11, 11, 8);
            pnlExtensionsInput.Size = new Size(425, 45);
            pnlExtensionsInput.TabIndex = 4;
            // 
            // txtExtensions
            // 
            txtExtensions.BackColor = Color.FromArgb(36, 36, 43);
            txtExtensions.BorderStyle = BorderStyle.None;
            txtExtensions.Dock = DockStyle.Fill;
            txtExtensions.Font = new Font("Segoe UI", 9.5F);
            txtExtensions.ForeColor = Color.FromArgb(232, 234, 240);
            txtExtensions.Location = new Point(11, 11);
            txtExtensions.Margin = new Padding(3, 4, 3, 4);
            txtExtensions.Name = "txtExtensions";
            txtExtensions.PlaceholderText = "e.g. .mp3, .wav, .flac";
            txtExtensions.Size = new Size(403, 22);
            txtExtensions.TabIndex = 0;
            // 
            // lblValidationError
            // 
            lblValidationError.AutoSize = true;
            lblValidationError.Font = new Font("Segoe UI", 8.5F);
            lblValidationError.ForeColor = Color.FromArgb(248, 113, 113);
            lblValidationError.Location = new Point(27, 264);
            lblValidationError.MaximumSize = new Size(425, 0);
            lblValidationError.Name = "lblValidationError";
            lblValidationError.Size = new Size(0, 20);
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
            btnCancel.Location = new Point(217, 309);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 45);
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
            btnSave.Location = new Point(338, 309);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(114, 45);
            btnSave.TabIndex = 7;
            btnSave.Text = "Add Rule";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // AddRuleForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(27, 27, 31);
            CancelButton = btnCancel;
            ClientSize = new Size(480, 381);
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
            Margin = new Padding(3, 4, 3, 4);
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