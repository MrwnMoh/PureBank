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
    public partial class ucAccounts : UserControl
    {
        public ucAccounts(int AccID)
        {
            InitializeComponent();

            _CurrentAcc = AccID;
            Dtv = clsAccount.LoadAllAccountsDataForAdmin().DefaultView;

            cmbSarchBy.SelectedIndex = 0;

            LoadData();
            AddSumarayPnls();
        }

        int _CurrentAcc;
        int SelectedAcc;

        int CurrentUserID;
        DataView Dtv;
        string SearchBy;

        ucAccount _ucAccount;

        void LoadData()
        {

            List<string> RowFilters = new List<string>();

            

            if (!string.IsNullOrEmpty(tbSearch.Text))
            {
                if (cmbSarchBy.SelectedIndex == 2 || cmbSarchBy.SelectedIndex == 3)
                {
                    if (int.TryParse(tbSearch.Text, out int Num))
                        RowFilters.Add($"{SearchBy} = {Num}");
                }
                else
                    RowFilters.Add($"{SearchBy} LIKE '%{tbSearch.Text}%'");
            }

            Dtv.RowFilter = string.Join(" And ", RowFilters);

            pnlAccounts.Controls.Clear();
            if (Dtv.Count > 0)
            {
                foreach (DataRowView row in Dtv)
                {
                    int AccID = (int)row["AccountID"];

                    ucAccount uc = new ucAccount(row);
                    pnlAccounts.Controls.Add(uc);

                    if (AccID == _CurrentAcc)
                    {
                        int UserID = (int)row["UserID"];
                        CurrentUserID = UserID;
                        string ImagePath = (string)row["ImagePath"];
                        string FirstName = (string)row["FirstName"];
                        string LastName = (string)row["LastName"];
                        string Email = (string)row["Email"];
                        DateTime CreatedDate = (DateTime)row["CreatedDate"];
                        string AccountNumber = "None";
                        AccountNumber = (string)row["AccountNumber"];
                        decimal Balacne = 0;
                        if (row["Balance"] != DBNull.Value)
                        {
                            Balacne = ((decimal)row["Balance"]);
                        }
                        string Phone = (string)row["Phone"];

                        int AccountID = (int)row["AccountID"];
                        int TotalTrans = (int)row["TotalTransactions"];


                        SetAccData(UserID, ImagePath, FirstName, LastName, Email, Phone, CreatedDate.ToShortDateString(), AccountNumber, Balacne,AccountID,TotalTrans );
                    }

                }
            }


        }

        public void SetAccData(int UserID, string ImagePath, string FirstName, string LastName, string Email, string Phone, string JoinedDate,string AccountNumber, decimal Balance, int AccoutID,int TotalTransactions)
        {
            SelectedAcc = AccoutID;

            lbUserID.Text = UserID.ToString();
            lbFullname.Text = FirstName + " " + LastName;
            lbAccountNumber.Text = AccountNumber;

            pbUserPic.Load(ImagePath);


            lbEmail.Text = Email;
            lbPhone.Text = Phone;
            lbAccID.Text = AccoutID.ToString();

            lbJoinedDate.Text = JoinedDate;

            lbBalance.Text = Balance.ToString();

            lbTotalTransactions.Text = TotalTransactions.ToString();

            CurrentUserID = UserID;
        }

        public void RefreshData()
        {
            Dtv = clsAccount.LoadAllAccountsDataForAdmin().DefaultView;
            LoadData();
            AddSumarayPnls();
        }

        void AddTotalBaalances()
        {
            ucTotalBalances uc = new ucTotalBalances(clsAccount.GetTotalBalances());
            uc.Location = new Point(7,15);
            panelContainer.Controls.Add( uc );
        }

        void AddTotalActions()
        {
            int Deposit = clsTransactions.GetTotalOfAll("Deposit");
            int With = clsTransactions.GetTotalOfAll("Withdrawal");
            int Pay = clsTransactions.GetTotalOfAll("PayBills");
            int Total = Deposit + With + Pay;
            ucTotalActions uc = new ucTotalActions(Total,Deposit,With,Pay);
            uc.Location = new Point(539, 15);
            panelContainer.Controls.Add(uc);
        }

        void AddSumarayPnls()
        {
            panelContainer.Controls.Clear();
            AddTotalBaalances();
            AddTotalActions();
        }

        private void cmbSarchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchBy = cmbSarchBy.SelectedItem.ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            DeleteAccount(SelectedAcc,CurrentUserID);
        }

        public bool DeleteAccount(int AccID,int User)
        {
            if (MessageBox.Show($"Are you sure you want to delete this Account? {AccID}", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return false;
            }
            else
            {
                if (clsAccount.DeleteAccountFromUserID(User))
                {
                    MessageBox.Show("Account has been deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    SelectedAcc = _CurrentAcc;
                    //RefreshData();
                    var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
                    if (frm != null)
                    {
                        frm.RefreshAllUserHaveAccountContrlos();
                    }


                    return true;
                }
                else
                {
                    MessageBox.Show(
                        "Failed to delete the Account.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            return false;
        }
    }
}
