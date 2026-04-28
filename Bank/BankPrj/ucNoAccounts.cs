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
    public partial class ucNoAccounts : UserControl
    {
       
        public ucNoAccounts(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        int _UserID;

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show(
                                "Are you sure you want to create a new account?",
                                "Confirm Account Creation",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            clsAccount Acc = new clsAccount();

            int num = int.Parse( clsAccount.GetLastAccountNumber().Substring(3));

            Acc.AccountNumber = $"ACC{num + 1}";
            Acc.UserID = _UserID;
            Acc.Balance = 0;
            Acc.CreatedDate = DateTime.Now;

            if(Acc.Save())
            {
                MessageBox.Show("Account created successfully\nAccount Number: " + Acc.AccountNumber);
                RefreshData();
            }

        }


        void RefreshData()
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.RefreshAllUserHaveAccountContrlos();
            }
        }

    }
}
