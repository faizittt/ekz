using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ExamProject
{
    public partial class MainForm : Form
    {
        private readonly string currentLogin;
        private readonly string currentRole;

        private SqlDataAdapter adapter;
        private DataTable currentTable;

        public MainForm(string login, string role)
        {
            currentLogin = login;
            currentRole = role;

            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = "Пользователь: " + currentLogin + " | Роль: " + currentRole;

            ApplyRoleAccess();
            LoadTablesToComboBox();
        }

        /// <summary>
        /// Настройка доступа по ролям.
        /// User может добавлять и сохранять изменения.
        /// Admin может добавлять, сохранять и удалять строки.
        /// </summary>
        private void ApplyRoleAccess()
        {
            if (currentRole == "Admin")
            {
                btnDelete.Visible = true;
            }
            else
            {
                btnDelete.Visible = false;
            }
        }

        /// <summary>
        /// Автоматически загружает список таблиц из подключённой базы данных в ComboBox.
        ///
        /// ВАЖНО ДЛЯ ЭКЗАМЕНА:
        /// Программа сама подтягивает все обычные таблицы из БД.
        /// Таблица Users скрывается, чтобы случайно не редактировать логины и хеши паролей.
        /// </summary>
        private void LoadTablesToComboBox()
        {
            try
            {
                using (SqlConnection connection = Db.GetConnection())
                {
                    connection.Open();

                    string query = @"
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
AND TABLE_NAME <> 'Users'
ORDER BY TABLE_NAME";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        cmbTables.Items.Clear();

                        while (reader.Read())
                        {
                            cmbTables.Items.Add(reader["TABLE_NAME"].ToString());
                        }
                    }
                }

                if (cmbTables.Items.Count > 0)
                {
                    cmbTables.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show(
                        "В базе данных нет таблиц для отображения.\n\n" +
                        "Создай хотя бы одну таблицу, кроме Users.\n" +
                        "Например: Students, Products, Clients, Orders.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списка таблиц.\n\n" + ex.Message);
            }
        }

        /// <summary>
        /// При выборе таблицы в ComboBox данные выбранной таблицы загружаются в DataGridView.
        /// </summary>
        private void cmbTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSelectedTable();
        }

        /// <summary>
        /// Загружает выбранную таблицу из БД.
        ///
        /// ВАЖНО:
        /// Для нормального сохранения, обновления и удаления таблица должна иметь PRIMARY KEY.
        /// Лучше всего сделать поле:
        /// Id int identity primary key.
        /// </summary>
        private void LoadSelectedTable()
        {
            if (cmbTables.SelectedItem == null)
                return;

            string tableName = cmbTables.SelectedItem.ToString();

            try
            {
                SqlConnection connection = Db.GetConnection();
                connection.Open();

                /*
                 * Название таблицы нельзя передавать через параметр @tableName.
                 * Поэтому оно берётся только из ComboBox, который уже заполнен
                 * реальными таблицами из базы данных.
                 */
                string query = "SELECT * FROM [" + tableName + "]";

                adapter = new SqlDataAdapter(query, connection);

                /*
                 * MissingSchemaAction.AddWithKey нужен, чтобы DataTable знал первичный ключ.
                 * Это помогает SqlCommandBuilder создавать команды UPDATE и DELETE.
                 */
                adapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;

                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                currentTable = new DataTable();
                adapter.Fill(currentTable);

                dataGridView.DataSource = currentTable;

                if (dataGridView.Columns.Contains("Id"))
                {
                    dataGridView.Columns["Id"].ReadOnly = true;
                }

                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки выбранной таблицы.\n\n" +
                    "Проверь, что таблица существует и желательно имеет первичный ключ Id.\n\n" +
                    ex.Message);
            }
        }

        /// <summary>
        /// Добавляет пустую строку в DataGridView.
        /// После заполнения строки нужно нажать "Сохранить".
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (currentTable == null)
            {
                MessageBox.Show("Сначала выберите таблицу.");
                return;
            }

            DataRow newRow = currentTable.NewRow();
            currentTable.Rows.Add(newRow);
        }

        /// <summary>
        /// Сохраняет изменения в выбранной таблице.
        /// Сюда входят добавление новых строк и обновление существующих.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (adapter == null || currentTable == null)
                {
                    MessageBox.Show("Сначала выберите таблицу.");
                    return;
                }

                dataGridView.EndEdit();
                adapter.Update(currentTable);

                MessageBox.Show("Изменения сохранены.");
                LoadSelectedTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения изменений.\n\n" +
                    "Проверь:\n" +
                    "1. Есть ли у таблицы PRIMARY KEY.\n" +
                    "2. Все ли обязательные поля заполнены.\n" +
                    "3. Правильные ли типы данных введены в ячейки.\n\n" +
                    ex.Message);
            }
        }

        /// <summary>
        /// Удаляет выбранную строку из DataGridView.
        /// После удаления нужно нажать "Сохранить".
        /// Кнопка доступна только администратору.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Удалить выбранную строку? После этого нажмите 'Сохранить'.",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            foreach (DataGridViewRow row in dataGridView.SelectedRows)
            {
                if (!row.IsNewRow)
                {
                    dataGridView.Rows.Remove(row);
                }
            }
        }

        /// <summary>
        /// Повторно загружает список таблиц и данные.
        /// Полезно, если ты создал новую таблицу в MS SQL Server, пока приложение было открыто.
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadTablesToComboBox();
        }
    }
}
