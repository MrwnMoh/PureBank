using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;

namespace BankDataAccess
{
    public class clsTransactionsData
    {

        public static DataTable GetTransactionsList(int AccountID)
        {
            DataTable dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "Select * From Transactions Where AccountID = @AccountID";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("AccountID", AccountID);

            try
            {
                connection.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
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
            return dt;
        }

        public static int GetTotalOfType(int AccountID,string Type)
        {

            int total = 0;


            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "Select Count(*) From Transactions Where AccountID = @AccountID and TransactionType = @Type";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("AccountID", AccountID);
            cmd.Parameters.AddWithValue("Type", Type);

            try
            {
                connection.Open();

                object res = cmd.ExecuteScalar();

                if (res != null && int.TryParse(res.ToString(),out int Total))
                {
                    total = Total;
                }
            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return total;
        }

        public static int GetTotalOfAllType(string Type)
        {

            int total = 0;


            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = "Select Count(*) From Transactions Where TransactionType = @Type";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("Type", Type);

            try
            {
                connection.Open();

                object res = cmd.ExecuteScalar();

                if (res != null && int.TryParse(res.ToString(), out int Total))
                {
                    total = Total;
                }
            }

            catch (Exception ex)
            {
            }
            finally
            {
                connection.Close();
            }
            return total;
        }


        public static bool MakeTransaction(int AccountID,string Type,decimal Amount,string Note)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Transactions(AccountID,TransactionType,Amount,TransactionDate,Note)
                             VALUES 
                             (@AccountID,@TransactionType,@Amount,@TransactionDate,@Note)";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("AccountID", AccountID);
            command.Parameters.AddWithValue("TransactionType", Type);
            command.Parameters.AddWithValue("Amount", Amount);
            command.Parameters.AddWithValue("TransactionDate", DateTime.Now);
            command.Parameters.AddWithValue("Note", Note);


            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }


            return (RowAffected > 0);

        }


        public static bool DeleteAccountTrnsactionFromUserID(int UserID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Delete From Transactions
                            Where AccountID IN( Select AccountID From Accounts Where UserID = @UserID )";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", UserID);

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

    }
}
