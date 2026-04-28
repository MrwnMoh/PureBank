using BankBessnies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankPrj
{
    public partial class ucDashboard : UserControl
    {

        public ucDashboard()
        {

        }

        public ucDashboard(decimal balance, DataTable dt,string AccountNumber, frmBankMenu frm, int totalDep, int totalWith)
        {
            InitializeComponent();

            BalanceAmount = balance;
            dtTransactionsList = dt;
            _AccountNumber = AccountNumber;
            _frm = frm;
            TotalDep = totalDep;
            TotalWith = totalWith;

            ShowUserControls();

        }

        decimal BalanceAmount;
        DataTable dtTransactionsList;
        string _AccountNumber;

        int TotalDep;
        int TotalWith;

        frmBankMenu _frm;
        UserControl ucBalance;
        UserControl ucTransactions;
        UserControl ucTotalTransactions;
        UserControl ucTotalDep;
        UserControl ucTotalWith;
        UserControl ucQuickAcions;

        void SetUserControls()
        {
            ucBalance = clsNavigations.AccountBalance(BalanceAmount, _AccountNumber);
            ucTransactions = clsNavigations.AccountTransactions(dtTransactionsList, _frm);
            ucTotalTransactions = new ucTotalTransactions(dtTransactionsList.Rows.Count);
            ucTotalDep = new ucTotalDeposit(TotalDep);
            ucTotalWith = new ucTotalWithdrawl(TotalWith);
            ucQuickAcions = new ucQuickActions();

            ucBalance.Location = new Point(35, 90);
            ucTransactions.Location = new Point(35, 301);

            ucTotalTransactions.Location = new Point(681, 301);
            ucTotalDep.Location = new Point(681, 436);
            ucTotalWith.Location = new Point(681, 571);
            ucQuickAcions.Location = new Point(683, 707);
        }

        void ShowUserControls()
        {
            SetUserControls();

            panelContainer.Controls.Add(ucBalance);

            panelContainer.Controls.Add(ucTransactions);

            panelContainer.Controls.Add(ucTotalTransactions);
            panelContainer.Controls.Add(ucTotalDep);
            panelContainer.Controls.Add(ucTotalWith);

            panelContainer.Controls.Add(ucQuickAcions);

        }

        private void ucDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
