using BankPrj.Properties;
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
    public partial class ucTransaction : UserControl
    {
        public ucTransaction()
        {
            InitializeComponent();
        }

        public ucTransaction(decimal amount,DateTime date,string trType,frmBankMenu frm)
        {
            InitializeComponent();

            _frm = frm;

            SetData(amount, date, trType);
        }

        frmBankMenu _frm;

        void SetData(decimal amount,DateTime date,string trType)
        {
            if (trType == "Withdrawal")
            {
                lbPlusorMinus.Text = "-$";
                lbPlusorMinus.ForeColor = Color.Red;
                lbAmount.ForeColor = Color.Red;

                pbImage.Image = Resources.Withdrawl;

            }
            else if (trType == "PayBills")
            {
                lbPlusorMinus.Text = "-$";
                lbPlusorMinus.ForeColor = Color.FromArgb(107, 65, 207);
                lbAmount.ForeColor = Color.FromArgb(107, 65, 207);

                pbImage.Image = Resources.Paybils;
            }

            lbAmount.Text = amount.ToString();
            lbDate.Text = date.ToString();
            lbTransactionType.Text = trType.ToString();
        }

        private void ucTransaction_Load(object sender, EventArgs e)
        {
            

        }

        private void guna2GradientCircleButton1_Click(object sender, EventArgs e)
        {
            _frm.OpenTransactionsHistoryFromShortTransactions();
        }
    }
}
