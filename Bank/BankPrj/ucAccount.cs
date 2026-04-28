using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace BankPrj
{
    public partial class ucAccount : UserControl
    {
        public ucAccount()
        {
            InitializeComponent();
        }

        public ucAccount(DataRowView _row)
        {
            InitializeComponent();

            row = _row;
            SetData(row);

        }
        DataRowView row;

        int UserID;
        string ImagePath;
        string FirstName;
        string LastName;
        DateTime CreatedDate;
        string AccountNumber;
        Decimal Balance;
        int AccountID;

        void SetData(DataRowView row)
        {

            UserID = (int)row["UserID"];
            AccountID = (int)row["AccountID"];
            ImagePath = (string)row["ImagePath"];
            FirstName = (string)row["FirstName"];
            LastName = (string)row["LastName"];
            CreatedDate = (DateTime)row["CreatedDate"];
            AccountNumber = (string)row["AccountNumber"];
            Balance = (decimal)row["Balance"];



            lbUserID.Text = UserID.ToString();
            pbUserPic.Load(ImagePath);
            lbFullName.Text = FirstName + " " + LastName;
            lbAccountNumber.Text = AccountNumber;
            lbCreatedDate.Text = CreatedDate.ToShortDateString();
            lbAccountID.Text = AccountID.ToString();
            lbBalance.Text = Balance.ToString("N2");

        }

        private void ucUser_MouseHover(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(235, 250, 251);
        }

        private void ucUser_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(251, 252, 253);
        }

        private void ucAccount_Click(object sender, EventArgs e)
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                string Email = (string)row["Email"];
                int TotalTransactions = (int)row["TotalTransactions"];
                string Phone = (string)row["Phone"];

                frm.ucAccounts.SetAccData(UserID,ImagePath,FirstName,LastName,Email,Phone,CreatedDate.ToShortDateString(),AccountNumber,Balance,AccountID,TotalTransactions);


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

    }
}
