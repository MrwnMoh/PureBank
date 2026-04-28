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
    public partial class ucLongTransaction : UserControl
    {
        public ucLongTransaction()
        {
            InitializeComponent();
        }

        public ucLongTransaction(decimal amount, DateTime date, string trType,string note)
        {
            InitializeComponent();

            SetData(amount, date, trType,note);

        }

        void SetData(decimal amount, DateTime date, string trType,string note)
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

                lbAmount.Text = amount.ToString("N2");
            lbDate.Text = date.ToShortDateString();
            lbTime.Text = date.ToShortTimeString();
            lbTransactionType.Text = trType.ToString();
            lbNote.Text = note;
        }


        private void ucLongTransaction_Load(object sender, EventArgs e)
        {

        }
    }
}
