using BankBessnies;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankPrj
{
    public partial class frmBankMenu : Form
    {
        public frmBankMenu(clsUsers User)
        {
            InitializeComponent();
            _User = User;
        }

        clsUsers _User;
        clsAccount _Account = null;

        sbyte Role = 1;
                                           
        enum enNavigations {Users,Accounts, TransactionsHistory, Dashboard,Transactions, SignOut }
        enNavigations CurrentNav = enNavigations.Dashboard;


        struct NavgationsButtonColors
        {
            public Color ClikFillColor1;
            public Color ClikFillColor2;

            public Color FillColor1;
            public Color FillColor2;
        }
        NavgationsButtonColors stNavColors;

        Guna2GradientButton PrevBtn;
        Guna2GradientButton CurrentBtn;

        UserControl ucNoAccount;
        UserControl ucDashboard;
        UserControl ucTransactionsHistory;
        UserControl ucTransactions;
        public ucUsers ucUsers;
        public ucAccounts ucAccounts;




        private void frmBankMenu_Load(object sender, EventArgs e)
        {
            FillUserInfo();
            LoadAccountData();
            FillNavSt();
            FillUserControls();

            PrevBtn = btnDashboard;

            OpenDashboard();
        }

        void LoadAccountData()
        {
            _Account = clsAccount.GetAccountInfoById(_User.UserId);
            if (_Account == null)
                return;
        }

        void FillUserInfo()
        {
            lbFullName.Text = _User.FirstName + " " + _User.LastName;
            lbUsername.Text = _User.Username;
            lbRole.Text = _User.Role;

            CheckRole();
            CheckAdminNavigation();
            LoadImage();
        }

        void CheckRole()
        {
            if(_User.Role == "Admin")
            {
                Role = -1;
            }
            else
            {
                Role = 1;
            }
        }

        void CheckAdminNavigation()
        {
            if (Role != -1)
            {
                btnUsers.Visible = false;
                btnAccounts.Visible = false;
            }
        }

        void LoadImage()
        {
            if(_User.ImagePath != "")
                pbUserPic.Load(_User.ImagePath);
        }

        void FillNavSt()
        {
            stNavColors.ClikFillColor1 = Color.FromArgb(101, 160, 232);
            stNavColors.ClikFillColor2 = Color.FromArgb(57, 106, 143);


            stNavColors.FillColor1 = Color.FromArgb(95, 173, 233);
            stNavColors.FillColor2 = Color.FromArgb(101, 195, 232);
        }

        private void NavClick(object sender, EventArgs e)
        {
            NavColors(sender);


            //get current nav enum
            String Tag = ((Guna2GradientButton)sender).Tag.ToString();
            CurrentNav = (enNavigations)Enum.Parse(typeof(enNavigations), Tag);


            PreformeNavgations();
        }

        void NavColors(object sender)
        {
            //RestPrev Btn To deff Colors
            PrevBtn.FillColor = stNavColors.FillColor1;
            PrevBtn.FillColor2 = stNavColors.FillColor2;

            //Make the new btn with click color
            CurrentBtn = sender as Guna2GradientButton;
            CurrentBtn.FillColor = stNavColors.ClikFillColor1;
            CurrentBtn.FillColor2 = stNavColors.ClikFillColor2;

            //get prev
            PrevBtn = CurrentBtn;
        }

        void PreformeNavgations()
        {

            switch (CurrentNav)
            {
                case enNavigations.Users:
                    OpenUsers();
                    break;

                case enNavigations.Accounts:
                    OpenAccounts();
                    break;

                case enNavigations.TransactionsHistory:
                    OpenTransactionsHistory();
                    break;

                case enNavigations.Dashboard:
                    OpenDashboard();
                    break;

                case enNavigations.Transactions:
                    OpenTransactions();
                    break;

                case enNavigations.SignOut:
                    SignOut();
                    break;

            }


        }

        void SignOut()
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                Form frm = Application.OpenForms["frmLogin"];
                
                if(frm != null)
                {
                    frm.Show();
                    this.Close();
                }

            }
        }

        void OpenDashboard()
        {
            if(_Account != null)
            {
                ShowControl(ucDashboard);
            }
            else
            {
                openNoAccounts();
            }
        }

        void OpenUsers()
        {
            ShowControl(ucUsers);
        }

        void OpenAccounts()
        {
            ShowControl(ucAccounts);
        }


        void OpenTransactionsHistory()
        {
            if (_Account !=  null)
            {
                ShowControl(ucTransactionsHistory);
            }
            else
            {
                openNoAccounts();
            }
        }

        public void OpenTransactionsHistoryFromShortTransactions()
        {
            NavColors(btnTransactionsHistory);

            CurrentNav = enNavigations.TransactionsHistory;

            OpenTransactionsHistory();
        }

        void openNoAccounts()
        {
            panelContainer.Controls.Clear();
            ShowControl(ucNoAccount);
        }

        void OpenTransactions()
        {
            if (_Account != null)
            {
                ShowControl(ucTransactions);
            }
            else
            {
                openNoAccounts();
            }
        }

        public void OpenTransactionsFromQuickActions(string Select)
        {
            NavColors(btnTransactions);

            CurrentNav = enNavigations.Transactions;

            OpenTransactions();


            switch(Select)
            {
                case "Deposit":
                    ucMakeDeposit uc = new ucMakeDeposit(_Account);
                    OpenQuickActionFrm(uc);
                    break;
                case "Withdraw":
                    ucMakeWithdraw ucw = new ucMakeWithdraw(_Account);
                    OpenQuickActionFrm(ucw);
                    break;

                case "PayBills":
                    ucMakePaybills ucp = new ucMakePaybills(_Account);
                    OpenQuickActionFrm(ucp);
                    break;
            }

        }

        void OpenQuickActionFrm(UserControl uc)
        {
            frmTransaction frmD = new frmTransaction(uc);
            frmD.ShowDialog();
        }

        private void ShowControl(UserControl control)
        {
            panelContainer.Controls.Clear();
            //control.Dock = DockStyle.Fill;
            panelContainer.Controls.Add(control);
        }

        

        public void RefreshAllUserHaveAccountContrlos(bool FromUserEdits = false)
        {
            _User = clsUsers.Find(_User.UserId);
            if(_User.Role != "Admin" && FromUserEdits)
            {
                NavColors(btnDashboard);

                CurrentNav = enNavigations.Dashboard;
                OpenDashboard();
            }
            FillUserInfo();
            CheckAdminNavigation();
            LoadAccountData();
            FillUserControls();
            PreformeNavgations();
        }
            
        void FillUserControls()
        {
           ucNoAccount = clsNavigations.noAccounts(_User.UserId);
           ucUsers = new ucUsers(_User.UserId);
            if (_Account != null)
            {
                ucDashboard = clsNavigations.Dashboard(_Account.Balance, clsTransactions.TransactionsList(_Account.AccountID),_Account.AccountNumber,this,clsTransactions.GetTotalOf(_Account.AccountID,"Deposit"), clsTransactions.GetTotalOf(_Account.AccountID, "Withdrawal"));
                ucTransactionsHistory = clsNavigations.Transactions(clsTransactions.TransactionsList(_Account.AccountID));
                ucTransactions = new ucMakeTransactions(_Account);
                ucAccounts = new ucAccounts(_Account.AccountID);

            }
            else
            {
                ucAccounts = new ucAccounts(-1);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            frmAddEditUser frmAddEditUser = new frmAddEditUser(_User.UserId,true);
            frmAddEditUser.ShowDialog();
        }
    }
}
