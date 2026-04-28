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
    public partial class ucTotalUsers : UserControl
    {
        public ucTotalUsers()
        {
            InitializeComponent();
        }

        public ucTotalUsers(int _TotalUsers)
        {
            InitializeComponent();
            lbCount.Text = _TotalUsers.ToString();
        }

    }
}
