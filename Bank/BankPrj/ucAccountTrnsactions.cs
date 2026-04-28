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
    public partial class ucAccountTrnsactions : UserControl
    {
        public ucAccountTrnsactions()
        {
            InitializeComponent();
        }


        public ucAccountTrnsactions(DataTable TransactionsList,frmBankMenu frm)
        {
            InitializeComponent();

            _frm = frm;
            dtViewList = TransactionsList.DefaultView;
            if (dtViewList?.Table != null && dtViewList.Table.Columns.Contains("TransactionDate"))
            {
                dtViewList.Sort = "TransactionDate DESC";
            }
            SetTransactions();
        }

        DataView dtViewList;

        frmBankMenu _frm;
        
        void SetTransactions()
        {
            if (dtViewList.Count == 0)
            {
                return;
            }
            flowLayoutPanel1.Controls.Clear();

            int Counter = 0;
            foreach (DataRowView row in dtViewList)
            {

                if (Counter >= 4)
                {
                    return;
                }

                decimal amount = Convert.ToDecimal(row["Amount"]);
                DateTime date = Convert.ToDateTime(row["TransactionDate"]);
                string type = row["TransactionType"].ToString();

                ucTransaction uc = new ucTransaction(amount, date, type,_frm);

                flowLayoutPanel1.Controls.Add(uc);
                Counter++;
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _frm.OpenTransactionsHistoryFromShortTransactions();

        }
    }
}
