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
    public partial class ucSmallAccountBalance : UserControl
    {
        public ucSmallAccountBalance(decimal balance, string accountNumber)
        {
            InitializeComponent();
            _Balance = balance;
            _AccountNumber = accountNumber;
            SetBalance();
        }

        public ucSmallAccountBalance()
        {
            InitializeComponent();
            
        }
        decimal _Balance;
        string _AccountNumber;

        void SetBalance()
        {
            lbBalance.Text = "$" + _Balance.ToString("N2");
            lbaccountNumber.Text = "****" + _AccountNumber.ToString().Substring(0, Math.Min(4, _AccountNumber.Length));
        }

        private void ucSmallAccountBalance_Load(object sender, EventArgs e)
        {
        }
    }
}
