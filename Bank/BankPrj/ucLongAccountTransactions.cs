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
    public partial class ucLongAccountTransactions : UserControl
    {
        public ucLongAccountTransactions()
        {
            InitializeComponent();
        }

        public ucLongAccountTransactions(DataTable TransactionsList)
        {
            InitializeComponent();

            dtTransactionsList = TransactionsList.DefaultView;
            if (dtTransactionsList?.Table != null && dtTransactionsList.Table.Columns.Contains("TransactionDate"))
            {
                dtTransactionsList.Sort = "TransactionDate DESC";
            }

            SetTransactions();

        }

        DataView dtTransactionsList;

        void SetTransactions()
        {
            if (dtTransactionsList.Count == 0)
            {
                return;
            }
            flowLayoutPanel1.Controls.Clear();

            foreach (DataRowView row in dtTransactionsList)
            {

              
                decimal amount = Convert.ToDecimal(row["Amount"]);
                DateTime date = Convert.ToDateTime(row["TransactionDate"]);
                string type = row["TransactionType"].ToString();
                string Note = row["Note"].ToString();

                ucLongTransaction uc = new ucLongTransaction(amount, date, type, Note);

                flowLayoutPanel1.Controls.Add(uc);
            }

        }


        private void ucLongTransaction1_Load(object sender, EventArgs e)
        {

        }
    }
}
