using BankBessnies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankPrj
{
    public partial class ucUser : UserControl
    {
        public ucUser()
        {
            InitializeComponent();
        }

        int UserID;
        string ImagePath;
        string FirstName;
        string LastName;
        string Email;
        string Role;
        DateTime CreatedDate;
        string AccountNumber;

        public ucUser(DataRowView _row)
        {
            InitializeComponent();

            row = _row;
            SetData(row);

        }

        DataRowView row;

        void SetData(DataRowView row)
        {

            UserID = (int)row["UserID"];
            ImagePath = (string)row["ImagePath"];
            FirstName = (string)row["FirstName"];
            LastName = (string)row["LastName"];
            Email = (string)row["Email"];
            Role = (string)row["Role"];
            CreatedDate = (DateTime)row["CreatedDate"];
            AccountNumber = "None";
            if (row["AccountNumber"] == DBNull.Value)
            {
                AccountNumber = "None";
                btnCreateAccount.Enabled = true;
            }
            else
            {
                AccountNumber = (string)row["AccountNumber"];
            }


            lbUserID.Text   = UserID.ToString();
            pbUserPic.Load(ImagePath);
            //pbUserPic.Load(ImagePath);
            lbUserName.Text = FirstName + " " + LastName;
            lbRole.Text = Role;
            lbEmail.Text = Email;
            lbAccountNumber.Text = AccountNumber;
            lbCreatedDate.Text = CreatedDate.ToShortDateString();

            SetColors();

        }

        private void ucUser_MouseHover(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(235, 250, 251);
        }

        private void ucUser_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(251, 252, 253);
        }

        void SetColors()
        {
            if(lbRole.Text == "Customer")
            {
                pnlRole.FillColor = Color.FromArgb(233, 244, 255);
                lbRole.ForeColor = Color.FromArgb(137, 187, 245);
            }

            if (lbAccountNumber.Text == "None")
            {
                pnlAccNum.FillColor = Color.FromArgb(254, 220, 220);
                lbAccountNumber.ForeColor = Color.Red;
            }

        }

        private void ucUser_Click(object sender, EventArgs e)
        {


            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                string Phone = (string)row["Phone"];
             

                decimal Balacne = 0;
                if (row["Balance"] != DBNull.Value)
                {
                    Balacne = ((decimal)row["Balance"]);
                }

                frm.ucUsers.SetData(UserID,ImagePath,FirstName,LastName,Email,Role,CreatedDate.ToShortDateString(), ((DateTime)row["LastJoinDate"]).ToString(),AccountNumber, Balacne, Phone);
            }
        }

       
        private void ucUser_MouseDown(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.FromArgb(94, 101, 109);

        }

        private void ucUser_MouseUp(object sender, MouseEventArgs e)
        {
            this.BackColor = Color.FromArgb(251, 252, 253);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.ucUsers.DelteUser(UserID);
            }

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.ucUsers.CreateAccount(UserID);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.ucUsers.EditUser(UserID);
            }
        }
    }
}
