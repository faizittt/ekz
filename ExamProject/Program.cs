using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamProject
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа в приложение.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            /*
             * ВАЖНО ДЛЯ ЭКЗАМЕНА:
             *
             * 1. Сначала создай свою базу данных в MS SQL Server.
             * 2. В ней обязательно создай таблицу Users с полями:
             *    Id, Login, PasswordHash, Role.
             * 3. В файле Db.cs укажи правильное имя сервера и базы данных.
             * 4. Один раз раскомментируй строку ниже:
             *
             *    CreateTestUsers();
             *
             * 5. Запусти программу один раз. Она добавит пользователей:
             *    admin / 123
             *    user  / 123
             *
             * 6. После первого запуска ОБЯЗАТЕЛЬНО снова закомментируй строку,
             *    чтобы пользователи не добавлялись повторно.
             */

            // CreateTestUsers(); // <-- РАСКОММЕНТИРОВАТЬ ОДИН РАЗ ПОСЛЕ СОЗДАНИЯ БД

            Application.Run(new LoginForm());
        }

        /// <summary>
        /// Метод создаёт тестовых пользователей с правильным хешем пароля.
        /// Его нужно запускать только один раз после создания таблицы Users.
        /// </summary>
        private static void CreateTestUsers()
        {
            using (SqlConnection connection = Db.GetConnection())
            {
                connection.Open();

                string adminHash = PasswordHelper.HashPassword("123");
                string userHash = PasswordHelper.HashPassword("123");

                string query = @"
IF NOT EXISTS (SELECT 1 FROM Users WHERE Login = @adminLogin)
BEGIN
    INSERT INTO Users (Login, PasswordHash, Role)
    VALUES (@adminLogin, @adminPasswordHash, @adminRole)
END

IF NOT EXISTS (SELECT 1 FROM Users WHERE Login = @userLogin)
BEGIN
    INSERT INTO Users (Login, PasswordHash, Role)
    VALUES (@userLogin, @userPasswordHash, @userRole)
END";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@adminLogin", "admin");
                    command.Parameters.AddWithValue("@adminPasswordHash", adminHash);
                    command.Parameters.AddWithValue("@adminRole", "Admin");

                    command.Parameters.AddWithValue("@userLogin", "user");
                    command.Parameters.AddWithValue("@userPasswordHash", userHash);
                    command.Parameters.AddWithValue("@userRole", "User");

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
