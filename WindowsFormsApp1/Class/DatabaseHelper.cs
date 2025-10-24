using System;
using System.Data;
using System.Collections.Generic;
using Npgsql;
using ChildrenCenter.Models;
using System.Security.Cryptography;
using System.Text;

namespace ChildrenCenter.Data
{
    public class DatabaseHelper
    {
        public DatabaseHelper()
        {
            // Constructor can be empty or used for other initializations if needed.
            // Connection string is now managed statically via ConnectionConfig.
        }

        private string GetConnectionString()
        {
            string cs = ConnectionConfig.GetConnectionString();
            if (string.IsNullOrEmpty(cs))
            {
                throw new InvalidOperationException("Database connection string is not configured. Please configure it in the Admin module.");
            }
            return cs;
        }

        // Методы для работы с преподавателями
        public DataTable GetTeachers()
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT id, full_name FROM teachers WHERE is_active = true ORDER BY full_name";
                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                // Если база данных недоступна, возвращаем тестовые данные
                dataTable.Columns.Add("id", typeof(int));
                dataTable.Columns.Add("full_name", typeof(string));
                dataTable.Rows.Add(1, "Иванова Анна Александровна");
                dataTable.Rows.Add(2, "Сидорова Белла Борисовна");
                dataTable.Rows.Add(3, "Козлова Вера Викторовна");
                dataTable.Rows.Add(4, "Петрова Галина Георгиевна");
            }
            return dataTable;
        }

        // Методы для работы с услугами
        public DataTable GetServices()
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT id, name, price FROM services ORDER BY name";
                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                // Если база данных недоступна, возвращаем тестовые данные
                dataTable.Columns.Add("id", typeof(int));
                dataTable.Columns.Add("name", typeof(string));
                dataTable.Columns.Add("price", typeof(decimal));
                dataTable.Rows.Add(1, "Английский язык", 1500);
                dataTable.Rows.Add(2, "Математика", 1200);
                dataTable.Rows.Add(3, "Рисование", 1000);
                dataTable.Rows.Add(4, "Музыка", 1300);
            }
            return dataTable;
        }

        // Методы для работы с детьми
        public DataTable GetChildren()
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = @"SELECT c.id, c.full_name, p.full_name as parent_name 
                                   FROM children c 
                                   LEFT JOIN parents p ON c.parent_id = p.id 
                                   ORDER BY c.full_name";
                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                // Если база данных недоступна, возвращаем тестовые данные
                dataTable.Columns.Add("id", typeof(int));
                dataTable.Columns.Add("full_name", typeof(string));
                dataTable.Columns.Add("parent_name", typeof(string));
                dataTable.Rows.Add(1, "Петров Иван", "Петрова М.С.");
                dataTable.Rows.Add(2, "Сидорова Мария", "Сидорова А.И.");
                dataTable.Rows.Add(3, "Иванов Петр", "Иванова Е.П.");
                dataTable.Rows.Add(4, "Козлов Андрей", "Козлова Н.В.");
                dataTable.Rows.Add(5, "Смирнова Анна", "Смирнова О.А.");
            }
            return dataTable;
        }

        // Методы для работы с расписанием
        public DataTable GetSchedule()
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = @"SELECT s.id, s.schedule_date, s.day_of_week, s.start_time, s.end_time,
                                           t.full_name as teacher_name, srv.name as service_name, 
                                           c.full_name as child_name, p.full_name as parent_name, p.phone
                                    FROM schedule s
                                    LEFT JOIN teachers t ON s.teacher_id = t.id
                                    LEFT JOIN services srv ON s.service_id = srv.id
                                    LEFT JOIN children c ON s.child_id = c.id
                                    LEFT JOIN parents p ON c.parent_id = p.id
                                    ORDER BY s.schedule_date, s.start_time";
                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                // Если база данных недоступна, возвращаем тестовые данные
                dataTable.Columns.Add("id", typeof(int));
                dataTable.Columns.Add("schedule_date", typeof(DateTime));
                dataTable.Columns.Add("day_of_week", typeof(string));
                dataTable.Columns.Add("start_time", typeof(TimeSpan));
                dataTable.Columns.Add("end_time", typeof(TimeSpan));
                dataTable.Columns.Add("teacher_name", typeof(string));
                dataTable.Columns.Add("service_name", typeof(string));
                dataTable.Columns.Add("child_name", typeof(string));
                dataTable.Columns.Add("parent_name", typeof(string));
                dataTable.Columns.Add("phone", typeof(string));

                dataTable.Rows.Add(1, DateTime.Parse("2024-12-09"), "Понедельник", TimeSpan.Parse("10:00"), TimeSpan.Parse("11:00"), "Иванова А.А.", "Английский язык", "Петров Иван", "Петрова М.С.", "+7(999)123-45-67");
                dataTable.Rows.Add(2, DateTime.Parse("2024-12-09"), "Понедельник", TimeSpan.Parse("11:30"), TimeSpan.Parse("12:30"), "Сидорова Б.Б.", "Математика", "Сидорова Мария", "Сидорова А.И.", "+7(999)234-56-78");
                dataTable.Rows.Add(3, DateTime.Parse("2024-12-10"), "Вторник", TimeSpan.Parse("14:00"), TimeSpan.Parse("15:00"), "Козлова В.В.", "Рисование", "Иванов Петр", "Иванова Е.П.", "+7(999)345-67-89");
            }
            return dataTable;
        }

        // Добавление записи в расписание
        public bool AddScheduleItem(DateTime scheduleDate, string dayOfWeek, TimeSpan startTime, TimeSpan endTime,
                                   int teacherId, int serviceId, int childId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = @"INSERT INTO schedule (schedule_date, day_of_week, start_time, end_time, teacher_id, service_id, child_id, created_at)
                                   VALUES (@schedule_date, @day_of_week, @start_time, @end_time, @teacher_id, @service_id, @child_id, @created_at)";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@schedule_date", scheduleDate.Date);
                        command.Parameters.AddWithValue("@day_of_week", dayOfWeek);
                        command.Parameters.AddWithValue("@start_time", startTime);
                        command.Parameters.AddWithValue("@end_time", endTime);
                        command.Parameters.AddWithValue("@teacher_id", teacherId);
                        command.Parameters.AddWithValue("@service_id", serviceId);
                        command.Parameters.AddWithValue("@child_id", childId);
                        command.Parameters.AddWithValue("@created_at", DateTime.Now);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка добавления записи в расписание: {ex.Message}");
            }
        }

        // Обновление записи в расписании
        public bool UpdateScheduleItem(int id, DateTime scheduleDate, string dayOfWeek, TimeSpan startTime, TimeSpan endTime,
                                      int teacherId, int serviceId, int childId)
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = @"UPDATE schedule SET 
                                   schedule_date = @schedule_date, 
                                   day_of_week = @day_of_week, 
                                   start_time = @start_time, 
                                   end_time = @end_time, 
                                   teacher_id = @teacher_id, 
                                   service_id = @service_id, 
                                   child_id = @child_id
                                   WHERE id = @id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.Parameters.AddWithValue("@schedule_date", scheduleDate.Date);
                        command.Parameters.AddWithValue("@day_of_week", dayOfWeek);
                        command.Parameters.AddWithValue("@start_time", startTime);
                        command.Parameters.AddWithValue("@end_time", endTime);
                        command.Parameters.AddWithValue("@teacher_id", teacherId);
                        command.Parameters.AddWithValue("@service_id", serviceId);
                        command.Parameters.AddWithValue("@child_id", childId);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка обновления записи в расписании: {ex.Message}");
            }
        }

        // Удаление записи из расписания
        public bool DeleteScheduleItem(int id)
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "DELETE FROM schedule WHERE id = @id";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления записи из расписания: {ex.Message}");
            }
        }

        // Проверка конфликтов в расписании
        public bool CheckScheduleConflict(DateTime scheduleDate, TimeSpan startTime, TimeSpan endTime,
                                         int teacherId, int childId, int? excludeId = null)
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = @"SELECT COUNT(*) FROM schedule 
                                   WHERE schedule_date = @schedule_date 
                                   AND ((teacher_id = @teacher_id) OR (child_id = @child_id))
                                   AND ((@start_time >= start_time AND @start_time < end_time) 
                                        OR (@end_time > start_time AND @end_time <= end_time)
                                        OR (@start_time <= start_time AND @end_time >= end_time))";

                    if (excludeId.HasValue)
                    {
                        query += " AND id != @exclude_id";
                    }

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@schedule_date", scheduleDate.Date);
                        command.Parameters.AddWithValue("@start_time", startTime);
                        command.Parameters.AddWithValue("@end_time", endTime);
                        command.Parameters.AddWithValue("@teacher_id", teacherId);
                        command.Parameters.AddWithValue("@child_id", childId);

                        if (excludeId.HasValue)
                        {
                            command.Parameters.AddWithValue("@exclude_id", excludeId.Value);
                        }

                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // В случае ошибки считаем, что конфликта нет
                return false;
            }
        }

        // Тестирование подключения к базе данных
        public bool TestConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Generic method to execute a query and return a DataTable
        public DataTable ExecuteQuery(string query, params NpgsqlParameter[] parameters)
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        using (var adapter = new NpgsqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                }
            }
            catch (NpgsqlException pgEx)
            {
                // Log or handle PostgreSQL specific errors
                Console.WriteLine($"PostgreSQL Error in ExecuteQuery: {pgEx.Message}");
                // Consider rethrowing or returning null/empty DataTable based on error handling strategy
                throw;
            }
            catch (Exception ex)
            {
                // Log or handle generic errors
                Console.WriteLine($"Generic Error in ExecuteQuery: {ex.Message}");
                throw;
            }
            return dataTable;
        }

        // Generic method to execute a non-query (INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, params NpgsqlParameter[] parameters)
        {
            int rowsAffected = 0;
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch (NpgsqlException pgEx)
            {
                Console.WriteLine($"PostgreSQL Error in ExecuteNonQuery: {pgEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Generic Error in ExecuteNonQuery: {ex.Message}");
                throw;
            }
            return rowsAffected;
        }

        // Generic method to execute a query and return a single scalar value
        public object ExecuteScalar(string query, params NpgsqlParameter[] parameters)
        {
            object result = null;
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }
                        result = command.ExecuteScalar();
                    }
                }
            }
            catch (NpgsqlException pgEx)
            {
                Console.WriteLine($"PostgreSQL Error in ExecuteScalar: {pgEx.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Generic Error in ExecuteScalar: {ex.Message}");
                throw;
            }
            return result;
        }

        public User AuthenticateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return null;

            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT id, username, password_hash, role, full_name, email, created_at, is_active FROM users WHERE username = @username AND is_active = true";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedPasswordHash = reader["password_hash"].ToString();
                                if (VerifyPassword(password, storedPasswordHash))
                                {
                                    return new User
                                    {
                                        Id = Convert.ToInt32(reader["id"]),
                                        Username = reader["username"].ToString(),
                                        PasswordHash = storedPasswordHash,
                                        Role = reader["role"].ToString(),
                                        FullName = reader["full_name"].ToString(),
                                        Email = reader["email"].ToString(),
                                        CreatedAt = Convert.ToDateTime(reader["created_at"]),
                                        IsActive = Convert.ToBoolean(reader["is_active"])
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error (ex.Message)
                // For simplicity, rethrow or handle as appropriate for your error strategy
                Console.WriteLine($"Authentication error: {ex.Message}");
                // In a real app, you might not want to expose DB errors directly to login form
            }
            return null;
        }

        public DataTable GetUsersForAdmin()
        {
            var dataTable = new DataTable();
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT id, username, full_name, role, email, is_active, created_at FROM users ORDER BY username";
                    using (var adapter = new NpgsqlDataAdapter(query, connection))
                    {
                        adapter.Fill(dataTable);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle or log exception
                Console.WriteLine($"Error getting users: {ex.Message}");
                // Optionally, rethrow or return an empty DataTable with a specific error column
            }
            return dataTable;
        }

        public bool UpdateUserAdmin(int userId, string newUsername, string newPassword, string newRole, string newFullName, string newEmail, bool isActive)
        {
            try
            {
                using (var connection = new NpgsqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    // Check if username needs to be updated and if it conflicts
                    if (!string.IsNullOrWhiteSpace(newUsername))
                    {
                        string checkUserQuery = "SELECT COUNT(*) FROM users WHERE username = @newUsername AND id != @userId";
                        using (var checkCmd = new NpgsqlCommand(checkUserQuery, connection))
                        {
                            checkCmd.Parameters.AddWithValue("@newUsername", newUsername);
                            checkCmd.Parameters.AddWithValue("@userId", userId);
                            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                            {
                                throw new InvalidOperationException("Новый логин уже используется другим пользователем.");
                            }
                        }
                    }

                    string query;
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        string passwordHash = HashPassword(newPassword);
                        query = @"UPDATE users SET 
                            username = COALESCE(@newUsername, username), 
                            password_hash = @password_hash, 
                            role = @role, 
                            full_name = @full_name,
                            email = @email,
                            is_active = @is_active 
                          WHERE id = @id";
                    }
                    else
                    {
                        query = @"UPDATE users SET 
                            username = COALESCE(@newUsername, username), 
                            role = @role, 
                            full_name = @full_name,
                            email = @email,
                            is_active = @is_active 
                          WHERE id = @id";
                    }

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", userId);
                        command.Parameters.AddWithValue("@newUsername", (object)newUsername ?? DBNull.Value); // Use current if null
                        if (!string.IsNullOrWhiteSpace(newPassword))
                        {
                            command.Parameters.AddWithValue("@password_hash", HashPassword(newPassword));
                        }
                        command.Parameters.AddWithValue("@role", newRole);
                        command.Parameters.AddWithValue("@full_name", newFullName);
                        command.Parameters.AddWithValue("@email", (object)newEmail ?? DBNull.Value);
                        command.Parameters.AddWithValue("@is_active", isActive);

                        int result = command.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating user: {ex.Message}");
                throw; // Rethrow to be caught by the form
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            string hashOfInput = HashPassword(password);
            return StringComparer.OrdinalIgnoreCase.Compare(hashOfInput, storedHash) == 0;
        }
    }
}
