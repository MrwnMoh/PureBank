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
    public partial class ucTotalDeposit : UserControl
    {
        public ucTotalDeposit()
        {
            InitializeComponent();
        }

        public ucTotalDeposit(int TotalDepostis)
        {
            InitializeComponent();
            
            lbCount.Text = TotalDepostis.ToString();

        }
    }
}
