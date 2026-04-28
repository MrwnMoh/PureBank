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
    public class clsAccount
    {

        public int AccountID { get; set; }
        public string AccountNumber { get; set; }
        public int UserID { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedDate { get; set; }

        enum enMode
        {
            AddNew, Update
        }

        enMode Mode;


        public clsAccount()
        {
            AccountID = -1;
            AccountNumber = "";
            UserID = -1;
            Balance = 0;
            CreatedDate = DateTime.Now;

            Mode = enMode.AddNew;
        }

        clsAccount(int accountID, string AccountNum,int userID,decimal balance,DateTime createdDate)
        {
            AccountID = accountID;
            AccountNumber = AccountNum;
            UserID = userID;
            Balance = balance;
            CreatedDate = createdDate;

            Mode = enMode.Update;
        }

        public static bool IsUserHaveAccount(int UserID)
        {
            return clsAccountsData.IsUserhaveAccount(UserID);
        }

        public static decimal GetAccountBalance(int UserID)
        {
            return clsAccountsData.AccountBalacane(UserID);
        }

        public static clsAccount GetAccountInfoById(int userID)
        {
            int accountID = -1;
            string accountNumber= "";
            decimal balance = 0;
            DateTime createdDate = DateTime.Now;

            if (clsAccountsData.GetAccountInfoByID(userID,ref accountID,ref accountNumber,ref balance,ref createdDate))
            {
                return new clsAccount(accountID,accountNumber, userID, balance,createdDate);
            }

            return null;

        }

        public static string GetAccountNumberByUserID(int userID)
        {
            return clsAccountsData.AccountNumber(userID);
        }

        public bool Deposit(decimal Amount)
        {
            if(Amount <= 0)
            {
                return false;
            }

            string note = $"Balance: {Balance.ToString("N2")} to {(this.Balance + Amount).ToString("N2")}";
            if (clsTransactions.MakeTransactions(AccountID,"Deposit",Amount, note))
            {
                this.Balance += Amount;
                return Save();
            }

            return false;
        }

        public bool Withdraw(decimal Amount)
        {


            if(Amount > Balance || Amount <= 0)
            {
                return false;
            }

            string note = $"Balance: {Balance.ToString("N2")} to {(this.Balance - Amount).ToString("N2")}";
            if (clsTransactions.MakeTransactions(AccountID, "Withdrawal", Amount, note))
            {
                this.Balance -= Amount;
                return Save();
            }

            return false;
        }

        public bool PayBills(decimal Amount,string Note)
        {
            if (Amount > Balance || Amount <= 0)
            {
                return false;
            }

            string note = $"Paid bill to { Note }";
            if (clsTransactions.MakeTransactions(AccountID, "PayBills", Amount, note))
            {
                this.Balance -= Amount;
                return Save();
            }

            return false;
        }

        bool _AddNewAccount()
        {
            this.AccountID = clsAccountsData.AddNewAccount(AccountNumber, UserID, Balance, CreatedDate);

            return this.AccountID != -1;
        }

        bool _UpdateAccount()
        {
            return clsAccountsData.UpdateAccount(AccountID,AccountNumber,UserID,Balance);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAccount())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;
                case enMode.Update:
                    return _UpdateAccount();
            }
            return false;
        }

        public  static string GetLastAccountNumber()
        {
            return clsAccountsData.GetLastAccountNumber();
        }

        public static bool DeleteAccountFromUserID(int UserID)
        {
            clsTransactions.DeleteAccountTransactionFromUserID(UserID);
            return clsAccountsData.DeleteAccountFromUserID(UserID);
        }


        public static DataTable LoadAllAccountsDataForAdmin()
        {
            return clsAccountsData.GetAccountsDataForAdmin();
        }


        public static decimal GetTotalBalances()
        {
            return clsAccountsData.GetTotalBalances();
        }

    }
}
