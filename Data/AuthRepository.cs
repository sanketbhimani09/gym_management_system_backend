using Azure.Core;
using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace GymManagementSystem.Data
{
    public class AuthRepository
    {
        private readonly string _connectionString;

        public AuthRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnectionString");
        }

        public SystemUsersModel ValidateAdmin(string username, string password)
        {
            SystemUsersModel user = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("PR_SystemUsers_CheckLogin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Pass parameters to the stored procedure
                    command.Parameters.AddWithValue("@UserName", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Map the result to the SystemUsersModel
                            user = new SystemUsersModel
                            {
                                SystemUserId = reader.GetInt32(reader.GetOrdinal("SystemUserId")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                ContactNo = reader.GetString(reader.GetOrdinal("ContactNo")),
                                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                                Role = reader.GetString(reader.GetOrdinal("Role"))
                            };
                        }
                    }
                }
            }
            return user;
        }

        public MembersModel ValidateMember(string username, string password)
        {
            MembersModel user = null;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("PR_Members_CheckLogin", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Pass parameters to the stored procedure
                    command.Parameters.AddWithValue("@UserName", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Map the result to the SystemUsersModel
                            user = new MembersModel
                            {
                                MemberID = reader.GetInt32(reader.GetOrdinal("MemberID")),
                                FullName = reader.GetString(reader.GetOrdinal("FullName")),
                                ContactNo = reader.GetString(reader.GetOrdinal("ContactNo")),
                                Email = reader.GetString(reader.GetOrdinal("Email")),
                                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                            };
                        }
                    }
                }
            }
            return user;
        }
    }
}
