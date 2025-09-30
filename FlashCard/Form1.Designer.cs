using System.Drawing;
using System.Windows.Forms;

namespace FlashWise
{
    partial class FlashCardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlashCardForm));
            this.grpCardDetails = new System.Windows.Forms.GroupBox();
            this.listOtherCases = new System.Windows.Forms.ListBox();
            this.listOpposites = new System.Windows.Forms.ListBox();
            this.listSynonyms = new System.Windows.Forms.ListBox();
            this.listExample = new System.Windows.Forms.ListBox();
            this.listMeaningFa = new System.Windows.Forms.ListBox();
            this.listMeaningEn = new System.Windows.Forms.ListBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblMeaningFa = new System.Windows.Forms.Label();
            this.lblPronunciation = new System.Windows.Forms.Label();
            this.lblWord = new System.Windows.Forms.Label();
            this.btnShowMeaning = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.Separetor = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.grpCardDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpCardDetails
            // 
            this.grpCardDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCardDetails.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.grpCardDetails.Controls.Add(this.listOtherCases);
            this.grpCardDetails.Controls.Add(this.listOpposites);
            this.grpCardDetails.Controls.Add(this.listSynonyms);
            this.grpCardDetails.Controls.Add(this.listExample);
            this.grpCardDetails.Controls.Add(this.listMeaningFa);
            this.grpCardDetails.Controls.Add(this.listMeaningEn);
            this.grpCardDetails.Controls.Add(this.label7);
            this.grpCardDetails.Controls.Add(this.btnReload);
            this.grpCardDetails.Controls.Add(this.label6);
            this.grpCardDetails.Controls.Add(this.label5);
            this.grpCardDetails.Controls.Add(this.label4);
            this.grpCardDetails.Controls.Add(this.label3);
            this.grpCardDetails.Controls.Add(this.label2);
            this.grpCardDetails.Controls.Add(this.label1);
            this.grpCardDetails.Controls.Add(this.lblType);
            this.grpCardDetails.Controls.Add(this.lblMeaningFa);
            this.grpCardDetails.Controls.Add(this.lblPronunciation);
            this.grpCardDetails.Controls.Add(this.lblWord);
            this.grpCardDetails.Controls.Add(this.btnShowMeaning);
            this.grpCardDetails.Controls.Add(this.btnPrevious);
            this.grpCardDetails.Controls.Add(this.btnNext);
            this.grpCardDetails.Controls.Add(this.Separetor);
            this.grpCardDetails.Location = new System.Drawing.Point(8, 4);
            this.grpCardDetails.Name = "grpCardDetails";
            this.grpCardDetails.Size = new System.Drawing.Size(609, 472);
            this.grpCardDetails.TabIndex = 3;
            this.grpCardDetails.TabStop = false;
            this.grpCardDetails.Enter += new System.EventHandler(this.grpCardDetails_Enter);
            // 
            // listOtherCases
            // 
            this.listOtherCases.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listOtherCases.FormattingEnabled = true;
            this.listOtherCases.Location = new System.Drawing.Point(332, 276);
            this.listOtherCases.Name = "listOtherCases";
            this.listOtherCases.Size = new System.Drawing.Size(248, 39);
            this.listOtherCases.TabIndex = 27;
            // 
            // listOpposites
            // 
            this.listOpposites.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listOpposites.FormattingEnabled = true;
            this.listOpposites.Location = new System.Drawing.Point(332, 219);
            this.listOpposites.Name = "listOpposites";
            this.listOpposites.Size = new System.Drawing.Size(248, 39);
            this.listOpposites.TabIndex = 26;
            // 
            // listSynonyms
            // 
            this.listSynonyms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listSynonyms.FormattingEnabled = true;
            this.listSynonyms.Location = new System.Drawing.Point(332, 155);
            this.listSynonyms.Name = "listSynonyms";
            this.listSynonyms.Size = new System.Drawing.Size(248, 39);
            this.listSynonyms.TabIndex = 25;
            // 
            // listExample
            // 
            this.listExample.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listExample.FormattingEnabled = true;
            this.listExample.Location = new System.Drawing.Point(38, 342);
            this.listExample.Name = "listExample";
            this.listExample.Size = new System.Drawing.Size(542, 39);
            this.listExample.TabIndex = 24;
            // 
            // listMeaningFa
            // 
            this.listMeaningFa.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listMeaningFa.FormattingEnabled = true;
            this.listMeaningFa.Location = new System.Drawing.Point(38, 243);
            this.listMeaningFa.Name = "listMeaningFa";
            this.listMeaningFa.Size = new System.Drawing.Size(238, 78);
            this.listMeaningFa.TabIndex = 23;
            // 
            // listMeaningEn
            // 
            this.listMeaningEn.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listMeaningEn.FormattingEnabled = true;
            this.listMeaningEn.Location = new System.Drawing.Point(38, 155);
            this.listMeaningEn.Name = "listMeaningEn";
            this.listMeaningEn.Size = new System.Drawing.Size(238, 78);
            this.listMeaningEn.TabIndex = 22;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label7.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label7.Image = ((System.Drawing.Image)(resources.GetObject("label7.Image")));
            this.label7.Location = new System.Drawing.Point(300, 219);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 28);
            this.label7.TabIndex = 21;
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnReload
            // 
            this.btnReload.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.ForeColor = System.Drawing.Color.Transparent;
            this.btnReload.Image = ((System.Drawing.Image)(resources.GetObject("btnReload.Image")));
            this.btnReload.Location = new System.Drawing.Point(5, 15);
            this.btnReload.Margin = new System.Windows.Forms.Padding(2);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(41, 44);
            this.btnReload.TabIndex = 8;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReloadFile_Click);
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label6.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label6.Image = ((System.Drawing.Image)(resources.GetObject("label6.Image")));
            this.label6.Location = new System.Drawing.Point(300, 276);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 28);
            this.label6.TabIndex = 20;
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label5.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label5.Image = ((System.Drawing.Image)(resources.GetObject("label5.Image")));
            this.label5.Location = new System.Drawing.Point(6, 342);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 28);
            this.label5.TabIndex = 19;
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label4.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label4.Image = ((System.Drawing.Image)(resources.GetObject("label4.Image")));
            this.label4.Location = new System.Drawing.Point(294, 183);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 21);
            this.label4.TabIndex = 18;
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label3.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label3.Image = ((System.Drawing.Image)(resources.GetObject("label3.Image")));
            this.label3.Location = new System.Drawing.Point(300, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 28);
            this.label3.TabIndex = 17;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label2.Image = ((System.Drawing.Image)(resources.GetObject("label2.Image")));
            this.label2.Location = new System.Drawing.Point(6, 243);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(26, 28);
            this.label2.TabIndex = 16;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label1.Image = ((System.Drawing.Image)(resources.GetObject("label1.Image")));
            this.label1.Location = new System.Drawing.Point(6, 155);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(26, 28);
            this.label1.TabIndex = 15;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblType
            // 
            this.lblType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblType.Font = new System.Drawing.Font("B Nazanin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblType.Location = new System.Drawing.Point(201, 73);
            this.lblType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblType.Name = "lblType";
            this.lblType.Padding = new System.Windows.Forms.Padding(1);
            this.lblType.Size = new System.Drawing.Size(178, 28);
            this.lblType.TabIndex = 8;
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMeaningFa
            // 
            this.lblMeaningFa.AutoSize = true;
            this.lblMeaningFa.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblMeaningFa.Location = new System.Drawing.Point(44, 257);
            this.lblMeaningFa.Name = "lblMeaningFa";
            this.lblMeaningFa.Size = new System.Drawing.Size(0, 28);
            this.lblMeaningFa.TabIndex = 9;
            this.lblMeaningFa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPronunciation
            // 
            this.lblPronunciation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPronunciation.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblPronunciation.Font = new System.Drawing.Font("B Nazanin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblPronunciation.Image = ((System.Drawing.Image)(resources.GetObject("lblPronunciation.Image")));
            this.lblPronunciation.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPronunciation.Location = new System.Drawing.Point(189, 99);
            this.lblPronunciation.Name = "lblPronunciation";
            this.lblPronunciation.Padding = new System.Windows.Forms.Padding(1);
            this.lblPronunciation.Size = new System.Drawing.Size(203, 28);
            this.lblPronunciation.TabIndex = 8;
            this.lblPronunciation.Text = "     ";
            this.lblPronunciation.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWord
            // 
            this.lblWord.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWord.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblWord.Font = new System.Drawing.Font("B Nazanin", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblWord.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblWord.Location = new System.Drawing.Point(201, 18);
            this.lblWord.Name = "lblWord";
            this.lblWord.Padding = new System.Windows.Forms.Padding(1);
            this.lblWord.Size = new System.Drawing.Size(178, 44);
            this.lblWord.TabIndex = 7;
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnShowMeaning
            // 
            this.btnShowMeaning.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowMeaning.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowMeaning.ForeColor = System.Drawing.Color.Transparent;
            this.btnShowMeaning.Image = ((System.Drawing.Image)(resources.GetObject("btnShowMeaning.Image")));
            this.btnShowMeaning.Location = new System.Drawing.Point(254, 390);
            this.btnShowMeaning.Margin = new System.Windows.Forms.Padding(1);
            this.btnShowMeaning.Name = "btnShowMeaning";
            this.btnShowMeaning.Size = new System.Drawing.Size(60, 65);
            this.btnShowMeaning.TabIndex = 6;
            this.btnShowMeaning.UseVisualStyleBackColor = true;
            this.btnShowMeaning.Click += new System.EventHandler(this.btnShowMeaning_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.ForeColor = System.Drawing.Color.Transparent;
            this.btnPrevious.Image = ((System.Drawing.Image)(resources.GetObject("btnPrevious.Image")));
            this.btnPrevious.Location = new System.Drawing.Point(176, 398);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(45, 49);
            this.btnPrevious.TabIndex = 5;
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.Color.Transparent;
            this.btnNext.Image = ((System.Drawing.Image)(resources.GetObject("btnNext.Image")));
            this.btnNext.Location = new System.Drawing.Point(347, 398);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(45, 49);
            this.btnNext.TabIndex = 4;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // Separetor
            // 
            this.Separetor.BackColor = System.Drawing.Color.Gray;
            this.Separetor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Separetor.Location = new System.Drawing.Point(286, 155);
            this.Separetor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Separetor.Name = "Separetor";
            this.Separetor.Size = new System.Drawing.Size(3, 175);
            this.Separetor.TabIndex = 0;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(8, 483);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(609, 23);
            this.progressBar.TabIndex = 7;
            // 
            // FlashCardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(627, 510);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.grpCardDetails);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FlashCardForm";
            this.Text = "FlashCard";
            this.grpCardDetails.ResumeLayout(false);
            this.grpCardDetails.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpCardDetails;
        private System.Windows.Forms.Button btnShowMeaning;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblMeaningFa;
        private System.Windows.Forms.Label lblPronunciation;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Separetor;
        private Button btnReload;
        private Label label7;
        private ListBox listExample;
        private ListBox listMeaningFa;
        private ListBox listMeaningEn;
        private ListBox listOtherCases;
        private ListBox listOpposites;
        private ListBox listSynonyms;
    }
}

