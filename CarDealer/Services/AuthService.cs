using MySql.Data.MySqlClient;
using System;

namespace CarDealerApp.Services
{
    public class AuthService
    {
        public (int userId, string role) Login(string login, string password)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string adminQuery = "SELECT AdminID FROM Admins WHERE Login=@l AND PasswordHash=@p";
                MySqlCommand cmdAdmin = new MySqlCommand(adminQuery, conn);
                cmdAdmin.Parameters.AddWithValue("@l", login);
                cmdAdmin.Parameters.AddWithValue("@p", password);

                var adminResult = cmdAdmin.ExecuteScalar();
                if (adminResult != null)
                {
                    return (Convert.ToInt32(adminResult), "admin");
                }

                string clientQuery = "SELECT ClientID FROM Clients WHERE Email=@l AND PasswordHash=@p";
                MySqlCommand cmdClient = new MySqlCommand(clientQuery, conn);
                cmdClient.Parameters.AddWithValue("@l", login);
                cmdClient.Parameters.AddWithValue("@p", password);

                var clientResult = cmdClient.ExecuteScalar();
                if (clientResult != null)
                {
                    return (Convert.ToInt32(clientResult), "client");
                }
            }

            return (0, null);
        }

        public bool Register(string fullName, string phone, string email, string password)
        {
            using (var conn = DbConnection.GetConnection())
            {
                string query = @"INSERT INTO Clients 
                (FullName, Phone, Email, PasswordHash)
                VALUES (@n,@p,@e,@pass)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@n", fullName);
                cmd.Parameters.AddWithValue("@p", phone);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@pass", password);

                cmd.ExecuteNonQuery();
                return true;
            }
        }
    }
}