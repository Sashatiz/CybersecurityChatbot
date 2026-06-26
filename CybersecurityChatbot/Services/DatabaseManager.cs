using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CybersecurityChatbot.Models;

namespace CybersecurityChatbot.Services
{
    public class DatabaseManager
    {
        private readonly string _connectionString =
    "server=localhost;database=CyberBot;uid=root;password=Saeshae.20;";

        public bool AddTask(CyberTask task)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);

                connection.Open();

                string query =
                @"INSERT INTO Tasks
                (Title, Description, ReminderDate, IsCompleted)
                VALUES
                (@Title,@Description,@ReminderDate,@Completed)";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Title", task.Title);
                command.Parameters.AddWithValue("@Description", task.Description);
                command.Parameters.AddWithValue("@ReminderDate", task.ReminderDate);
                command.Parameters.AddWithValue("@Completed", task.IsCompleted);

                command.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<CyberTask> GetTasks()
        {
            List<CyberTask> tasks = new();

            try
            {
                using var connection = new MySqlConnection(_connectionString);

                connection.Open();

                string query = "SELECT * FROM Tasks";

                using var command = new MySqlCommand(query, connection);

                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    tasks.Add(new CyberTask
                    {
                        Id = reader.GetInt32("Id"),
                        Title = reader.GetString("Title"),
                        Description = reader.GetString("Description"),
                        ReminderDate = reader.IsDBNull(reader.GetOrdinal("ReminderDate"))
                            ? null
                            : reader.GetDateTime("ReminderDate"),
                        IsCompleted = reader.GetBoolean("IsCompleted")
                    });
                }
            }
            catch
            {
            }

            return tasks;
        }

        public List<CyberTask> GetReminders()
        {
            List<CyberTask> reminders = new();

            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();

                string query = @"
            SELECT *
            FROM Tasks
            WHERE ReminderDate IS NOT NULL
            ORDER BY ReminderDate ASC";

                using var command = new MySqlCommand(query, connection);
                using var reader = command.ExecuteReader();

                while (reader.Read())
                {
                    reminders.Add(new CyberTask
                    {
                        Id = reader.GetInt32("Id"),
                        Title = reader.GetString("Title"),
                        Description = reader.GetString("Description"),
                        ReminderDate = reader.GetDateTime("ReminderDate"),
                        IsCompleted = reader.GetBoolean("IsCompleted")
                    });
                }
            }
            catch
            {
            }

            return reminders;
        }

        public bool DeleteTask(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);

                connection.Open();

                string query = "DELETE FROM Tasks WHERE Id=@Id";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CompleteTask(int id)
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);

                connection.Open();

                string query =
                    "UPDATE Tasks SET IsCompleted=1 WHERE Id=@Id";

                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);

                command.ExecuteNonQuery();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool TestConnection()
        {
            try
            {
                using var connection = new MySqlConnection(_connectionString);
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}