using System.Security.Cryptography;
using System.Text;

namespace ExamProject
{
    /// <summary>
    /// Класс для хеширования паролей.
    /// В базе данных хранится не обычный пароль, а его SHA-256 хеш.
    /// </summary>
    public static class PasswordHelper
    {
        /*
         * Соль усложняет подбор пароля.
         * Для учебного проекта соль можно оставить в коде.
         * В реальных проектах соль обычно хранится отдельно для каждого пользователя.
         */
        private const string Salt = "ExamProject_SecretSalt_2026";

        /// <summary>
        /// Принимает обычный пароль и возвращает хеш.
        /// </summary>
        public static string HashPassword(string password)
        {
            string passwordWithSalt = password + Salt;

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(passwordWithSalt);
                byte[] hashBytes = sha256.ComputeHash(bytes);

                StringBuilder builder = new StringBuilder();

                foreach (byte b in hashBytes)
                {
                    builder.Append(b.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
