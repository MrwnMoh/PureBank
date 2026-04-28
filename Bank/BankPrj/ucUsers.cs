using BankBessnies;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace BankPrj
{
    public partial class ucUsers : UserControl
    {
        public ucUsers()
        {
            InitializeComponent();
        }

        public ucUsers(int currentUserID)
        {
            InitializeComponent();

            CurrentUserID = currentUserID;
            SelectedUserID = CurrentUserID;
            Dtv = clsUsers.LoadAllUsersAndThereAccountData().DefaultView;
            cmbRolls.SelectedIndex = 0;
            cmbAccountFilter.SelectedIndex = 0;
            cmbSarchBy.SelectedIndex = 0;
            LoadData();
            AddSumarayPnls();
        }

        int CurrentUserID;
        int SelectedUserID;

        DataView Dtv;
        string RolsFilter;
        string AccountFilter;

        string SearchBy;

        ucTotalUsers ucToOfUsers;

        void LoadData()
        {

            List<string> RowFilters = new List<string>();

            if (!string.IsNullOrEmpty(RolsFilter))
            {
                RowFilters.Add($"Role = '{RolsFilter}'");
            }

            if (!string.IsNullOrEmpty(AccountFilter))
            {
                RowFilters.Add(AccountFilter);
            }

            if (!string.IsNullOrEmpty(tbSearch.Text))
            {
                if(cmbSarchBy.SelectedIndex == 4)
                {
                    if (int.TryParse(tbSearch.Text, out int Num))
                        RowFilters.Add($"{SearchBy} = {Num}");
                }
                else
                    RowFilters.Add($"{SearchBy} LIKE '%{tbSearch.Text}%'");
            }

            Dtv.RowFilter = string.Join(" And ", RowFilters);

            pnlUsers.Controls.Clear();
            if (Dtv.Count > 0)
            {
                foreach (DataRowView row in Dtv)
                {
                    int UserID = (int)row["UserID"];

                    ucUser uc = new ucUser(row);
                    pnlUsers.Controls.Add(uc);

                    if(UserID == SelectedUserID)
                    {
                        string ImagePath = (string)row["ImagePath"];
                        string FirstName = (string)row["FirstName"];
                        string LastName = (string)row["LastName"];
                        string Email = (string)row["Email"];
                        string Role = (string)row["Role"];
                        DateTime CreatedDate = (DateTime)row["CreatedDate"];
                        string AccountNumber = "None";
                        if (row["AccountNumber"] == DBNull.Value)
                        {
                            AccountNumber = "None";
                        }
                        else
                        {
                            AccountNumber = (string)row["AccountNumber"];
                        }

                        decimal Balacne = 0;
                        if (row["Balance"] != DBNull.Value)
                        {
                            Balacne = ((decimal)row["Balance"]);
                        }
                        SetUserData(UserID,ImagePath,FirstName,LastName,Email,Role, CreatedDate.ToShortDateString(), ((DateTime)row["LastJoinDate"]).ToString(),AccountNumber, Balacne, (string)row["Phone"]);
                    }
                    
                }
            }
            

        }

        void SetUserData(int UserID, string ImagePath, string FirstName, string LastName, string Email, string Role, string JoinedDate, string LastJoin, string AccountNumber, decimal Balance,string Phone)
        {
            SelectedUserID = UserID;
            lbUserID.Text = UserID.ToString();
            lbFullname.Text = FirstName + " " + LastName;
            lbEmail.Text = Email;
            lbRole.Text = Role;
            lbAccountNumber.Text = AccountNumber;

            lbJoinedDate.Text = JoinedDate;

            lbLastJoin.Text = LastJoin;


            pbUserPic.Load(ImagePath);


            if (Role == "Customer")
            {
                pnlRole.FillColor = Color.FromArgb(233, 244, 255);
                lbRole.ForeColor = Color.FromArgb(137, 187, 245);
            }
            else
            {
                pnlRole.FillColor = Color.FromArgb(223, 214, 251);
                lbRole.ForeColor = Color.FromArgb(107, 65, 207);
            }
            if (AccountNumber == "None")
            {
                pnlAccNum.FillColor = Color.FromArgb(254, 220, 220);
                lbAccountNumber.ForeColor = Color.Red;

                btnCreateAccount.Enabled = true;
            }
            else
            {
                pnlAccNum.FillColor = Color.FromArgb(220, 248, 242);
                lbAccountNumber.ForeColor = Color.FromArgb(34, 165, 86);
                
                btnCreateAccount.Enabled = false;

            }
                lbPhone.Text = Phone;
            lbBalance.Text = Balance.ToString();
           
        }

        private void cmbRolls_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbRolls.SelectedIndex == 0)
            {
                Dtv.RowFilter = "";
                RolsFilter = "";
            }
            else
            {
                RolsFilter = cmbRolls.SelectedItem.ToString();
            }

            LoadData();
        }

        private void cmbAccountFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAccountFilter.SelectedIndex == 0)
            {
                Dtv.RowFilter = "";
                AccountFilter = "";
            }
            else if (cmbAccountFilter.SelectedIndex == 1)
            {
                AccountFilter = "AccountNumber IS NOT NULL";
            }
            else
            {
                AccountFilter = "AccountNumber IS NULL";
            }
            LoadData();
        }

        private void cmbSarchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            SearchBy = cmbSarchBy.SelectedItem.ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        public void SetData(int UserID, string ImagePath, string FirstName, string LastName, string Email, string Role, string JoinedDate, string LastJoin, string AccountNumber,decimal Balance, string Phone)
        {
            SetUserData(UserID, ImagePath, FirstName, LastName, Email, Role, JoinedDate, LastJoin, AccountNumber, Balance, Phone);
        }

        void AddSumarayPnls()
        {
            panelContainer.Controls.Clear();    
            AddTotalUser();
            AddTotalAdmins();
        }

        void AddTotalUser()
        {
            ucToOfUsers = new ucTotalUsers(Dtv.Count);
            ucToOfUsers.Location = new Point(3, 16);

            panelContainer.Controls.Add(ucToOfUsers);
        }

        void AddTotalAdmins()
        {
            DataView AdminView = Dtv;
            AdminView.RowFilter = "Role = 'Admin'";

            ucTotalAdmins ucToOAdmins = new ucTotalAdmins(AdminView.Count);
            ucToOAdmins.Location = new Point(641, 16);

            panelContainer.Controls.Add(ucToOAdmins);
        }

        public void RefreshData()
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if (frm != null)
            {
                frm.RefreshAllUserHaveAccountContrlos();
            }
            //Dtv = clsUsers.LoadAllUsersAndThereAccountData().DefaultView;
            //LoadData();
            //AddSumarayPnls();
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frmAddEditUser = new frmAddEditUser(-1);
            frmAddEditUser.ShowDialog();
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            EditUser(SelectedUserID);
        }

        public void EditUser(int UserID)
        {
            frmAddEditUser frmAddEditUser = new frmAddEditUser(UserID);
            frmAddEditUser.ShowDialog();
        }

        private void btnDeleteUsers_Click(object sender, EventArgs e)
        {
            DelteUser(SelectedUserID);
        }

        public bool DelteUser(int Id)
        {
            if (Id == CurrentUserID)
            {
                MessageBox.Show(
                                "Action not allowed: You cannot delete your own account.",
                                "Access Denied",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Stop
                            );

                return false;
            }

            if (MessageBox.Show($"Are you sure you want to delete this user? {Id}", "Confirm Deletion",MessageBoxButtons.YesNo,MessageBoxIcon.Warning) == DialogResult.No)
            {
                return false;
            }
            else
            {
                if(clsUsers.DeleteUser(Id))
                {
                    MessageBox.Show("User has been deleted successfully.","Success",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    SelectedUserID = CurrentUserID;
                    RefreshData();

                    return true;
                }
                else
                {
                    MessageBox.Show(
                        "Failed to delete the user.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
            return false;

            
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            if(CreateAccount(SelectedUserID))
            {
                RefreshData();
            }
        }

        public bool CreateAccount(int Id)
        {
            if (MessageBox.Show(
                               $"Are you sure you want to create a new account for this user {Id}?",
                               "Confirm Account Creation",
                               MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return false;
            }

            if(clsAccount.IsUserHaveAccount(Id))
            {
                MessageBox.Show(
                    $"This user already has an account.\nAccount Number: {clsAccount.GetAccountNumberByUserID(Id)}",
                    "Account Already Exists",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            clsAccount Acc = new clsAccount();

            int num = int.Parse(clsAccount.GetLastAccountNumber().Substring(3));

            Acc.AccountNumber = $"ACC{num + 1}";
            Acc.UserID = Id;
            Acc.Balance = 0;
            Acc.CreatedDate = DateTime.Now;

            if (Acc.Save())
            {
                MessageBox.Show("Account created successfully\nAccount Number:" + Acc.AccountNumber);
                RefreshData();
            }

            return true;
        }

    }
}
