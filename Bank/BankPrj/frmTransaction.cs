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
    public partial class frmTransaction : Form
    {
        public frmTransaction(UserControl userControl)
        {
            InitializeComponent();

            _UserControl = userControl;

        }

        UserControl _UserControl;

        private void frmTransaction_Load(object sender, EventArgs e)
        {

            _UserControl.Location = new Point(0, 0);
            panel1.Controls.Add(_UserControl);

        }
    }
}
