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
    public partial class ucTotalActions : UserControl
    {
        public ucTotalActions()
        {
            InitializeComponent();
        }

        public ucTotalActions(int Transctions,int Deposits,int Paybills,int Withdraw)
        {
            InitializeComponent();


            lbTransactions.Text = Transctions.ToString();
            lbDeposit.Text = Deposits.ToString();
            lbPayBills.Text = Paybills.ToString();
            lbWithdraw.Text = Withdraw.ToString();
        }
    }
}
