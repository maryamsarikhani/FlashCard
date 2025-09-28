using FlashWise;
using System;
using System.IO;
using System.Windows.Forms;

namespace FlashCard
{
    public partial class StartupForm : Form
    {
        public StartupForm()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog { Filter = "CSV files (*.csv)|*.csv" };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
                txtFilePath.Text = openFileDialog.FileName;
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            var filePath = txtFilePath.Text.Trim();
            if (!File.Exists(filePath))
            {
                MessageBox.Show("لطفاً ابتدا یک فایل CSV معتبر انتخاب کنید.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var flashForm = new FlashCardForm(filePath);
            flashForm.FormClosed += (s, args) => this.Show();
            flashForm.Show();
            this.Hide();
        }
    }
}
