using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class BranchRepository
    {
        public readonly string _connectionString;
        public BranchRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        public IEnumerable<BranchModel> GetAll()
        {
            var branch = new List<BranchModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_BRANCHES_SELECTALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    branch.Add(new BranchModel
                    {
                        BranchID = Convert.ToInt32(reader["BranchID"]),
                        BranchName = reader["BranchName"].ToString(),
                        Address = reader["Address"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        Email = reader["Email"].ToString(),
                        SystemUserID = Convert.ToInt32(reader["SystemUserID"]),
                        FullName = reader["FullName"].ToString(),
                        ManagerContactNo = reader["ManagerContactNo"].ToString(),
                        ManagerEmail = reader["ManagerEmail"].ToString(),
                        UserName = reader["Username"].ToString(),
                        Password = reader["Password"].ToString()
                    });
                }
            }
            return branch;
        }

        public IEnumerable<BranchModel> GetByID(int id)
        {
            var branch = new List<BranchModel>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_BRANCH_SelectByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BranchID", id);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            branch.Add(new BranchModel
                            {
                                BranchID = Convert.ToInt32(reader["BranchID"]),
                                BranchName = reader["BranchName"].ToString(),
                                Address = reader["Address"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Email = reader["Email"].ToString(),
                                SystemUserID = Convert.ToInt32(reader["SystemUserID"]),
                                FullName = reader["FullName"].ToString(),
                                ManagerEmail = reader["ManagerEmail"].ToString(),
                                ManagerContactNo = reader["ManagerContactNo"].ToString(),
                                UserName = reader["UserName"].ToString(),
                                Password = reader["Password"].ToString()
                            });
                        }
                    }
                }
            }

            return branch;
        }

        public bool Insert(BranchModel branchModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_BRANCH_INSERT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@BranchName", branchModel.BranchName);
                cmd.Parameters.AddWithValue("@Address", branchModel.Address);
                cmd.Parameters.AddWithValue("@ContactNo", branchModel.ContactNo);
                cmd.Parameters.AddWithValue("@Email", branchModel.Email);
                cmd.Parameters.AddWithValue("@ManagerFullName", branchModel.FullName);
                cmd.Parameters.AddWithValue("@ManagerContactNo", branchModel.ContactNo);
                cmd.Parameters.AddWithValue("@ManagerEmail", branchModel.Email);
                cmd.Parameters.AddWithValue("@UserName", branchModel.UserName); // Assuming UserName is Email
                cmd.Parameters.AddWithValue("@Password", branchModel.Password); // Replace with actual password
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Delete(int BranchID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_BRANCH_DELETE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@BranchID", BranchID);
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Edit(BranchModel branchModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_BRANCH_UPDATE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@BranchID", branchModel.BranchID);
                cmd.Parameters.AddWithValue("@BranchName", branchModel.BranchName);
                cmd.Parameters.AddWithValue("@Address", branchModel.Address);
                cmd.Parameters.AddWithValue("@ContactNo", branchModel.ContactNo);
                cmd.Parameters.AddWithValue("@Email", branchModel.Email);
                cmd.Parameters.AddWithValue("@ManagerFullName", branchModel.FullName);
                cmd.Parameters.AddWithValue("@ManagerContactNo", branchModel.ManagerContactNo);
                cmd.Parameters.AddWithValue("@ManagerEmail", branchModel.ManagerEmail);
                cmd.Parameters.AddWithValue("@UserName", branchModel.UserName); // Assuming UserName is Email
                cmd.Parameters.AddWithValue("@Password", branchModel.Password); // Replace with actual password
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
