using BankBessnies;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BankPrj
{
    public class clsNavigations
    {


        public static ucNoAccounts noAccounts(int UserId)
        {
            ucNoAccounts uc = new ucNoAccounts(UserId);
            uc.Size = new Size(1088, 831);
            uc.Location = new Point(78, 63);

            return uc;
        }

        public static ucTotalBalance AccountBalance(decimal balance,string AccountNumber)
        {
            ucTotalBalance uc = new ucTotalBalance(balance, AccountNumber);

            return uc;
        }

        public static ucAccountTrnsactions AccountTransactions(DataTable dt,frmBankMenu frm)
        {
            ucAccountTrnsactions uc = new ucAccountTrnsactions(dt,frm);

            return uc;
        }



        public static ucDashboard Dashboard(decimal balance,DataTable dt, string AccountNumber, frmBankMenu frm,int TotDep,int TotWith)
        {
            ucDashboard uc = new ucDashboard(balance,dt, AccountNumber,frm,TotDep,TotWith);

            return uc;
        }

        public static ucAllAccountTransactionNav Transactions(DataTable dt)
        {
             ucAllAccountTransactionNav uc= new ucAllAccountTransactionNav(dt);

            return uc;
        }


    }
}
