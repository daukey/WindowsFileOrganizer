using System;
using System.Windows.Forms;
using WindowsFileOrganizer.Core.Rules;

namespace WindowsFileOrganizer.UI
{
    public partial class AddRuleForm : Form
    {
        public CustomRule? CreatedRule { get; private set; }

        public AddRuleForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            lblValidationError.Text = string.Empty;

            try
            {
                CreatedRule = new CustomRule(txtFolderName.Text, txtExtensions.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                lblValidationError.Text = ex.Message;
            }
        }
    }
}