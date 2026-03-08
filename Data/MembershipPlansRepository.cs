using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class MembershipPlansRepository
    {
        private readonly string _connectionString;

        public MembershipPlansRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        // Get all membership plans
        public IEnumerable<MembershipPlanModel> GetAll()
        {
            var plans = new List<MembershipPlanModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_MEMBERSHIPPLANS_SELECT_ALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    plans.Add(new MembershipPlanModel
                    {
                        MembershipPlanID = Convert.ToInt32(reader["MembershipPlanID"]),
                        DurationOfMonths = Convert.ToInt32(reader["DurationOfMonths"]),
                        Price = Convert.ToDecimal(reader["Price"]),
                        IncludePersonalTrainer = Convert.ToBoolean(reader["IncludePersonalTrainer"]),
                        IncludeUlimitedEquipment = Convert.ToBoolean(reader["IncludeUlimitedEquipment"]),
                        IncludeDrinks = Convert.ToBoolean(reader["IncludeDrinks"])
                    });
                }
            }
            return plans;
        }

        // Insert a new membership plan
        public bool Insert(MembershipPlanModel plan)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_MEMBERSHIPPLANS_INSERT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@DurationOfMonths", plan.DurationOfMonths);
                cmd.Parameters.AddWithValue("@Price", plan.Price);
                cmd.Parameters.AddWithValue("@IncludePersonalTrainer", plan.IncludePersonalTrainer);
                cmd.Parameters.AddWithValue("@IncludeUlimitedEquipment", plan.IncludeUlimitedEquipment);
                cmd.Parameters.AddWithValue("@IncludeDrinks", plan.IncludeDrinks);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Update an existing membership plan
        public bool Update(MembershipPlanModel plan)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_MEMBERSHIPPLANS_UPDATE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MembershipPlanID", plan.MembershipPlanID);
                cmd.Parameters.AddWithValue("@DurationOfMonths", plan.DurationOfMonths);
                cmd.Parameters.AddWithValue("@Price", plan.Price);
                cmd.Parameters.AddWithValue("@IncludePersonalTrainer", plan.IncludePersonalTrainer);
                cmd.Parameters.AddWithValue("@IncludeUlimitedEquipment", plan.IncludeUlimitedEquipment);
                cmd.Parameters.AddWithValue("@IncludeDrinks", plan.IncludeDrinks);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Delete a membership plan
        public bool Delete(int membershipPlanID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_MEMBERSHIPPLANS_DELETE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@MembershipPlanID", membershipPlanID);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
