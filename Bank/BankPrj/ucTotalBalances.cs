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
    public partial class ucTotalBalances : UserControl
    {
        public ucTotalBalances()
        {
            InitializeComponent();
        }

        public ucTotalBalances(decimal TotalBalances)
        {
            InitializeComponent();

            lbCount.Text = TotalBalances.ToString("N2");


        }

    }
}
