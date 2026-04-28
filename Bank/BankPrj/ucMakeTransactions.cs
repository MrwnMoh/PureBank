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
    public partial class ucMakeTransactions : UserControl
    {
        public ucMakeTransactions()
        {
            InitializeComponent();
        }

        public ucMakeTransactions(clsAccount Acc)
        {
            InitializeComponent();

            Account = Acc;
            SetTotalBalacne();
        }

        UserControl ucBalance;

        clsAccount Account;

        void SetTotalBalacne()
        {
            ucBalance = clsNavigations.AccountBalance(Account.Balance, Account.AccountNumber);
            ucBalance.Location = new Point(35, 90);
            panelContainer.Controls.Add(ucBalance);

        }

        private void openDeposit(object sender, EventArgs e)
        {
            ucMakeDeposit uc = new ucMakeDeposit(Account);

            frmTransaction frmD = new frmTransaction(uc);

            frmD.ShowDialog();
        }

        private void openWhihdraw(object sender, EventArgs e)
        {
            ucMakeWithdraw uc = new ucMakeWithdraw(Account);

            frmTransaction frmD = new frmTransaction(uc);

            frmD.ShowDialog();
        }

        private void OpenPayBills(object sender, EventArgs e)
        {
            ucMakePaybills uc = new ucMakePaybills(Account);

            frmTransaction frmD = new frmTransaction(uc);

            frmD.ShowDialog();
        }
    }
}
