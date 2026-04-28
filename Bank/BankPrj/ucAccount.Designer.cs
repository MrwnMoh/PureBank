namespace BankPrj
{
    partial class ucAccount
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
            this.btnDelete = new Guna.UI2.WinForms.Guna2GradientCircleButton();
            this.lbCreatedDate = new System.Windows.Forms.Label();
            this.lbBalance = new System.Windows.Forms.Label();
            this.lbFullName = new System.Windows.Forms.Label();
            this.pbUserPic = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lbUserID = new System.Windows.Forms.Label();
            this.pnlAccNum = new Guna.UI2.WinForms.Guna2Panel();
            this.lbAccountNumber = new System.Windows.Forms.Label();
            this.lbAccountID = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbUserPic)).BeginInit();
            this.pnlAccNum.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDelete.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDelete.Font = new System.Drawing.Font("Helvetica Rounded", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnDelete.Image = global::BankPrj.Properties.Resources.bin;
            this.btnDelete.Location = new System.Drawing.Point(854, 24);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnDelete.Size = new System.Drawing.Size(30, 30);
            this.btnDelete.TabIndex = 55;
            // 
            // lbCreatedDate
            // 
            this.lbCreatedDate.AutoSize = true;
            this.lbCreatedDate.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCreatedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbCreatedDate.Location = new System.Drawing.Point(765, 32);
            this.lbCreatedDate.Name = "lbCreatedDate";
            this.lbCreatedDate.Size = new System.Drawing.Size(72, 15);
            this.lbCreatedDate.TabIndex = 52;
            this.lbCreatedDate.Text = "10/10/1000";
            // 
            // lbBalance
            // 
            this.lbBalance.AutoSize = true;
            this.lbBalance.Font = new System.Drawing.Font("Helvetica Rounded", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBalance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(165)))), ((int)(((byte)(86)))));
            this.lbBalance.Location = new System.Drawing.Point(303, 27);
            this.lbBalance.Name = "lbBalance";
            this.lbBalance.Size = new System.Drawing.Size(203, 25);
            this.lbBalance.TabIndex = 51;
            this.lbBalance.Text = "100000000000000";
            // 
            // lbFullName
            // 
            this.lbFullName.AutoSize = true;
            this.lbFullName.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbFullName.Location = new System.Drawing.Point(126, 32);
            this.lbFullName.Name = "lbFullName";
            this.lbFullName.Size = new System.Drawing.Size(160, 15);
            this.lbFullName.TabIndex = 50;
            this.lbFullName.Text = "Marwan Marwan Marwa";
            // 
            // pbUserPic
            // 
            this.pbUserPic.BackColor = System.Drawing.Color.Transparent;
            this.pbUserPic.FillColor = System.Drawing.Color.DarkGray;
            this.pbUserPic.ImageRotate = 0F;
            this.pbUserPic.Location = new System.Drawing.Point(57, 14);
            this.pbUserPic.Name = "pbUserPic";
            this.pbUserPic.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pbUserPic.Size = new System.Drawing.Size(50, 50);
            this.pbUserPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbUserPic.TabIndex = 49;
            this.pbUserPic.TabStop = false;
            // 
            // lbUserID
            // 
            this.lbUserID.AutoSize = true;
            this.lbUserID.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUserID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbUserID.Location = new System.Drawing.Point(16, 32);
            this.lbUserID.Name = "lbUserID";
            this.lbUserID.Size = new System.Drawing.Size(36, 15);
            this.lbUserID.TabIndex = 48;
            this.lbUserID.Text = "1000";
            // 
            // pnlAccNum
            // 
            this.pnlAccNum.BorderRadius = 15;
            this.pnlAccNum.Controls.Add(this.lbAccountNumber);
            this.pnlAccNum.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlAccNum.Location = new System.Drawing.Point(574, 22);
            this.pnlAccNum.Name = "pnlAccNum";
            this.pnlAccNum.Size = new System.Drawing.Size(81, 35);
            this.pnlAccNum.TabIndex = 57;
            // 
            // lbAccountNumber
            // 
            this.lbAccountNumber.AutoSize = true;
            this.lbAccountNumber.BackColor = System.Drawing.Color.Transparent;
            this.lbAccountNumber.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAccountNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(165)))), ((int)(((byte)(86)))));
            this.lbAccountNumber.Location = new System.Drawing.Point(10, 10);
            this.lbAccountNumber.Name = "lbAccountNumber";
            this.lbAccountNumber.Size = new System.Drawing.Size(63, 15);
            this.lbAccountNumber.TabIndex = 6;
            this.lbAccountNumber.Text = "ACC1000";
            // 
            // lbAccountID
            // 
            this.lbAccountID.AutoSize = true;
            this.lbAccountID.Font = new System.Drawing.Font("Helvetica Rounded", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAccountID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbAccountID.Location = new System.Drawing.Point(684, 27);
            this.lbAccountID.Name = "lbAccountID";
            this.lbAccountID.Size = new System.Drawing.Size(60, 25);
            this.lbAccountID.TabIndex = 58;
            this.lbAccountID.Text = "1000";
            // 
            // ucAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lbAccountID);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lbCreatedDate);
            this.Controls.Add(this.lbBalance);
            this.Controls.Add(this.lbFullName);
            this.Controls.Add(this.pbUserPic);
            this.Controls.Add(this.lbUserID);
            this.Controls.Add(this.pnlAccNum);
            this.Name = "ucAccount";
            this.Size = new System.Drawing.Size(900, 79);
            this.Click += new System.EventHandler(this.ucAccount_Click);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucUser_MouseDown);
            this.MouseLeave += new System.EventHandler(this.ucUser_MouseLeave);
            this.MouseHover += new System.EventHandler(this.ucUser_MouseHover);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucUser_MouseUp);
            ((System.ComponentModel.ISupportInitialize)(this.pbUserPic)).EndInit();
            this.pnlAccNum.ResumeLayout(false);
            this.pnlAccNum.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientCircleButton btnDelete;
        private System.Windows.Forms.Label lbCreatedDate;
        private System.Windows.Forms.Label lbBalance;
        private System.Windows.Forms.Label lbFullName;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbUserPic;
        private System.Windows.Forms.Label lbUserID;
        private Guna.UI2.WinForms.Guna2Panel pnlAccNum;
        private System.Windows.Forms.Label lbAccountNumber;
        private System.Windows.Forms.Label lbAccountID;
    }
}
