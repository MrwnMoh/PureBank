namespace BankPrj
{
    partial class ucLongTransaction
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbAmount = new System.Windows.Forms.Label();
            this.lbPlusorMinus = new System.Windows.Forms.Label();
            this.lbTransactionType = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbTime = new System.Windows.Forms.Label();
            this.pbImage = new System.Windows.Forms.PictureBox();
            this.lbNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lbAmount
            // 
            this.lbAmount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.lbAmount.AutoSize = true;
            this.lbAmount.Font = new System.Drawing.Font("Helvetica Rounded", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmount.ForeColor = System.Drawing.Color.Green;
            this.lbAmount.Location = new System.Drawing.Point(889, 55);
            this.lbAmount.Name = "lbAmount";
            this.lbAmount.Size = new System.Drawing.Size(123, 34);
            this.lbAmount.TabIndex = 16;
            this.lbAmount.Text = "000000";
            // 
            // lbPlusorMinus
            // 
            this.lbPlusorMinus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.lbPlusorMinus.AutoSize = true;
            this.lbPlusorMinus.Font = new System.Drawing.Font("Helvetica Rounded", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPlusorMinus.ForeColor = System.Drawing.Color.Green;
            this.lbPlusorMinus.Location = new System.Drawing.Point(843, 55);
            this.lbPlusorMinus.Name = "lbPlusorMinus";
            this.lbPlusorMinus.Size = new System.Drawing.Size(50, 34);
            this.lbPlusorMinus.TabIndex = 15;
            this.lbPlusorMinus.Text = "+$";
            // 
            // lbTransactionType
            // 
            this.lbTransactionType.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbTransactionType.AutoSize = true;
            this.lbTransactionType.Font = new System.Drawing.Font("Helvetica Rounded", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTransactionType.ForeColor = System.Drawing.Color.Black;
            this.lbTransactionType.Location = new System.Drawing.Point(248, 55);
            this.lbTransactionType.Name = "lbTransactionType";
            this.lbTransactionType.Size = new System.Drawing.Size(170, 22);
            this.lbTransactionType.TabIndex = 13;
            this.lbTransactionType.Text = "TransactionType";
            // 
            // lbDate
            // 
            this.lbDate.AutoSize = true;
            this.lbDate.Font = new System.Drawing.Font("Helvetica Rounded", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbDate.ForeColor = System.Drawing.Color.Black;
            this.lbDate.Location = new System.Drawing.Point(29, 32);
            this.lbDate.Name = "lbDate";
            this.lbDate.Size = new System.Drawing.Size(118, 22);
            this.lbDate.TabIndex = 12;
            this.lbDate.Text = "00 00 0000";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Helvetica Rounded", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.label1.Location = new System.Drawing.Point(27, 97);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(966, 32);
            this.label1.TabIndex = 17;
            this.label1.Text = "____________________________________________________________________";
            // 
            // lbTime
            // 
            this.lbTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbTime.AutoSize = true;
            this.lbTime.Font = new System.Drawing.Font("Helvetica Rounded", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbTime.Location = new System.Drawing.Point(29, 70);
            this.lbTime.Name = "lbTime";
            this.lbTime.Size = new System.Drawing.Size(130, 22);
            this.lbTime.TabIndex = 20;
            this.lbTime.Text = "00:00:00 am";
            // 
            // pbImage
            // 
            this.pbImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.pbImage.Image = global::BankPrj.Properties.Resources.DepositIcone;
            this.pbImage.Location = new System.Drawing.Point(180, 32);
            this.pbImage.Name = "pbImage";
            this.pbImage.Size = new System.Drawing.Size(62, 60);
            this.pbImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbImage.TabIndex = 14;
            this.pbImage.TabStop = false;
            // 
            // lbNote
            // 
            this.lbNote.Font = new System.Drawing.Font("Helvetica Rounded", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNote.ForeColor = System.Drawing.Color.Black;
            this.lbNote.Location = new System.Drawing.Point(424, 55);
            this.lbNote.Name = "lbNote";
            this.lbNote.Size = new System.Drawing.Size(380, 59);
            this.lbNote.TabIndex = 21;
            this.lbNote.Text = "Note";
            // 
            // ucLongTransaction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.lbNote);
            this.Controls.Add(this.lbTime);
            this.Controls.Add(this.lbAmount);
            this.Controls.Add(this.lbPlusorMinus);
            this.Controls.Add(this.pbImage);
            this.Controls.Add(this.lbTransactionType);
            this.Controls.Add(this.lbDate);
            this.Controls.Add(this.label1);
            this.Name = "ucLongTransaction";
            this.Size = new System.Drawing.Size(1277, 139);
            this.Load += new System.EventHandler(this.ucLongTransaction_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbAmount;
        private System.Windows.Forms.Label lbPlusorMinus;
        private System.Windows.Forms.PictureBox pbImage;
        private System.Windows.Forms.Label lbTransactionType;
        private System.Windows.Forms.Label lbDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbTime;
        private System.Windows.Forms.Label lbNote;
    }
}
