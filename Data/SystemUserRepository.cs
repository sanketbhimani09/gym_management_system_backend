using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class SystemUserRepository
    {
        private readonly string _connectionString;

        public SystemUserRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        // Method to get all system users
        public IEnumerable<SystemUserModel> GetAll()
        {
            var users = new List<SystemUserModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_SYSTEM_USER_SELECT_ALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new SystemUserModel
                    {
                        SystemUserID = Convert.ToInt32(reader["SystemUserID"]),
                        FullName = reader["FullName"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        Email = reader["Email"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        Password = reader["Password"].ToString()
                    });
                }
            }
            return users;
        }
        // Method to select a system user by ID
        public SystemUserModel GetById(int systemUserId)
        {
            SystemUserModel user = null;
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_SYSTEM_USER_byID", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@SystemUserID", systemUserId);

                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    user = new SystemUserModel
                    {
                        SystemUserID = Convert.ToInt32(reader["SystemUserID"]),
                        FullName = reader["FullName"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        Email = reader["Email"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        Password = reader["Password"].ToString()
                    };
                }
            }
            return user;
        }


        // Method to update a system user
        public bool Update(SystemUserModel systemUserModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_SYSTEM_USER_UPDATE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@SystemUserID", systemUserModel.SystemUserID);
                cmd.Parameters.AddWithValue("@FullName", systemUserModel.FullName);
                cmd.Parameters.AddWithValue("@ContactNo", systemUserModel.ContactNo);
                cmd.Parameters.AddWithValue("@Email", systemUserModel.Email);
                cmd.Parameters.AddWithValue("@UserName", systemUserModel.UserName);
                cmd.Parameters.AddWithValue("@Password", systemUserModel.Password);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
