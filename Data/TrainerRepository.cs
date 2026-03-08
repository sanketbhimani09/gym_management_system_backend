using GymManagementSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace GymManagementSystem.Data
{
    public class TrainerRepository
    {
        private readonly string _connectionString;

        public TrainerRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("connectionstring");
        }

        public IEnumerable<TrainerModel> SelectAll()
        {
            var trainers = new List<TrainerModel>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_TRAINERS_SELECT_ALL", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            trainers.Add(new TrainerModel
                            {
                                TrainerID = Convert.ToInt32(reader["TrainerID"]),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Experience = Convert.ToInt32(reader["Experience"]),
                                ImagePath = reader["ImagePath"].ToString(),
                                BranchID = Convert.ToInt32(reader["BranchID"]),
                                ClassID = Convert.ToInt32(reader["ClassID"]),
                                ClassName = reader["ClassName"].ToString()
                            });
                        }
                    }
                }
            }

            return trainers;
        }

        public IEnumerable<TrainerModel> SelectByBranch(int id)
        {
            var trainers = new List<TrainerModel>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_BranchWiseTrainer_Trainer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SystemUserID", id);
                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            trainers.Add(new TrainerModel
                            {
                                TrainerID = Convert.ToInt32(reader["TrainerID"]),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"].ToString(),
                                ContactNo = reader["ContactNo"].ToString(),
                                Experience = Convert.ToInt32(reader["Experience"]),
                                ImagePath = reader["ImagePath"].ToString(),
                                BranchID = Convert.ToInt32(reader["BranchID"]),
                                ClassID = Convert.ToInt32(reader["ClassID"]),
                                ClassName = reader["ClassName"].ToString()
                            });
                        }
                    }
                }
            }

            return trainers;
        }

        public void Insert(TrainerModel trainer)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_TRAINER_INSERT", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@FullName", trainer.FullName);
                    command.Parameters.AddWithValue("@Email", trainer.Email);
                    command.Parameters.AddWithValue("@ContactNo", trainer.ContactNo);
                    command.Parameters.AddWithValue("@Experience", trainer.Experience);
                    command.Parameters.AddWithValue("@BranchID", trainer.BranchID);
                    command.Parameters.AddWithValue("@ImagePath", trainer.ImagePath);
                    command.Parameters.AddWithValue("@ClassID", trainer.ClassID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Update(TrainerModel trainer)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_TRAINER_UPDATE", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@TrainerID", trainer.TrainerID); // Corrected
                    command.Parameters.AddWithValue("@FullName", trainer.FullName);
                    command.Parameters.AddWithValue("@Email", trainer.Email);
                    command.Parameters.AddWithValue("@ContactNo", trainer.ContactNo);
                    command.Parameters.AddWithValue("@Experience", trainer.Experience);
                    command.Parameters.AddWithValue("@BranchID", trainer.BranchID);
                    command.Parameters.AddWithValue("@ImagePath", trainer.ImagePath);
                    command.Parameters.AddWithValue("@ClassID", trainer.ClassID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int trainerID)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("PR_TRAINER_DELETE", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TrainerID", trainerID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
