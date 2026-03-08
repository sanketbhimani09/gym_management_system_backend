using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class MembersRepository
    {
        private readonly string _connectionString;

        public MembersRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        // Get all members
        public IEnumerable<MembersModel> GetAll()
        {
            var members = new List<MembersModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MEMBERS_SELECTALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    members.Add(new MembersModel
                    {
                        MemberID = Convert.ToInt32(reader["MemberID"]),
                        FullName = reader["FullName"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        Password = reader["Password"].ToString(),
                        Email = reader["Email"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        EmergencyContactName = reader["EmergencyContactName"].ToString(),
                        EmergencyContactNo = reader["EmergencyContactNo"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Weight = Convert.ToDouble(reader["Weight"]),
                        Height = Convert.ToDouble(reader["Height"]),
                        Address = reader["Address"].ToString(),
                        BranchID = Convert.ToInt32(reader["BranchID"]),

                        // Nullable fields handling
                        BranchName = reader.IsDBNull(reader.GetOrdinal("BranchName")) ? null : reader["BranchName"].ToString(),
                        MembershipPlanID = reader.IsDBNull(reader.GetOrdinal("MembershipPlanID")) ? null : Convert.ToInt32(reader["MembershipPlanID"]),
                        DurationOfMonths = reader.IsDBNull(reader.GetOrdinal("DurationOfMonths")) ? null : Convert.ToInt32(reader["DurationOfMonths"]),
                        Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? null : Convert.ToDecimal(reader["Price"])
                    });
                }
            }
            return members;
        }

        
        public IEnumerable<MembersModel> GetAllByBranch(int SystemUserID)
        {
            var members = new List<MembersModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_BranchWiseMembers_Members", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@SystemUserID", SystemUserID);
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    members.Add(new MembersModel
                    {
                        MemberID = Convert.ToInt32(reader["MemberID"]),
                        FullName = reader["FullName"].ToString(),
                        UserName = reader["UserName"].ToString(),
                        Password = reader["Password"].ToString(),
                        Email = reader["Email"].ToString(),
                        ContactNo = reader["ContactNo"].ToString(),
                        DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]),
                        EmergencyContactName = reader["EmergencyContactName"].ToString(),
                        EmergencyContactNo = reader["EmergencyContactNo"].ToString(),
                        Gender = reader["Gender"].ToString(),
                        Weight = Convert.ToDouble(reader["Weight"]),
                        Height = Convert.ToDouble(reader["Height"]),
                        Address = reader["Address"].ToString(),
                        BranchID = Convert.ToInt32(reader["BranchID"]),

                        // Nullable fields handling
                        BranchName = reader.IsDBNull(reader.GetOrdinal("BranchName")) ? null : reader["BranchName"].ToString(),
                        MembershipPlanID = reader.IsDBNull(reader.GetOrdinal("MembershipPlanID")) ? null : Convert.ToInt32(reader["MembershipPlanID"]),
                        DurationOfMonths = reader.IsDBNull(reader.GetOrdinal("DurationOfMonths")) ? null : Convert.ToInt32(reader["DurationOfMonths"]),
                        Price = reader.IsDBNull(reader.GetOrdinal("Price")) ? null : Convert.ToDecimal(reader["Price"])
                    });
                }
            }
            return members;
        }

        // Insert a new member
        public bool Insert(RegisterMember membersModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MEMBERS_INSERT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@FullName", membersModel.FullName);
                cmd.Parameters.AddWithValue("@UserName", membersModel.UserName);
                cmd.Parameters.AddWithValue("@Password", membersModel.Password);
                cmd.Parameters.AddWithValue("@Email", membersModel.Email);
                cmd.Parameters.AddWithValue("@ContactNo", membersModel.ContactNo);
                cmd.Parameters.AddWithValue("@DateOfBirth", membersModel.DateOfBirth);
                cmd.Parameters.AddWithValue("@EmergencyContactName", membersModel.EmergencyContactName);
                cmd.Parameters.AddWithValue("@EmergencyContactNo", membersModel.EmergencyContactNo);
                cmd.Parameters.AddWithValue("@Gender", membersModel.Gender);
                cmd.Parameters.AddWithValue("@Weight", membersModel.Weight);
                cmd.Parameters.AddWithValue("@Height", membersModel.Height);
                cmd.Parameters.AddWithValue("@Address", membersModel.Address);
                cmd.Parameters.AddWithValue("@BranchID", membersModel.BranchID);
                connection.Open();
    int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Delete a member by ID
        public bool Delete(int memberID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MEMBERS_DELETE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MemberID", memberID);
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Edit member details
        public bool Edit(RegisterMember membersModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_MEMBERS_UPDATE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MemberID", membersModel.MemberID);
                cmd.Parameters.AddWithValue("@FullName", membersModel.FullName);
                cmd.Parameters.AddWithValue("@UserName", membersModel.UserName);
                cmd.Parameters.AddWithValue("@Password", membersModel.Password);
                cmd.Parameters.AddWithValue("@Email", membersModel.Email);
                cmd.Parameters.AddWithValue("@ContactNo", membersModel.ContactNo);
                cmd.Parameters.AddWithValue("@DateOfBirth", membersModel.DateOfBirth);
                cmd.Parameters.AddWithValue("@EmergencyContactName", membersModel.EmergencyContactName);
                cmd.Parameters.AddWithValue("@EmergencyContactNo", membersModel.EmergencyContactNo);
                cmd.Parameters.AddWithValue("@Gender", membersModel.Gender);
                cmd.Parameters.AddWithValue("@Weight", membersModel.Weight);
                cmd.Parameters.AddWithValue("@Height", membersModel.Height);
                cmd.Parameters.AddWithValue("@Address", membersModel.Address);
                cmd.Parameters.AddWithValue("@BranchID", membersModel.BranchID);
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // update MembershipPlan of member
        public bool UpdateMembershipPlan(int memberId, int membershipPlanId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_UPDATE_MEMBER_MEMBERSHIP_PLAN", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MemberID", memberId);
                cmd.Parameters.AddWithValue("@MembershipPlanID", membershipPlanId);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

    }
}
