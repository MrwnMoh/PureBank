using BankBessnies;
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
    public partial class frmLogin : Form
    {

        string Username = "";
        string Password = "";

        public frmLogin()
        {
            InitializeComponent();
        }

        clsUsers User;

        private void SignIN(object sender, EventArgs e)
        {
            User = clsUsers.Find(Username, Password);

            if(User != null)
            {
                string info = $"Username {User.Username} , Password {User.Password}" +
                             $"Fullname {User.FirstName} {User.LastName} UserId {User.UserId}";

                User.LastjoinDate = DateTime.Now;
                User.Save();
                OpenBankFrm();
            }
            else
            {
                MessageBox.Show("Invalid Usernameor Password");
            }
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {
            Username = tbUsername.Text;
        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {
            Password = tbPassword.Text;
        }

       
    
        void OpenBankFrm()
        {
            frmBankMenu frmBank = new frmBankMenu(User);
            frmBank.Show();
            this.Hide();
            ResetTextboxs();
        }

        void ResetTextboxs()
        {
            tbPassword.Text = tbPassword.Tag.ToString();
            tbUsername.Text = tbUsername.Tag.ToString();
        }

        ///------Desgins

        private void OnFocusEnterTbs(object sender, EventArgs e)
        {
            Guna2TextBox tb = (Guna2TextBox)sender;
            UserNamePassDeffTextEnterFoc(tb, tb.Tag.ToString());
        }

        private void OnFocusLeaveTbs(object sender, EventArgs e)
        {
            Guna2TextBox tb = (Guna2TextBox)sender;
            UserNamePassDeffTextLeavFoc(tb, tb.Tag.ToString());
        }



        ///-----Animations
        void UserNamePassDeffTextEnterFoc(Guna2TextBox tb, string text)
        {
            if (tb.Text == text)
            {
                tb.Text = "";
            }
        }

        void UserNamePassDeffTextLeavFoc(Guna2TextBox tb, string text)
        {
            if (tb.Text == "")
            {
                tb.Text = text;
            }
        }

        private void btnSignUP_Click(object sender, EventArgs e)
        {
            frmSignUP frm = new frmSignUP();
            frm.ShowDialog();
        }
    }
}
