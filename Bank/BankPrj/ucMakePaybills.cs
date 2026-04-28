using BankBessnies;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankPrj
{
    public partial class ucMakePaybills : UserControl
    {
        public ucMakePaybills()
        {
            InitializeComponent();
        }

        public ucMakePaybills(clsAccount Acc)
        {
            InitializeComponent();

            _Account = Acc;
            SetBalnace(Acc.Balance, Acc.AccountNumber);

            cmbBiller.SelectedIndex = 0;
            Biller = cmbBiller.Text;
        }
        decimal Amount;
        clsAccount _Account;

        string Biller;

        void SetBalnace(decimal balance, string accountNumber)
        {
            panel1.Controls.Clear();

            ucSmallAccountBalance ucSmallAccountBalance = new ucSmallAccountBalance(balance, accountNumber);

            ucSmallAccountBalance.Location = new Point(6, 115);

            panel1.Controls.Add(ucSmallAccountBalance);
        }

        private void tbAmount_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == '.' && (sender as Guna2TextBox).Text.Contains("."))
            {
                e.Handled = true;
                return;
            }


            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void QuickAmountClick(object sender, EventArgs e)
        {
            Amount = decimal.Parse(((Guna2Button)sender).Tag.ToString());
            tbAmount.Text = Amount.ToString("N2");
        }

        private void btnConfirmPay_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbAmount.Text))
            {
                if (_Account.PayBills(Amount,Biller))
                {
                    grSuc.Visible = true;
                    lbSucCount.Text = $"Payment of {Amount} completed successfully";

                    btnConfirmDeposit.Enabled = false;
                    tbAmount.Enabled = false;

                    btn100.Enabled = false;
                    btn500.Enabled = false;
                    btn1000.Enabled = false;
                    btn5000.Enabled = false;
                    SetBalnace(_Account.Balance, _Account.AccountNumber);
                    RefreshData();

                }
                else
                {
                    MessageBox.Show($"Cannot withdraw {Amount.ToString("N2")}. Insufficient balance.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        void RefreshData()
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.RefreshAllUserHaveAccountContrlos();
            }
        }

        private void tbAmount_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(tbAmount.Text))
            {
                if (decimal.TryParse(tbAmount.Text, out decimal amount))
                {
                    Amount = amount;

                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.FindForm().Close();
        }

        private void tbAmount_Leave(object sender, EventArgs e)
        {
            tbAmount.Text = Amount.ToString("N2");

        }

        private void cmbBiller_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            Biller = cmbBiller.Text;

        }
    }
}
