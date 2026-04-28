using BankDataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankBessnies
{
    public class clsTransactions
    {
        int TransactionsID { get; set; }
        int AccountID { get; set; }
        string TransactionsType { get; set; }
        decimal Amount { get; set; }
        DateTime TransactionDate { get; set; }

        enum enMode
        {
            AddNew, Update
        }

        enMode Mode;

        clsTransactions()
        {
            TransactionsID = -1;
            AccountID = -1;
            Amount = -1;
            TransactionsType = "";
            TransactionDate  = DateTime.Now;
        }

        public static DataTable TransactionsList(int accountID)
        {
            return clsTransactionsData.GetTransactionsList(accountID);
        }

        public static int GetTotalOf(int accountID,string Type)
        {
            return clsTransactionsData.GetTotalOfType(accountID,Type);
        }

        public static int GetTotalOfAll(string Type)
        {
            return clsTransactionsData.GetTotalOfAllType(Type);
        }


        public static bool MakeTransactions(int accountID, string Type,decimal Amount,string note)
        {
            return clsTransactionsData.MakeTransaction(accountID,Type,Amount,note);
        }

        public static bool DeleteAccountTransactionFromUserID(int UserID)
        {
            return clsTransactionsData.DeleteAccountTrnsactionFromUserID(UserID);
        }


    }
}
