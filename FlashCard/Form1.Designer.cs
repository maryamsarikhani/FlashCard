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
            this.label7 = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.lblMeaningEn = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblOtherCases = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblExample = new System.Windows.Forms.Label();
            this.lblOpposites = new System.Windows.Forms.Label();
            this.lblSynonyms = new System.Windows.Forms.Label();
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
            this.grpCardDetails.Controls.Add(this.label7);
            this.grpCardDetails.Controls.Add(this.btnReload);
            this.grpCardDetails.Controls.Add(this.lblMeaningEn);
            this.grpCardDetails.Controls.Add(this.label6);
            this.grpCardDetails.Controls.Add(this.label5);
            this.grpCardDetails.Controls.Add(this.label4);
            this.grpCardDetails.Controls.Add(this.label3);
            this.grpCardDetails.Controls.Add(this.label2);
            this.grpCardDetails.Controls.Add(this.label1);
            this.grpCardDetails.Controls.Add(this.lblOtherCases);
            this.grpCardDetails.Controls.Add(this.lblType);
            this.grpCardDetails.Controls.Add(this.lblExample);
            this.grpCardDetails.Controls.Add(this.lblOpposites);
            this.grpCardDetails.Controls.Add(this.lblSynonyms);
            this.grpCardDetails.Controls.Add(this.lblMeaningFa);
            this.grpCardDetails.Controls.Add(this.lblPronunciation);
            this.grpCardDetails.Controls.Add(this.lblWord);
            this.grpCardDetails.Controls.Add(this.btnShowMeaning);
            this.grpCardDetails.Controls.Add(this.btnPrevious);
            this.grpCardDetails.Controls.Add(this.btnNext);
            this.grpCardDetails.Controls.Add(this.Separetor);
            this.grpCardDetails.Location = new System.Drawing.Point(11, 5);
            this.grpCardDetails.Margin = new System.Windows.Forms.Padding(4);
            this.grpCardDetails.Name = "grpCardDetails";
            this.grpCardDetails.Padding = new System.Windows.Forms.Padding(4);
            this.grpCardDetails.Size = new System.Drawing.Size(812, 581);
            this.grpCardDetails.TabIndex = 3;
            this.grpCardDetails.TabStop = false;
            this.grpCardDetails.Enter += new System.EventHandler(this.grpCardDetails_Enter);
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label7.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label7.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label7.Image = ((System.Drawing.Image)(resources.GetObject("label7.Image")));
            this.label7.Location = new System.Drawing.Point(400, 260);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 35);
            this.label7.TabIndex = 21;
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnReload
            // 
            this.btnReload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReload.ForeColor = System.Drawing.Color.Transparent;
            this.btnReload.Image = ((System.Drawing.Image)(resources.GetObject("btnReload.Image")));
            this.btnReload.Location = new System.Drawing.Point(7, 19);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(40, 40);
            this.btnReload.TabIndex = 8;
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReloadFile_Click);
            // 
            // lblMeaningEn
            // 
            this.lblMeaningEn.AutoSize = true;
            this.lblMeaningEn.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblMeaningEn.Location = new System.Drawing.Point(59, 203);
            this.lblMeaningEn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMeaningEn.Name = "lblMeaningEn";
            this.lblMeaningEn.Padding = new System.Windows.Forms.Padding(1);
            this.lblMeaningEn.Size = new System.Drawing.Size(2, 36);
            this.lblMeaningEn.TabIndex = 10;
            this.lblMeaningEn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.Font = new System.Drawing.Font("B Nazanin", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label6.ForeColor = System.Drawing.SystemColors.GrayText;
            this.label6.Image = ((System.Drawing.Image)(resources.GetObject("label6.Image")));
            this.label6.Location = new System.Drawing.Point(400, 317);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 35);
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
            this.label5.Location = new System.Drawing.Point(8, 402);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 35);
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
            this.label4.Location = new System.Drawing.Point(392, 225);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 26);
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
            this.label3.Location = new System.Drawing.Point(400, 203);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(35, 35);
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
            this.label2.Location = new System.Drawing.Point(8, 317);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 35);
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
            this.label1.Location = new System.Drawing.Point(8, 203);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 35);
            this.label1.TabIndex = 15;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblOtherCases
            // 
            this.lblOtherCases.AutoSize = true;
            this.lblOtherCases.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblOtherCases.Location = new System.Drawing.Point(439, 317);
            this.lblOtherCases.Name = "lblOtherCases";
            this.lblOtherCases.Size = new System.Drawing.Size(0, 34);
            this.lblOtherCases.TabIndex = 14;
            this.lblOtherCases.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblType
            // 
            this.lblType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblType.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lblType.Font = new System.Drawing.Font("B Nazanin", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblType.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblType.Location = new System.Drawing.Point(359, 86);
            this.lblType.Name = "lblType";
            this.lblType.Padding = new System.Windows.Forms.Padding(1);
            this.lblType.Size = new System.Drawing.Size(2, 34);
            this.lblType.TabIndex = 8;
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblExample
            // 
            this.lblExample.AutoSize = true;
            this.lblExample.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblExample.Location = new System.Drawing.Point(59, 402);
            this.lblExample.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExample.Name = "lblExample";
            this.lblExample.Size = new System.Drawing.Size(0, 34);
            this.lblExample.TabIndex = 13;
            this.lblExample.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOpposites
            // 
            this.lblOpposites.AutoSize = true;
            this.lblOpposites.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblOpposites.Location = new System.Drawing.Point(439, 260);
            this.lblOpposites.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblOpposites.Name = "lblOpposites";
            this.lblOpposites.Size = new System.Drawing.Size(0, 34);
            this.lblOpposites.TabIndex = 12;
            this.lblOpposites.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSynonyms
            // 
            this.lblSynonyms.AutoSize = true;
            this.lblSynonyms.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblSynonyms.Location = new System.Drawing.Point(439, 203);
            this.lblSynonyms.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSynonyms.Name = "lblSynonyms";
            this.lblSynonyms.Size = new System.Drawing.Size(0, 34);
            this.lblSynonyms.TabIndex = 11;
            this.lblSynonyms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMeaningFa
            // 
            this.lblMeaningFa.AutoSize = true;
            this.lblMeaningFa.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblMeaningFa.Location = new System.Drawing.Point(59, 316);
            this.lblMeaningFa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMeaningFa.Name = "lblMeaningFa";
            this.lblMeaningFa.Size = new System.Drawing.Size(0, 34);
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
            this.lblPronunciation.Location = new System.Drawing.Point(342, 118);
            this.lblPronunciation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPronunciation.Name = "lblPronunciation";
            this.lblPronunciation.Padding = new System.Windows.Forms.Padding(1);
            this.lblPronunciation.Size = new System.Drawing.Size(36, 34);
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
            this.lblWord.Location = new System.Drawing.Point(359, 19);
            this.lblWord.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblWord.Name = "lblWord";
            this.lblWord.Padding = new System.Windows.Forms.Padding(1);
            this.lblWord.Size = new System.Drawing.Size(2, 54);
            this.lblWord.TabIndex = 7;
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnShowMeaning
            // 
            this.btnShowMeaning.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowMeaning.ForeColor = System.Drawing.Color.Transparent;
            this.btnShowMeaning.Image = ((System.Drawing.Image)(resources.GetObject("btnShowMeaning.Image")));
            this.btnShowMeaning.Location = new System.Drawing.Point(339, 480);
            this.btnShowMeaning.Margin = new System.Windows.Forms.Padding(1);
            this.btnShowMeaning.Name = "btnShowMeaning";
            this.btnShowMeaning.Size = new System.Drawing.Size(80, 80);
            this.btnShowMeaning.TabIndex = 6;
            this.btnShowMeaning.UseVisualStyleBackColor = true;
            this.btnShowMeaning.Click += new System.EventHandler(this.btnShowMeaning_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.ForeColor = System.Drawing.Color.Transparent;
            this.btnPrevious.Image = ((System.Drawing.Image)(resources.GetObject("btnPrevious.Image")));
            this.btnPrevious.Location = new System.Drawing.Point(235, 490);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(60, 60);
            this.btnPrevious.TabIndex = 5;
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnNext
            // 
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.ForeColor = System.Drawing.Color.Transparent;
            this.btnNext.Image = ((System.Drawing.Image)(resources.GetObject("btnNext.Image")));
            this.btnNext.Location = new System.Drawing.Point(463, 490);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(60, 60);
            this.btnNext.TabIndex = 4;
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // Separetor
            // 
            this.Separetor.BackColor = System.Drawing.Color.Gray;
            this.Separetor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Separetor.Location = new System.Drawing.Point(375, 191);
            this.Separetor.Name = "Separetor";
            this.Separetor.Size = new System.Drawing.Size(3, 183);
            this.Separetor.TabIndex = 0;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(11, 594);
            this.progressBar.Margin = new System.Windows.Forms.Padding(4);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(812, 28);
            this.progressBar.TabIndex = 7;
            // 
            // FlashCardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(836, 628);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.grpCardDetails);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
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
        private System.Windows.Forms.Label lblSynonyms;
        private System.Windows.Forms.Label lblMeaningEn;
        private System.Windows.Forms.Label lblMeaningFa;
        private System.Windows.Forms.Label lblPronunciation;
        private System.Windows.Forms.Label lblWord;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblExample;
        private System.Windows.Forms.Label lblOpposites;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblOtherCases;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Separetor;
        private Button btnReload;
        private Label label7;
    }
}

