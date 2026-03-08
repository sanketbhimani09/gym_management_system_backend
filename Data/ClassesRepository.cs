using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class ClassesRepository
    {
        private readonly string _connectionString;

        public ClassesRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        // Method to select all classes
        public IEnumerable<ClassesModel> GetAll()
        {
            var classes = new List<ClassesModel>();
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CLASSES_SELECT_ALL", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    classes.Add(new ClassesModel
                    {
                        ClassID = Convert.ToInt32(reader["ClassID"]),
                        ClassName = reader["ClassName"].ToString(),
                        Description = reader["Description"].ToString(),
                        ImagePath = reader["ImagePath"].ToString()
                    });
                }
            }
            return classes;
        }

        // Method to insert a class
        public bool Insert(ClassesModel classesModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CLASSES_INSERT", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ClassName", classesModel.ClassName);
                cmd.Parameters.AddWithValue("@Description", classesModel.Description);
                cmd.Parameters.AddWithValue("@ImagePath", classesModel.ImagePath);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Method to update a class
        public bool Update(ClassesModel classesModel)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CLASSES_UPDATE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ClassID", classesModel.ClassID);
                cmd.Parameters.AddWithValue("@ClassName", classesModel.ClassName);
                cmd.Parameters.AddWithValue("@Description", classesModel.Description);
                cmd.Parameters.AddWithValue("@ImagePath", classesModel.ImagePath);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        // Method to delete a class
        public bool Delete(int classID)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("PR_CLASSES_DELETE", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };
                cmd.Parameters.AddWithValue("@ClassID", classID);

                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
