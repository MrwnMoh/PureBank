using BankDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BankBessnies
{
    public class clsUsers
    {



        public int UserId {get;set;}
        public string Username {get;set;}
        public string FirstName {get;set;}
        public string LastName {get;set;}
        public string Password {get;set;}
        public string Role {get;set;}
        public DateTime BirthDate {get;set;}
        public DateTime CreatedDate {get;set;}
        public DateTime LastjoinDate {get;set;}
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string ImagePath { get; set; }

        enum enMode
        {
            AddNew, Update
        }

        enMode Mode;


        clsUsers(int userId, string username, string firstName, string lastName, string password, string role, DateTime birthDate, DateTime createdDate, DateTime LastJoinDate, string address, string email, string phone, string gender, string imagePath)
        {
            UserId = userId;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
            Password = password;
            Role = role;
            BirthDate = birthDate;
            CreatedDate = createdDate;
            Address = address;
            Email = email;
            Phone = phone;
            Gender = gender;
            ImagePath = imagePath;

            Mode = enMode.Update;
        }

        public clsUsers()
        {
            UserId = -1;
            Username = "";
            FirstName = "";
            LastName = "";
            Password = "";
            Role = "";
            BirthDate = DateTime.Now;
            LastjoinDate = DateTime.Now;
            CreatedDate = DateTime.Now;
            Address = "";
            Email = "";
            Phone = "";
            Gender = "";
            ImagePath = "";

            Mode = enMode.AddNew;

        }

        public static clsUsers Find(string username, string password)
        {
            int userId = -1;
            string FirstName = "", LastName = "", Role = "", Address = "", Email = "", Phone = "";
            string Gender = "",imagePath = "";
            DateTime BirthDate = DateTime.Now , CreatedDate = DateTime.Now, LastJoinDate = DateTime.Now;


            if(clsUsersData.GetUserInfoByUsernamePassword(username,password,ref userId,ref FirstName,ref LastName,ref Role,ref BirthDate,ref CreatedDate,ref Address,
                                                          ref Email,ref Phone,ref Gender,ref imagePath,ref LastJoinDate))
            {
                return new clsUsers(userId,username,FirstName,LastName,password,Role,BirthDate,CreatedDate, LastJoinDate, Address,Email,Phone,Gender, imagePath);
            }
            return null;

        }

        public static clsUsers Find(int UserID)
        {
            string FirstName = "", LastName = "", Role = "", Address = "", Email = "", Phone = "";
            string Gender = "", imagePath = "", username= "", password = "";
            DateTime BirthDate = DateTime.Now, CreatedDate = DateTime.Now, LastJoinDate = DateTime.Now;


            if (clsUsersData.GetUserInfoByID(ref username,ref password, UserID, ref FirstName, ref LastName, ref Role, ref BirthDate, ref CreatedDate, ref Address,
                                                          ref Email, ref Phone, ref Gender, ref imagePath, ref LastJoinDate))
            {
                return new clsUsers(UserID, username, FirstName, LastName, password, Role, BirthDate, CreatedDate, LastJoinDate, Address, Email, Phone, Gender, imagePath);
            }
            return null;

        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    if (_UpdateUser())
                    {
                        return true;
                    }
                    return false;
            }
            return false;
        }


        bool _AddNewUser()
        {

            if(IsUserExists())
            {
                return false;
            }

            this.UserId = clsUsersData.AddNewUser(Username,Password,FirstName,LastName,Role,BirthDate,CreatedDate,LastjoinDate,Address,Email,Phone,Gender,ImagePath);


            return this.UserId != -1;

        }

        bool _UpdateUser()
        {
            return clsUsersData.UpdateUser(this.UserId,this.Username,this.Password, this.FirstName, LastName,this.Role,BirthDate,CreatedDate, LastjoinDate,Address, Email, Phone,Gender,  ImagePath);
        }

        bool IsUserExists()
        {
            return clsUsersData.IsUserExists(Username);
        }

        public static DataTable LoadAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }

        public static DataTable LoadAllUsersAndThereAccountData()
        {
            return clsUsersData.GetAllUsersAndThereAccountData();
        }

        public static bool DeleteUser(int userId)
        {
            clsAccount.DeleteAccountFromUserID(userId);
            return clsUsersData.DeleteUser(userId);
               
        }

    }
}
