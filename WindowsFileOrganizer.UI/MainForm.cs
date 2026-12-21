using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using WindowsFileOrganizer.Core.Abstract;
using WindowsFileOrganizer.Core.Interfaces;
using WindowsFileOrganizer.Services;
using WindowsFileOrganizer.Core.Rules;

namespace WindowsFileOrganizer.UI
{
    public partial class MainForm : Form
    {
        private readonly FolderOrganizerService _service;
        private bool _isLoadingRules = false;

        private readonly Color _navActiveBg = Color.FromArgb(37, 37, 45);
        private readonly Color _navInactiveBg = Color.FromArgb(20, 20, 23);
        private readonly Color _navActiveFg = Color.FromArgb(240, 242, 246);
        private readonly Color _navInactiveFg = Color.FromArgb(154, 158, 172);

        private readonly Font _navActiveFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font _navInactiveFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        private readonly Font _gridBoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private readonly Font _gridItalicFont = new Font("Segoe UI", 9.5F, FontStyle.Italic);

        public MainForm()
        {
            InitializeComponent();

            ApplyGridDarkTheme(dgvFiles);
            ApplyGridDarkTheme(dgvRules);
            ApplyGridDarkTheme(dgvHistory);

            _service = new FolderOrganizerService();

            dgvFiles.CellFormatting += dgvFiles_CellFormatting;
            dgvHistory.CellFormatting += dgvHistory_CellFormatting;
            dgvRules.CurrentCellDirtyStateChanged += dgvRules_CurrentCellDirtyStateChanged;
            dgvRules.CellValueChanged += dgvRules_CellValueChanged;
            dgvRules.SelectionChanged += dgvRules_SelectionChanged;

            LoadRulesGrid();
            SwitchView(pnlFilesView, btnNavFiles);
        }
        private void ApplyGridDarkTheme(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.FromArgb(26, 26, 32);
            dgv.GridColor = Color.FromArgb(46, 46, 56);
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(34, 34, 42),
                ForeColor = Color.FromArgb(180, 184, 196),
                SelectionBackColor = Color.FromArgb(34, 34, 42),
                SelectionForeColor = Color.FromArgb(180, 184, 196),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(8, 6, 8, 6)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(26, 26, 32),
                ForeColor = Color.FromArgb(232, 234, 240),
                SelectionBackColor = Color.FromArgb(46, 58, 80),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(8, 4, 8, 4)
            };

            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(30, 30, 38),
                ForeColor = Color.FromArgb(232, 234, 240),
                SelectionBackColor = Color.FromArgb(46, 58, 80),
                SelectionForeColor = Color.White
            };
        }
        private void SwitchView(Panel activePanel, Button activeButton)
        {
            pnlFilesView.Visible = activePanel == pnlFilesView;
            pnlRulesView.Visible = activePanel == pnlRulesView;
            pnlHistoryView.Visible = activePanel == pnlHistoryView;

            SetNavStyle(btnNavFiles, activeButton == btnNavFiles);
            SetNavStyle(btnNavRules, activeButton == btnNavRules);
            SetNavStyle(btnNavHistory, activeButton == btnNavHistory);
        }

        private void SetNavStyle(Button button, bool isActive)
        {
            button.BackColor = isActive ? _navActiveBg : _navInactiveBg;
            button.ForeColor = isActive ? _navActiveFg : _navInactiveFg;
            button.Font = isActive ? _navActiveFont : _navInactiveFont;
        }

        private void btnNavFiles_Click(object sender, EventArgs e)
        {
            SwitchView(pnlFilesView, btnNavFiles);
        }

        private void btnNavRules_Click(object sender, EventArgs e)
        {
            SwitchView(pnlRulesView, btnNavRules);
        }

        private void btnNavHistory_Click(object sender, EventArgs e)
        {
            SwitchView(pnlHistoryView, btnNavHistory);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (fbdFolder.ShowDialog(this) == DialogResult.OK)
            {
                txtFolderPath.Text = fbdFolder.SelectedPath;
                btnScan.Enabled = true;
                ScanCurrentFolder();
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            ScanCurrentFolder();
        }

        private void ScanCurrentFolder()
        {
            if (string.IsNullOrWhiteSpace(txtFolderPath.Text))
            {
                return;
            }

            try
            {
                _service.ScanFolder(txtFolderPath.Text);
                RefreshFilesGrid();

                int total = _service.CurrentOperations.Count;
                int ready = _service.ReadyCount;

                lblStatusText.Text = total == 0
                    ? "No files found in the selected folder."
                    : $"Scanned {total} file(s). {ready} ready to move.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Scan Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatusText.Text = "Could not scan the selected folder.";
            }
        }

        private void RefreshFilesGrid()
        {
            dgvFiles.Rows.Clear();

            foreach (IFileOperation operation in _service.CurrentOperations)
            {
                dgvFiles.Rows.Add(
                    operation.FileName,
                    operation.Extension,
                    operation.DestinationFolder,
                    operation.Status);
            }

            dgvFiles.ClearSelection();
            UpdateFilesActionBar();
        }

        private void UpdateFilesActionBar()
        {
            int total = _service.CurrentOperations.Count;
            int ready = _service.ReadyCount;

            if (string.IsNullOrWhiteSpace(_service.CurrentFolderPath))
            {
                lblFilesSummary.Text = "No folder scanned yet.";
            }
            else if (total == 0)
            {
                lblFilesSummary.Text = "This folder has no files to organize.";
            }
            else
            {
                lblFilesSummary.Text = $"{total} file(s) found  •  {ready} ready to move";
            }

            if (ready > 0)
            {
                btnMoveFiles.Text = ready == 1 ? "Move 1 File" : $"Move {ready} Files";
                btnMoveFiles.Enabled = true;
            }
            else
            {
                btnMoveFiles.Text = "Nothing to Move";
                btnMoveFiles.Enabled = false;
            }

            btnUndo.Enabled = _service.CanUndo;
        }

        private void btnMoveFiles_Click(object sender, EventArgs e)
        {

            int moved = _service.ExecuteAll(out int failed);

            RefreshFilesGrid();
            RefreshHistoryGrid();

            if (moved == 0 && failed == 0)
            {
                lblStatusText.Text = "There are no files ready to move.";
            }
            else if (failed == 0)
            {
                lblStatusText.Text = $"Moved {moved} file(s) successfully.";
            }
            else
            {
                lblStatusText.Text = $"Moved {moved} file(s), {failed} failed.";
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            int restored = _service.UndoLast(out int failed);

            RefreshFilesGrid();
            RefreshHistoryGrid();

            lblStatusText.Text = failed == 0
                ? $"Restored {restored} file(s) back to their original location."
                : $"Restored {restored} file(s), {failed} failed.";
        }

        private void LoadRulesGrid()
        {
            _isLoadingRules = true;
            dgvRules.Rows.Clear();

            foreach (FileRule rule in _service.Rules)
            {
                dgvRules.Rows.Add(
                    rule.IsActive,
                    rule.TargetFolder,
                    rule.ExtensionsDisplay,
                    rule.GetDescription());
            }

            dgvRules.ClearSelection();
            _isLoadingRules = false;
            UpdateRemoveRuleButton();
        }

        private void dgvRules_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
        {
            if (dgvRules.IsCurrentCellDirty && dgvRules.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvRules.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvRules_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (_isLoadingRules || e.RowIndex < 0 || e.ColumnIndex != colRuleActive.Index)
            {
                return;
            }

            bool isActive = Convert.ToBoolean(dgvRules.Rows[e.RowIndex].Cells[colRuleActive.Index].Value);
            FileRule rule = _service.Rules[e.RowIndex];
            rule.IsActive = isActive;

            if (!string.IsNullOrWhiteSpace(_service.CurrentFolderPath) && Directory.Exists(_service.CurrentFolderPath))
            {
                ScanCurrentFolder();
            }

            lblStatusText.Text = $"Rule '{rule.TargetFolder}' {(isActive ? "enabled" : "disabled")}.";
        }

        private void btnAddRule_Click(object sender, EventArgs e)
        {
            using (AddRuleForm dialog = new AddRuleForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.CreatedRule != null)
                {
                    _service.AddRule(dialog.CreatedRule);
                    LoadRulesGrid();

                    if (!string.IsNullOrWhiteSpace(_service.CurrentFolderPath) && Directory.Exists(_service.CurrentFolderPath))
                    {
                        ScanCurrentFolder();
                    }

                    lblStatusText.Text = $"Added custom rule for '{dialog.CreatedRule.TargetFolder}'.";
                }
            }
        }
        private void dgvRules_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingRules)
            {
                return;
            }

            UpdateRemoveRuleButton();
        }

        private void UpdateRemoveRuleButton()
        {
            if (dgvRules.SelectedRows.Count == 0)
            {
                btnRemoveRule.Enabled = false;
                return;
            }

            int index = dgvRules.SelectedRows[0].Index;
            btnRemoveRule.Enabled = index >= 0 &&
                                    index < _service.Rules.Count &&
                                    _service.Rules[index] is CustomRule;
        }

        private void btnRemoveRule_Click(object sender, EventArgs e)
        {
            if (dgvRules.SelectedRows.Count == 0)
            {
                return;
            }

            int index = dgvRules.SelectedRows[0].Index;
            if (index < 0 || index >= _service.Rules.Count)
            {
                return;
            }

            FileRule selectedRule = _service.Rules[index];

            if (_service.RemoveRule(selectedRule))
            {
                LoadRulesGrid();

                if (!string.IsNullOrWhiteSpace(_service.CurrentFolderPath) && Directory.Exists(_service.CurrentFolderPath))
                {
                    ScanCurrentFolder();
                }

                lblStatusText.Text = $"Removed custom rule '{selectedRule.TargetFolder}'.";
            }
        }

        private void RefreshHistoryGrid()
        {
            dgvHistory.Rows.Clear();

            foreach (HistoryEntry entry in _service.History)
            {
                dgvHistory.Rows.Add(entry.Time, entry.Action, entry.Details, entry.Result);
            }

            dgvHistory.ClearSelection();
            btnClearHistory.Enabled = _service.History.Count > 0;
        }

        private void btnClearHistory_Click(object sender, EventArgs e)
        {
            _service.ClearHistory();
            RefreshHistoryGrid();
            lblStatusText.Text = "History cleared.";
        }

        private void dgvFiles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || e.Value == null)
            {
                return;
            }

            string text = e.Value.ToString() ?? string.Empty;

            if (e.ColumnIndex == colStatus.Index)
            {
                switch (text)
                {
                    case "Ready":
                        e.CellStyle.ForeColor = Color.FromArgb(96, 165, 250);
                        e.CellStyle.Font = _gridBoldFont;
                        break;
                    case "Moved":
                        e.CellStyle.ForeColor = Color.FromArgb(74, 222, 128);
                        e.CellStyle.Font = _gridBoldFont;
                        break;
                    case "Restored":
                        e.CellStyle.ForeColor = Color.FromArgb(250, 204, 21);
                        e.CellStyle.Font = _gridBoldFont;
                        break;
                    case "Failed":
                        e.CellStyle.ForeColor = Color.FromArgb(248, 113, 113);
                        e.CellStyle.Font = _gridBoldFont;
                        break;
                    default:
                        e.CellStyle.ForeColor = Color.FromArgb(130, 134, 148);
                        break;
                }
            }
            else if (e.ColumnIndex == colTargetFolder.Index && text == "Stays here")
            {
                e.CellStyle.ForeColor = Color.FromArgb(130, 134, 148);
                e.CellStyle.Font = _gridItalicFont;
            }
        }

        private void dgvHistory_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null || e.Value == null)
            {
                return;
            }

            if (e.ColumnIndex == colHistoryResult.Index)
            {
                string text = e.Value.ToString() ?? string.Empty;

                if (text == "Success")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(74, 222, 128);
                    e.CellStyle.Font = _gridBoldFont;
                }
                else if (text == "Restored")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(250, 204, 21);
                    e.CellStyle.Font = _gridBoldFont;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(248, 113, 113);
                    e.CellStyle.Font = _gridBoldFont;
                }
            }
        }
    }
}