using CsvHelper;
using CsvHelper.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace FlashWise
{
    public partial class FlashCardForm : Form
    {
        private List<FlashCard> flashCards = new List<FlashCard>();
        private int currentIndex = 0;
        private string currentFilePath;

        public FlashCardForm(string filePath)
        {
            InitializeComponent();
            currentFilePath = filePath;
            LoadFlashCards(filePath);
        }

        private void LoadFlashCards(string filePath)
        {
            try
            {
                var reader = new StreamReader(filePath);
                var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
                csv.Context.RegisterClassMap<FlashCardMap>();
                flashCards = csv.GetRecords<FlashCard>().ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطا در بارگذاری فایل:\n{ex.Message}", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (flashCards.Count == 0)
            {
                MessageBox.Show("هیچ فلش کارتی در فایل یافت نشد.", "هشدار", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentIndex = 0;
            ShowCard(currentIndex);
        }

        private void ShowCard(int index)
        {
            if (index < 0 || index >= flashCards.Count)
            {
                MessageBox.Show("فلش کارتی برای نمایش وجود ندارد.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var card = flashCards[index];
            lblWord.Text = card.Word;
            lblType.Text = card.Type;
            lblPronunciation.Text = card.Pronunciation;

            listExample.Text = listMeaningFa.Text = listMeaningEn.Text =
            listSynonyms.Text = listOpposites.Text = listOtherCases.Text = "";

            progressBar.Value = (int)((index + 1) * 100 / flashCards.Count);
        }

        public sealed class FlashCardMap : ClassMap<FlashCard>
        {
            public FlashCardMap()
            {
                Map(m => m.Word).Name("Word");
                Map(m => m.Type).Name("Type");
                Map(m => m.Pronunciation).Name("Pronunciation");
                Map(m => m.Other_Cases).Name("Other_Cases");
                Map(m => m.MeaningEn).Name("English_Meaning");
                Map(m => m.MeaningFa).Name("Persian_Meaning");
                Map(m => m.Synonyms).Name("Synonyms");
                Map(m => m.Opposites).Name("Opposites");
                Map(m => m.Example).Name("Example");
            }
        }

        private void btnShowMeaning_Click(object sender, EventArgs e)
        {
            var card = flashCards[currentIndex];

            listExample.Text = card.Example;
            listMeaningFa.Text = card.MeaningFa;
            listMeaningEn.Text = card.MeaningEn;
            listSynonyms.Text = card.Synonyms;
            listOpposites.Text = card.Opposites;
            listOtherCases.Text = card.Other_Cases;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < flashCards.Count - 1)
            {
                currentIndex++;
                ShowCard(currentIndex);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowCard(currentIndex);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                btnShowMeaning.PerformClick();
                return true;
            }
            else if (keyData == Keys.Right)
            {
                btnNext.PerformClick();
                return true;
            }
            else if (keyData == Keys.Left)
            {
                btnPrevious.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        private void btnReloadFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV files (*.csv)|*.csv";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadFlashCards(openFileDialog.FileName);
            }

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void grpCardDetails_Enter(object sender, EventArgs e)
        {

        }
    }
}
