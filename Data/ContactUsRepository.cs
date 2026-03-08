using GymManagementSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;
    
namespace GymManagementSystem.Data
{
    public class ContactUsRepository
    {
        public readonly string _connectionString;
        public ContactUsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        public IEnumerable<ContactUsModel> GetAll() 
        {
            var messages = new List<ContactUsModel>();
            using(SqlConnection connection=new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CONTACTUS_SELECT_ALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    messages.Add(new ContactUsModel
                    {
                        ContactUsID = Convert.ToInt32(reader["ContactUsID"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        Comment = reader["Comment"].ToString()
                    });
                }
            }
            return messages;
        }

        public bool Delete(int ContactUsID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CONTACTUS_DELETE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ContactUsID", ContactUsID);
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public bool Insert(ContactUsModel contactUsModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CONTACTUS_INSERT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@Name", contactUsModel.Name);
                cmd.Parameters.AddWithValue("@Email", contactUsModel.Email);
                cmd.Parameters.AddWithValue("@Comment", contactUsModel.Comment);
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }


    }
}
