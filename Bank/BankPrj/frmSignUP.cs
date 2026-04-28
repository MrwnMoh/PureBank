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
    public partial class frmSignUP : Form
    {
        public frmSignUP()
        {
            InitializeComponent();
        }

        string FirstName = "";
        string LastName = "";
        string UserName = "";
        string Password = "";
        string Address = "";
        string Email = "";
        string Phone = "";
        string Gender = "Male";
        string Role = "Customer";
        DateTime BirthDate = DateTime.Now;

        int UserId = -1;



        private void frmSignUP_Load(object sender, EventArgs e)
        {
            cmbGender.SelectedIndex = 0;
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

        private void TextBoxsTextEnterFoc(object sender, EventArgs e)
        {
            Guna2TextBox tb = (Guna2TextBox)sender;
            UserNamePassDeffTextEnterFoc(tb, tb.Tag.ToString());
        }

        private void TextBoxsTextLeaveFoc(object sender, EventArgs e)
        {
            Guna2TextBox tb = (Guna2TextBox)sender;
            UserNamePassDeffTextLeavFoc(tb, tb.Tag.ToString());
        }





        bool CreateNewUser()
        {

            clsUsers User = new clsUsers();

            User.Username = UserName;
            User.Password = Password;
            User.FirstName = FirstName;
            User.LastName = LastName;
            User.Email = Email;
            User.Address = Address;
            User.Phone = Phone;
            User.Gender = Gender;
            User.Role = Role;
            User.BirthDate = BirthDate;
            User.CreatedDate = DateTime.Now;
            User.LastjoinDate = DateTime.Now;
            User.ImagePath = @"D:\Assets\Edit\Pngs\ProgramesAssits\BankAssits\PureBank.png";


            if(User.Save())
            {
                UserId = User.UserId;
                return true;
            }

            return false;
        }

        private void Register(object sender, EventArgs e)
        {
            if(CheckInfoIsNotEmpty())
            {
                if(CheckAgeIsAbove18())
                {
                    if(CreateNewUser())
                    {
                        MessageBox.Show($"Your account has been created successfully With This Id {UserId}. Please log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("User creation failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("You must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        bool CheckInfoIsNotEmpty()
        {
            if(string.IsNullOrEmpty(FirstName) || string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(Address) ||
                string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Phone) || string.IsNullOrEmpty(Gender))
            {
                return false;
            }
            return true;
        }


        bool CheckAgeIsAbove18()
        {
            return BirthDate <= DateTime.Today.AddYears(-18);
        }


        ///------Apply Values

        private void tbFirstName_TextChanged(object sender, EventArgs e)
        {
            if (tbFirstName.Text != tbFirstName.Tag.ToString())
                FirstName = tbFirstName.Text;
        }

        private void tbLastname_TextChanged(object sender, EventArgs e)
        {
            if (tbLastname.Text != tbLastname.Tag.ToString())
                LastName = tbLastname.Text;
        }

        private void tbUsername_TextChanged(object sender, EventArgs e)
        {
            if (tbUsername.Text != tbUsername.Tag.ToString())
                UserName = tbUsername.Text;
        }

        private void tbPassword_TextChanged(object sender, EventArgs e)
        {
            if (tbPassword.Text != tbPassword.Tag.ToString())
                Password = tbPassword.Text;
        }

        private void tbEmail_TextChanged(object sender, EventArgs e)
        {
            if (tbEmail.Text != tbEmail.Tag.ToString())
                Email = tbEmail.Text;
        }

        private void tbPhone_TextChanged(object sender, EventArgs e)
        {
            if (tbPhone.Text != tbPhone.Tag.ToString())
                Phone = tbPhone.Text;
        }

        private void tbAddress_TextChanged(object sender, EventArgs e)
        {
            if (tbAddress.Text != tbAddress.Tag.ToString())
                Address = tbAddress.Text;
        }

        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
                BirthDate = (DateTime)dtpBirthDate.Value;
        }

        private void cmbGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbGender.SelectedIndex == 0)
            {
                Gender = "M";
            }
            else
                Gender = "F";

        }

        
    }
}
