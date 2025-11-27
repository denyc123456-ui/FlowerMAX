// =============================================
// FlowerMAX.DataAccess
// Клас для управління підключенням до БД
// =============================================

using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace FlowerMAX.DataAccess
{
    /// <summary>
    /// Клас для управління підключенням до бази даних
    /// </summary>
    public class DatabaseConnection : IDisposable
    {
        private SqlConnection _connection;
        private readonly string _connectionString;

        /// <summary>
        /// Конструктор з рядком підключення
        /// </summary>
        public DatabaseConnection(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Конструктор з використанням ConnectionString з конфігурації
        /// </summary>
        public DatabaseConnection()
        {
            // За замовчуванням беремо з App.config / Web.config
            _connectionString = ConfigurationManager.ConnectionStrings["FlowerMAX_DB1"]?.ConnectionString
                ?? "Server=DESKTOP-TKBLL11;Database=FlowerMAX_DB1;Integrated Security=true;";
        }

        /// <summary>
        /// Отримати підключення до БД
        /// </summary>
        public SqlConnection GetConnection()
        {
            if (_connection == null)
            {
                _connection = new SqlConnection(_connectionString);
            }

            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }

            return _connection;
        }

        /// <summary>
        /// Закрити підключення
        /// </summary>
        public void Close()
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                _connection.Close();
            }
        }

        /// <summary>
        /// Перевірка підключення до БД
        /// </summary>
        public bool TestConnection()
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Отримати версію SQL Server
        /// </summary>
        public string GetServerVersion()
        {
            try
            {
                using (var conn = GetConnection())
                using (var cmd = new SqlCommand("SELECT @@VERSION", conn))
                {
                    return cmd.ExecuteScalar()?.ToString() ?? "Unknown";
                }
            }
            catch (Exception ex)
            {
                return $"Error: {ex.Message}";
            }
        }

        /// <summary>
        /// IDisposable implementation
        /// </summary>
        public void Dispose()
        {
            Close();
            _connection?.Dispose();
        }
    }

    /// <summary>
    /// Helper клас для створення SqlCommand з параметрами
    /// </summary>
    public static class SqlCommandHelper
    {
        /// <summary>
        /// Створити команду для виконання stored procedure
        /// </summary>
        public static SqlCommand CreateStoredProcedureCommand(
            SqlConnection connection,
            string procedureName)
        {
            var cmd = new SqlCommand(procedureName, connection)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 60 // 60 секунд
            };
            return cmd;
        }

        /// <summary>
        /// Створити команду для виконання SQL запиту
        /// </summary>
        public static SqlCommand CreateTextCommand(
            SqlConnection connection,
            string sqlText)
        {
            var cmd = new SqlCommand(sqlText, connection)
            {
                CommandType = CommandType.Text,
                CommandTimeout = 60
            };
            return cmd;
        }

        /// <summary>
        /// Додати параметр до команди
        /// </summary>
        public static void AddParameter(
            SqlCommand command,
            string name,
            object value,
            SqlDbType? dbType = null,
            int? size = null)
        {
            var param = command.Parameters.AddWithValue(name, value ?? DBNull.Value);

            if (dbType.HasValue)
                param.SqlDbType = dbType.Value;

            if (size.HasValue)
                param.Size = size.Value;
        }

        /// <summary>
        /// Додати output параметр
        /// </summary>
        public static SqlParameter AddOutputParameter(
            SqlCommand command,
            string name,
            SqlDbType dbType)
        {
            var param = command.Parameters.Add(name, dbType);
            param.Direction = ParameterDirection.Output;
            return param;
        }

        /// <summary>
        /// Безпечно отримати значення з DataReader
        /// </summary>
        public static T GetValue<T>(SqlDataReader reader, string columnName, T defaultValue = default(T))
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(ordinal))
                    return defaultValue;

                object value = reader.GetValue(ordinal);

                if (value is T)
                    return (T)value;

                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return defaultValue;
            }
        }

        /// <summary>
        /// Безпечно отримати nullable значення
        /// </summary>
        public static T? GetNullableValue<T>(SqlDataReader reader, string columnName) where T : struct
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);

                if (reader.IsDBNull(ordinal))
                    return null;

                object value = reader.GetValue(ordinal);
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// Базовий клас для Repository
    /// </summary>
    public abstract class BaseRepository
    {
        protected readonly DatabaseConnection _db;

        protected BaseRepository(DatabaseConnection db)
        {
            _db = db ?? throw new ArgumentNullException(nameof(db));
        }

        /// <summary>
        /// Виконати запит і отримати DataTable
        /// </summary>
        protected DataTable ExecuteQuery(string query)
        {
            var dt = new DataTable();

            using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            return dt;
        }

        /// <summary>
        /// Виконати запит і отримати скалярне значення
        /// </summary>
        protected object ExecuteScalar(string query)
        {
            using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
            {
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Виконати non-query команду
        /// </summary>
        protected int ExecuteNonQuery(string query)
        {
            using (var cmd = SqlCommandHelper.CreateTextCommand(_db.GetConnection(), query))
            {
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Логування помилок (можна розширити)
        /// </summary>
        protected void LogError(Exception ex, string methodName)
        {
            // TODO: Реалізувати нормальне логування (log4net, NLog, etc.)
            Console.WriteLine($"[ERROR] {methodName}: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"[ERROR] {methodName}: {ex.Message}\n{ex.StackTrace}");
        }
    }
}