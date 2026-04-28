using Guna.UI2.WinForms;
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
    public partial class ucQuickActions : UserControl
    {
        public ucQuickActions()
        {
            InitializeComponent();
        }

        private void OpenTransactions(object sender, EventArgs e)
        {

            frmBankMenu Bfrm = this.FindForm() as frmBankMenu;
            if(Bfrm != null)
            {
                Bfrm.OpenTransactionsFromQuickActions(((Guna2CircleButton)sender).Tag.ToString());
            }

        }
    }
}
