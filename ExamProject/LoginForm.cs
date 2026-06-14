using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamProject
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Проверка логина и пароля через таблицу Users.
        /// Пароль перед проверкой хешируется, потому что в базе хранится PasswordHash.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (login == "" || password == "")
            {
                MessageBox.Show("Введите логин и пароль.");
                return;
            }

            try
            {
                string passwordHash = PasswordHelper.HashPassword(password);

                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    /*
                     * ВАЖНО:
                     * Таблица Users в твоей БД должна иметь поля:
                     * Id, Login, PasswordHash, Role.
                     *
                     * Если ты назовёшь таблицу или поля иначе, нужно поменять этот SQL-запрос.
                     */
                    string query = @"
SELECT Role
FROM Users
WHERE Login = @login AND PasswordHash = @passwordHash";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@login", login);
                        command.Parameters.AddWithValue("@passwordHash", passwordHash);

                        object result = command.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Неверный логин или пароль.");
                            return;
                        }

                        string role = result.ToString();

                        MainForm mainForm = new MainForm(login, role);
                        mainForm.FormClosed += (s, args) => Close();
                        Hide();
                        mainForm.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка входа. Проверь подключение к БД и таблицу Users.\n\n" + ex.Message);
            }
        }

        // ===== НАЧАЛО БЛОКА ПРОВЕРКИ БД =====
        // Эту кнопку можно удалить завтра, когда убедишься, что БД подключается.
        // Чтобы удалить полностью:
        // 1. Открой LoginForm в дизайнере.
        // 2. Удали кнопку btnCheckDb.
        // 3. Удали этот метод btnCheckDb_Click.
        // 4. В LoginForm.Designer.cs удали привязку события, если Visual Studio не удалит её сама.
        private void btnCheckDb_Click(object sender, EventArgs e)
        {
            if (Db.TestConnection(out string message))
            {
                MessageBox.Show(message, "Проверка БД", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(message, "Проверка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ===== КОНЕЦ БЛОКА ПРОВЕРКИ БД =====
    }
}
