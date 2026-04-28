using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankDataAccess
{
    public class clsUsersData
    {

        


        public static bool GetUserInfoByUsernamePassword(string Username,string Password,ref int UserID, ref string FirstName, ref string LastName,ref string Role,
          ref DateTime BirthDate, ref DateTime CreatedDate, ref string Address, ref string Email, ref string Phone, ref string Gender,ref string imagePath,ref DateTime LastJoinDate)
        {
            bool IsFound  = false;

            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Select * From Users Where Username = @Username and Password = @Password";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("Username",Username);
            command.Parameters.AddWithValue("Password", Password);



            try
            {
                Connection.Open();


                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    UserID = (int)Reader["UserID"];
                    FirstName = (string)Reader["FirstName"];
                    LastName = (string)Reader["LastName"];
                    Role = (string)Reader["Role"];
                    BirthDate = (DateTime)Reader["BirthDate"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];
                    LastJoinDate = (DateTime)Reader["LastJoinDate"];
                    Address = (string)Reader["Address"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Gender = (string)Reader["Gender"];
                    imagePath = (string)Reader["ImagePath"];
                }

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static bool GetUserInfoByID(ref string Username,ref string Password,  int UserID, ref string FirstName, ref string LastName, ref string Role,
          ref DateTime BirthDate, ref DateTime CreatedDate, ref string Address, ref string Email, ref string Phone, ref string Gender, ref string imagePath, ref DateTime LastJoinDate)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Select * From Users Where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, Connection);

            command.Parameters.AddWithValue("UserID", UserID);



            try
            {
                Connection.Open();


                SqlDataReader Reader = command.ExecuteReader();

                if (Reader.Read())
                {
                    IsFound = true;

                    Username = (string)Reader["Username"];
                    Password = (string)Reader["Password"];
                    FirstName = (string)Reader["FirstName"];
                    LastName = (string)Reader["LastName"];
                    Role = (string)Reader["Role"];
                    BirthDate = (DateTime)Reader["BirthDate"];
                    CreatedDate = (DateTime)Reader["CreatedDate"];
                    LastJoinDate = (DateTime)Reader["LastJoinDate"];
                    Address = (string)Reader["Address"];
                    Email = (string)Reader["Email"];
                    Phone = (string)Reader["Phone"];
                    Gender = (string)Reader["Gender"];
                    imagePath = (string)Reader["ImagePath"];
                }

            }
            catch (Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }


        public static int AddNewUser(string UserName,string Password,string FirstName,string LastName,string Role,DateTime BirthDate,DateTime CreatedDate, DateTime LastJoin, string Address,string Email,string Phone,string Gender,string ImagePath)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"INSERT INTO Users 
                            (UserName, Password, FirstName, LastName, Role, BirthDate, CreatedDate,LastJoinDate, Address, Email, Phone, Gender,ImagePath)
                            VALUES 
                            (@UserName, @Password, @FirstName, @LastName, @Role, @BirthDate, @CreatedDate,@LastJoinDate, @Address, @Email, @Phone, @Gender,@ImagePath)
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("UserName", UserName);
            command.Parameters.AddWithValue("Password", Password);
            command.Parameters.AddWithValue("FirstName", FirstName);
            command.Parameters.AddWithValue("LastName", LastName);
            command.Parameters.AddWithValue("Role", Role);
            command.Parameters.AddWithValue("BirthDate", BirthDate);
            command.Parameters.AddWithValue("CreatedDate", CreatedDate);
            command.Parameters.AddWithValue("LastJoinDate", LastJoin);
            command.Parameters.AddWithValue("Address", Address);
            command.Parameters.AddWithValue("Email", Email);
            command.Parameters.AddWithValue("Phone", Phone);
            command.Parameters.AddWithValue("Gender", Gender);
            command.Parameters.AddWithValue("ImagePath", ImagePath);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    UserID = ID;
                }

            }
            catch (Exception ex)
            {

            }
            finally
            { 
                connection.Close(); 
            }


            return UserID;

        }


        public static bool IsUserExists(string UserName)
        {

            bool IsFound = false;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = $"Select Found = 1 FROM Users WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("Username", UserName);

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

        public static DataTable GetAllUsers()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = $"Select * From Users";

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

        public static DataTable GetAllUsersAndThereAccountData()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"SELECT 
                            U.*,
                            A.AccountNumber,
                            A.CreatedDate AS AccountCreatedDate,
                            A.Balance
                        FROM Users U
                        LEFT JOIN Accounts A
                        ON A.UserID = U.UserID";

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


        public static bool UpdateUser(int UserID,string UserName, string Password, string FirstName, string LastName, string Role,
                    DateTime BirthDate, DateTime CreatedDate, DateTime LastJoinDate, string Address, string Email, string Phone, string Gender,string ImagePath)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"UPDATE Users
                            SET 
                                Password = @Password,
                                Username = @UserName,
                                FirstName = @FirstName,
                                LastName = @LastName,
                                Email = @Email,
                                Phone = @Phone,
                                Address = @Address,
                                BirthDate = @BirthDate,
                                CreatedDate = @CreatedDate,
                                LastJoinDate = @LastJoinDate,
                                Role = @Role,
                                Gender = @Gender,
                                ImagePath = @ImagePath
                            WHERE UserID = @UserID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("Password", Password);
            cmd.Parameters.AddWithValue("UserName", UserName);
            cmd.Parameters.AddWithValue("FirstName", FirstName);
            cmd.Parameters.AddWithValue("LastName", LastName);
            cmd.Parameters.AddWithValue("Email", Email);
            cmd.Parameters.AddWithValue("Phone", Phone);
            cmd.Parameters.AddWithValue("Address", Address);
            cmd.Parameters.AddWithValue("BirthDate", BirthDate);
            cmd.Parameters.AddWithValue("CreatedDate", CreatedDate);
            cmd.Parameters.AddWithValue("LastJoinDate", LastJoinDate);
            cmd.Parameters.AddWithValue("Role", Role);
            cmd.Parameters.AddWithValue("Gender", Gender);
            cmd.Parameters.AddWithValue("ImagePath", ImagePath);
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


        public static bool DeleteUser(int ID)
        {
            int RowsAffected = 0;

            SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString);

            string query = @"Delete Users
                            WHERE UserID = @UserID;";

            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("UserID", ID);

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
