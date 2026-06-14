using System;
using System.Data.SqlClient;

namespace ExamProject
{
    /// <summary>
    /// Класс Db отвечает за подключение к MS SQL Server.
    /// Все формы используют этот класс, чтобы не писать строку подключения в разных местах.
    /// </summary>
    public static class Db
    {
        /*
         * ГЛАВНОЕ МЕСТО, КОТОРОЕ НУЖНО ПОМЕНЯТЬ НА ЭКЗАМЕНЕ.
         *
         * Data Source=localhost
         * Это имя SQL Server. Его нужно взять из окна подключения SQL Server Management Studio.
         * Возможные варианты:
         * localhost
         * .\SQLEXPRESS
         * DESKTOP-12345\SQLEXPRESS
         *
         * Initial Catalog=ExamDatabase
         * Это название твоей базы данных. Если ты создал базу ExamDb,
         * нужно заменить ExamDatabase на ExamDb.
         *
         * Integrated Security=True
         * Используется вход через Windows-учётную запись.
         * Если на экзамене нужен логин SQL Server, строка будет другой:
         * User ID=sa;Password=твой_пароль;
         *
         * Connection Timeout=3
         * Чтобы программа не зависала надолго, если БД указана неправильно.
         */
        private static readonly string connectionString =
            @"Data Source=localhost;Initial Catalog=ExamDatabase;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=3";

        /// <summary>
        /// Возвращает новое подключение к базе данных.
        /// Подключение открывается уже в том месте, где выполняется SQL-запрос.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        /// <summary>
        /// Проверяет подключение к базе данных.
        /// Используется кнопкой "Проверить БД" на форме авторизации.
        /// </summary>
        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    message = "Подключение к базе данных успешно.";
                    return true;
                }
            }
            catch (Exception ex)
            {
                message = "Не удалось подключиться к базе данных.\n\n" +
                          "Проверь:\n" +
                          "1. Запущен ли SQL Server.\n" +
                          "2. Правильно ли указан Data Source в Db.cs.\n" +
                          "3. Правильно ли указано название базы в Initial Catalog.\n" +
                          "4. Создана ли таблица Users.\n\n" +
                          "Текст ошибки:\n" + ex.Message;
                return false;
            }
        }
    }
}
