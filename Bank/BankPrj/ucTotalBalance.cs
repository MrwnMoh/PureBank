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
    public partial class ucTotalBalance : UserControl
    {

        public ucTotalBalance()
        {
            InitializeComponent();
        }


        public ucTotalBalance(decimal balance,string accountNumber)
        {
            InitializeComponent();
            _Balance=balance;
            _AccountNumber=accountNumber;
        }

        decimal _Balance;
        string _AccountNumber;

        private void ucTotalBalance_Load(object sender, EventArgs e)
        {
            lbBalance.Text = "$" + _Balance.ToString("N2");
            lbaccountNumber.Text = "****" + _AccountNumber.ToString().Substring(0,Math.Min(4,_AccountNumber.Length));
        }
    }
}
