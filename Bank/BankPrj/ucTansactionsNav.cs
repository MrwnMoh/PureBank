using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Util;
using System.Windows.Forms;

namespace BankPrj
{
    public partial class ucAllAccountTransactionNav : UserControl
    {
        public ucAllAccountTransactionNav(DataTable dt)
        {
            InitializeComponent();

            dtTransactionsList = dt;

            lbTotalTransactions.Text = dt.Rows.Count.ToString() + " Transactions";

            ShowUserControls();

            

        }

        DataTable dtTransactionsList;

        UserControl ucAllTransactions;

        void SetUserControls()
        {
            ucAllTransactions = new ucLongAccountTransactions(dtTransactionsList);

            ucAllTransactions.Location = new Point(18, 98);

        }

        void ShowUserControls()
        {
            SetUserControls();

            panelContainer.Controls.Add(ucAllTransactions);

        }
    }
}
