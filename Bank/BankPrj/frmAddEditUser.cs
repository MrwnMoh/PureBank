using BankBessnies;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace BankPrj
{
    public partial class frmAddEditUser : Form
    {
        public frmAddEditUser(int _UserID,bool OutSide = false)
        {
            InitializeComponent();

            if(OutSide)
            {
                lbROle.Visible = false;
                cmbRole.Visible = false;
            }

            cmbGender.SelectedIndex = 0;
            cmbRole.SelectedIndex = 0;
            CheckID(_UserID);
        }

        clsUsers User;

        string ImagePath = @"D:\Assets\Edit\Pngs\ProgramesAssits\BankAssits\PureBank.png";


        void CheckID(int UserID)
        {
            if(UserID == -1)
            {
                User = new clsUsers();
                return;
            }


            User = clsUsers.Find(UserID);


            if (User == null)
            {
                MessageBox.Show($"This form wiil be closed because No User  With ID {UserID}");
                this.Close();
                return;
            }

            btnSave.Text = "Save";
            lpCaption.Text = "Edit User ID : " + User.UserId;


            tbFirstName.Text = User.FirstName;
            tbLastname.Text = User.LastName;
            tbUsername.Text = User.Username;
            tbPassword.Text = User.Password;
            tbAddress.Text = User.Address;
            tbEmail.Text = User.Email;
            tbPhone.Text = User.Phone;

            cmbGender.SelectedIndex = User.Gender == "M" ? 0 : 1;
            cmbRole.SelectedIndex = User.Role == "Admin" ? 1 : 0;

            dtpBirthDate.Value = User.BirthDate;

            if (User.ImagePath != @"D:\Assets\Edit\Pngs\ProgramesAssits\BankAssits\PureBank.png")
            {
                SetImage(User.ImagePath);
            }

        }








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

        void SetImage(string Path)
        {
            pbUserPic.Load(Path);
            ImagePath = Path;
            llRemove.Visible = true;
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "png (*.png)|*.png|jpg (*.jpg)|*.jpg";

            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SetImage(openFileDialog1.FileName);
            }

        }

        private void llRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ImagePath = @"D:\Assets\Edit\Pngs\ProgramesAssits\BankAssits\PureBank.png";
            pbUserPic.Load(ImagePath);
            llRemove.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (CheckInfoIsNotEmpty())
            {
                if (CheckAgeIsAbove18())
                {
                    if (CreateEditUser())
                    {
                        MessageBox.Show($"User has been Save successfully With This Id {User.UserId}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        SetEit();
                        LoadNewData();
                    }
                    else
                    {
                        MessageBox.Show("User creation failed. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("User must be at least 18 years old.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please fill in all required fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        void SetEit()
        {
            btnSave.Text = "Save";
            lpCaption.Text = "Edit User ID : " + User.UserId;
        }

        void LoadNewData()
        {
            var frm = Application.OpenForms["frmBankMenu"] as frmBankMenu;
            if(frm != null )
            {
                frm.RefreshAllUserHaveAccountContrlos(true);
            }
        }

        bool CreateEditUser()
        {

            User.Username = tbUsername.Text;
            User.Password = tbPassword.Text;
            User.FirstName = tbFirstName.Text;
            User.LastName = tbLastname.Text;
            User.Email = tbEmail.Text;
            User.Address = tbAddress.Text;
            User.Phone = tbPhone.Text;
            User.Gender = cmbGender.SelectedIndex == 0 ? "M" : "F";
            User.Role = cmbRole.SelectedIndex == 0 ? "Customer" : "Admin";
            User.BirthDate = dtpBirthDate.Value;
            User.CreatedDate = DateTime.Now;
            User.LastjoinDate = DateTime.Now;
            User.ImagePath = ImagePath;

            if (User.Save())
            {
                return true;
            }

            return false;
        }


        bool CheckInfoIsNotEmpty()
        {
            if (string.IsNullOrEmpty(tbFirstName.Text) || string.IsNullOrEmpty(tbLastname.Text) || string.IsNullOrEmpty(tbUsername.Text) || string.IsNullOrEmpty(tbPassword.Text) || string.IsNullOrEmpty(tbAddress.Text) ||
                string.IsNullOrEmpty(tbEmail.Text) || string.IsNullOrEmpty(tbPhone.Text))
            {
                return false;
            }
            return true;
        }


        bool CheckAgeIsAbove18()
        {
            return dtpBirthDate.Value <= DateTime.Today.AddYears(-18);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
