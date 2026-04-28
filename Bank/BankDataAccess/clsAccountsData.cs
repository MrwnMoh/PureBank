using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace BankDataAccess
{
    public class clsAccountsData
    {

        public static bool IsUserhaveAccount(int UserID)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = $"Select Found = 1 From Accounts where UserID = @UserID";
                            
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                IsFound = reader.HasRows;
                reader.Close();

            }

            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }


            return IsFound;
        }

        public static decimal AccountBalacane(int UserID)
        {

            decimal Balance = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = $"Select Balance From Accounts where UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if(reader.Read())
                {
                    Balance = (decimal)reader["Balance"]; 
                }

                reader.Close();

            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return Balance;
        }

        public static string AccountNumber(int UserID)
        {

            string AccountNumber = "";

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = $"Select AccountNumber From Accounts where UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", UserID);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();

                if (result!= null)
                {
                    AccountNumber = (string)result;
                }


            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return AccountNumber;
        }


        public static bool GetAccountInfoByID(int UserID, ref int AccountID, ref string AccountNum, ref decimal Balance, ref DateTime createdDate)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Select * From Accounts Where UserID = @UserID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader Reader = cmd.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    AccountID = (int)Reader["AccountID"];
                    AccountNum = (string)Reader["AccountNumber"];
                    Balance = (decimal)Reader["Balance"];
                    createdDate = (DateTime)Reader["CreatedDate"];

                }

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }

            return IsFound;
        }

        public static int AddNewAccount(string AccountNum, int userID, decimal balance, DateTime createdDate)
        {
            int accountID  = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Accounts 
                            (UserID, AccountNumber, Balance, CreatedDate)
                            VALUES 
                            (@UserID, @AccountNumber, @Balance, @CreatedDate)
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("UserID", userID);
            command.Parameters.AddWithValue("AccountNumber", AccountNum);
            command.Parameters.AddWithValue("Balance", balance);
            command.Parameters.AddWithValue("CreatedDate", createdDate);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    accountID = ID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }


            return accountID;

        }

        public static bool UpdateAccount(int accountID, string AccountNum, int userID, decimal balance)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Accounts
                            SET AccountNumber = @AccountNum,
                                UserID = @userID,
                                Balance = @balance
                            WHERE AccountID = @accountID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@AccountNum", AccountNum);
            cmd.Parameters.AddWithValue("@userID", userID);
            cmd.Parameters.AddWithValue("@balance", balance);
            cmd.Parameters.AddWithValue("@accountID", accountID);



            try
            {
                connection.Open();

                RowsAffected = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return (RowsAffected > 0);

        }

        public static String GetLastAccountNumber()
        {
            string AccNum = "";

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Select Top 1 AccountNumber From Accounts
                            Order By AccountNumber Desc";

            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();

                if(result != null)
                {
                    AccNum = (string)result;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }



            return AccNum;


        }

        public static bool DeleteAccountFromUserID(int UserID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"DELETE FROM Accounts WHERE UserID = @UserId;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserId", UserID);

            try
            {
                connection.Open();

                RowsAffected = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return (RowsAffected > 0);


        }

        public static DataTable GetAccountsDataForAdmin()
        {

            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Select A.*,U.ImagePath,U.Username,U.FirstName,U.LastName,U.Email,U.Phone,
                            (Select count(Transactions.TransactionID) From Transactions Where Transactions.AccountID = A.AccountID)as TotalTransactions
                            From Accounts A
                            Join Users U
                            On A.UserID = U.UserID";

            SqlCommand cmd = new SqlCommand(query, connection);


            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    Dt.Load(reader);
                }


            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return Dt;

        }

        public static decimal GetTotalBalances()
        {
            decimal Balance = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "Select ISNULL(SUM(Balance), 0) as Tot From Accounts";

            SqlCommand cmd = new SqlCommand(query, connection);


            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Balance = (decimal)reader["Tot"];
                }

                reader.Close();

            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }


            return Balance;
        }

    }
}
