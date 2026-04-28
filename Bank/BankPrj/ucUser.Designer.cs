namespace BankPrj
{
    partial class ucUser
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
            this.lbUserID = new System.Windows.Forms.Label();
            this.lbUserName = new System.Windows.Forms.Label();
            this.lbEmail = new System.Windows.Forms.Label();
            this.lbAccountNumber = new System.Windows.Forms.Label();
            this.lbCreatedDate = new System.Windows.Forms.Label();
            this.lbRole = new System.Windows.Forms.Label();
            this.pnlRole = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlAccNum = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDelete = new Guna.UI2.WinForms.Guna2GradientCircleButton();
            this.btnCreateAccount = new Guna.UI2.WinForms.Guna2GradientCircleButton();
            this.btnEdit = new Guna.UI2.WinForms.Guna2GradientCircleButton();
            this.pbUserPic = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.pnlRole.SuspendLayout();
            this.pnlAccNum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUserPic)).BeginInit();
            this.SuspendLayout();
            // 
            // lbUserID
            // 
            this.lbUserID.AutoSize = true;
            this.lbUserID.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUserID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbUserID.Location = new System.Drawing.Point(14, 34);
            this.lbUserID.Name = "lbUserID";
            this.lbUserID.Size = new System.Drawing.Size(36, 15);
            this.lbUserID.TabIndex = 0;
            this.lbUserID.Text = "1000";
            // 
            // lbUserName
            // 
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbUserName.Location = new System.Drawing.Point(124, 34);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(160, 15);
            this.lbUserName.TabIndex = 3;
            this.lbUserName.Text = "Marwan Marwan Marwa";
            // 
            // lbEmail
            // 
            this.lbEmail.AutoSize = true;
            this.lbEmail.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbEmail.Location = new System.Drawing.Point(301, 34);
            this.lbEmail.Name = "lbEmail";
            this.lbEmail.Size = new System.Drawing.Size(175, 15);
            this.lbEmail.TabIndex = 4;
            this.lbEmail.Text = "Marwangaggg@gmail.com";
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
            // lbCreatedDate
            // 
            this.lbCreatedDate.AutoSize = true;
            this.lbCreatedDate.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCreatedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(20)))), ((int)(((byte)(42)))));
            this.lbCreatedDate.Location = new System.Drawing.Point(677, 34);
            this.lbCreatedDate.Name = "lbCreatedDate";
            this.lbCreatedDate.Size = new System.Drawing.Size(72, 15);
            this.lbCreatedDate.TabIndex = 7;
            this.lbCreatedDate.Text = "10/10/1000";
            // 
            // lbRole
            // 
            this.lbRole.AutoSize = true;
            this.lbRole.BackColor = System.Drawing.Color.Transparent;
            this.lbRole.Font = new System.Drawing.Font("Helvetica Rounded", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(65)))), ((int)(((byte)(207)))));
            this.lbRole.Location = new System.Drawing.Point(6, 14);
            this.lbRole.Name = "lbRole";
            this.lbRole.Size = new System.Drawing.Size(83, 15);
            this.lbRole.TabIndex = 5;
            this.lbRole.Text = "customaree";
            // 
            // pnlRole
            // 
            this.pnlRole.BorderRadius = 20;
            this.pnlRole.Controls.Add(this.lbRole);
            this.pnlRole.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(214)))), ((int)(((byte)(251)))));
            this.pnlRole.Location = new System.Drawing.Point(482, 20);
            this.pnlRole.Name = "pnlRole";
            this.pnlRole.Size = new System.Drawing.Size(95, 42);
            this.pnlRole.TabIndex = 46;
            // 
            // pnlAccNum
            // 
            this.pnlAccNum.BorderRadius = 15;
            this.pnlAccNum.Controls.Add(this.lbAccountNumber);
            this.pnlAccNum.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(248)))), ((int)(((byte)(242)))));
            this.pnlAccNum.Location = new System.Drawing.Point(584, 24);
            this.pnlAccNum.Name = "pnlAccNum";
            this.pnlAccNum.Size = new System.Drawing.Size(81, 35);
            this.pnlAccNum.TabIndex = 47;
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
            this.btnDelete.Location = new System.Drawing.Point(852, 25);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnDelete.Size = new System.Drawing.Size(30, 30);
            this.btnDelete.TabIndex = 45;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnCreateAccount
            // 
            this.btnCreateAccount.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAccount.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCreateAccount.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateAccount.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCreateAccount.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCreateAccount.Enabled = false;
            this.btnCreateAccount.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(148)))), ((int)(((byte)(51)))));
            this.btnCreateAccount.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(186)))), ((int)(((byte)(64)))));
            this.btnCreateAccount.Font = new System.Drawing.Font("Helvetica Rounded", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateAccount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCreateAccount.Image = global::BankPrj.Properties.Resources.balance;
            this.btnCreateAccount.Location = new System.Drawing.Point(816, 25);
            this.btnCreateAccount.Name = "btnCreateAccount";
            this.btnCreateAccount.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnCreateAccount.Size = new System.Drawing.Size(30, 30);
            this.btnCreateAccount.TabIndex = 44;
            this.btnCreateAccount.Click += new System.EventHandler(this.btnCreateAccount_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEdit.DisabledState.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEdit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(127)))), ((int)(((byte)(255)))));
            this.btnEdit.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(205)))), ((int)(((byte)(255)))));
            this.btnEdit.Font = new System.Drawing.Font("Helvetica Rounded", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnEdit.Image = global::BankPrj.Properties.Resources.write;
            this.btnEdit.Location = new System.Drawing.Point(780, 25);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnEdit.Size = new System.Drawing.Size(30, 30);
            this.btnEdit.TabIndex = 43;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // pbUserPic
            // 
            this.pbUserPic.BackColor = System.Drawing.Color.Transparent;
            this.pbUserPic.FillColor = System.Drawing.Color.DarkGray;
            this.pbUserPic.ImageRotate = 0F;
            this.pbUserPic.Location = new System.Drawing.Point(55, 17);
            this.pbUserPic.Name = "pbUserPic";
            this.pbUserPic.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.pbUserPic.Size = new System.Drawing.Size(50, 50);
            this.pbUserPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbUserPic.TabIndex = 2;
            this.pbUserPic.TabStop = false;
            // 
            // ucUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(252)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnCreateAccount);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.lbCreatedDate);
            this.Controls.Add(this.lbEmail);
            this.Controls.Add(this.lbUserName);
            this.Controls.Add(this.pbUserPic);
            this.Controls.Add(this.lbUserID);
            this.Controls.Add(this.pnlRole);
            this.Controls.Add(this.pnlAccNum);
            this.Name = "ucUser";
            this.Size = new System.Drawing.Size(900, 79);
            this.Click += new System.EventHandler(this.ucUser_Click);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.ucUser_MouseDown);
            this.MouseLeave += new System.EventHandler(this.ucUser_MouseLeave);
            this.MouseHover += new System.EventHandler(this.ucUser_MouseHover);
            this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ucUser_MouseUp);
            this.pnlRole.ResumeLayout(false);
            this.pnlRole.PerformLayout();
            this.pnlAccNum.ResumeLayout(false);
            this.pnlAccNum.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbUserPic)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbUserID;
        private Guna.UI2.WinForms.Guna2CirclePictureBox pbUserPic;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label lbEmail;
        private System.Windows.Forms.Label lbAccountNumber;
        private System.Windows.Forms.Label lbCreatedDate;
        private Guna.UI2.WinForms.Guna2GradientCircleButton btnEdit;
        private Guna.UI2.WinForms.Guna2GradientCircleButton btnCreateAccount;
        private Guna.UI2.WinForms.Guna2GradientCircleButton btnDelete;
        private System.Windows.Forms.Label lbRole;
        private Guna.UI2.WinForms.Guna2Panel pnlRole;
        private Guna.UI2.WinForms.Guna2Panel pnlAccNum;
    }
}
