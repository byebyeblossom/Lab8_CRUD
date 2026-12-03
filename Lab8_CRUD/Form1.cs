using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Diagnostics; // Добавлено для открытия лога

namespace Lab8_CRUD
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Server=DESKTOP-3JV868R\SQLEXPRESS;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";
        private int currentStudentId = 0;

        public Form1()
        {
            InitializeComponent();

            this.Load += new EventHandler(Form1_Load);
            this.dataGridViewStudents.SelectionChanged += new EventHandler(dataGridViewStudents_SelectionChanged);
            this.buttonAdd.Click += new EventHandler(buttonAdd_Click);
            this.buttonUpdate.Click += new EventHandler(buttonUpdate_Click);
            this.buttonDelete.Click += new EventHandler(buttonDelete_Click);
            this.buttonClear.Click += new EventHandler(buttonClear_Click);
            this.buttonExport.Click += new EventHandler(buttonExport_Click);
            this.buttonCancel.Click += new EventHandler(buttonCancel_Click);
            this.buttonSearch.Click += new EventHandler(buttonSearch_Click);
            this.buttonShowLog.Click += new EventHandler(buttonShowLog_Click); // Привязка новой кнопки
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.AllowUserToAddRows = false;
            LoadData();
        }

        private void LoadData(string searchQuery = "")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = "SELECT Id, FullName, Age, GroupName, AverageGrade FROM Students";
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        sql += " WHERE FullName LIKE @search";
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
                    if (!string.IsNullOrWhiteSpace(searchQuery))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@search", "%" + searchQuery + "%");
                    }

                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridViewStudents.DataSource = table;
                    labelStatus.Text = $"Всего записей в таблице: {table.Rows.Count}";
                }
            }
            catch (SqlException ex)
            {
                string userMessage = GetSqlErrorMessage(ex);
                MessageBox.Show(userMessage, "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Ошибка SQL при загрузке студентов", ex);
            }
            catch (TimeoutException ex)
            {
                MessageBox.Show("Сервер базы данных не отвечает. Попробуйте позже.", "Тайм-аут", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Logger.LogError("Тайм-аут при подключении к БД", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Общая ошибка", ex);
            }
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            LoadData(textBoxSearch.Text.Trim());
        }

        private void dataGridViewStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow != null && dataGridViewStudents.CurrentRow.Index >= 0)
            {
                DataGridViewRow row = dataGridViewStudents.CurrentRow;
                if (row.Cells["Id"].Value != DBNull.Value && row.Cells["Id"].Value != null)
                {
                    currentStudentId = Convert.ToInt32(row.Cells["Id"].Value);

                    textBoxName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                    textBoxGroup.Text = row.Cells["GroupName"].Value?.ToString() ?? "";

                    if (row.Cells["Age"].Value != DBNull.Value)
                        numericAge.Value = Convert.ToDecimal(row.Cells["Age"].Value);

                    if (row.Cells["AverageGrade"].Value != DBNull.Value)
                        numericGrade.Value = Convert.ToDecimal(row.Cells["AverageGrade"].Value);
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Шаг 5: Проверка на дубликат через отдельный метод
            if (IsStudentExists(name))
            {
                MessageBox.Show("Студент с таким ФИО уже существует!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "INSERT INTO Students (FullName, Age, GroupName, AverageGrade) VALUES (@name, @age, @group, @grade)";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@age", (int)numericAge.Value);
                    cmd.Parameters.AddWithValue("@group", textBoxGroup.Text.Trim());
                    cmd.Parameters.AddWithValue("@grade", (double)numericGrade.Value);
                    cmd.ExecuteNonQuery();
                }

                Logger.LogInfo($"Добавлен студент: {name}"); // Шаг 9.3
                LoadData();
                buttonClear_Click(null, null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(GetSqlErrorMessage(ex), "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Ошибка SQL при добавлении студента", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Общая ошибка при добавлении", ex);
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (currentStudentId == 0)
            {
                MessageBox.Show("Выберите студента для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("ФИО не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = "UPDATE Students SET FullName = @name, Age = @age, GroupName = @group, AverageGrade = @grade WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@name", textBoxName.Text.Trim());
                    cmd.Parameters.AddWithValue("@age", (int)numericAge.Value);
                    cmd.Parameters.AddWithValue("@group", textBoxGroup.Text.Trim());
                    cmd.Parameters.AddWithValue("@grade", (double)numericGrade.Value);
                    cmd.Parameters.AddWithValue("@id", currentStudentId);

                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                Logger.LogInfo($"Обновлены данные студента ID: {currentStudentId}"); // Шаг 9.3
                LoadData();
                buttonClear_Click(null, null);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(GetSqlErrorMessage(ex), "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Ошибка SQL при обновлении", ex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.LogError("Общая ошибка при обновлении", ex);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (currentStudentId == 0)
            {
                MessageBox.Show("Выберите студента для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Вы уверены, что хотите удалить этого студента?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string deletedName = textBoxName.Text;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string sql = "DELETE FROM Students WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@id", currentStudentId);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }

                    Logger.LogInfo($"Удалён студент: {deletedName}"); // Шаг 9.3
                    LoadData();
                    buttonClear_Click(null, null);
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(GetSqlErrorMessage(ex), "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.LogError("Ошибка SQL при удалении", ex);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Logger.LogError("Общая ошибка при удалении", ex);
                }
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            textBoxGroup.Clear();
            numericAge.Value = 15;
            numericGrade.Value = 0;
            currentStudentId = 0;
            dataGridViewStudents.ClearSelection();
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV файлы (*.csv)|*.csv";
            sfd.FileName = "StudentsExport.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();
                    string[] columnNames = new string[dataGridViewStudents.Columns.Count];
                    for (int i = 0; i < dataGridViewStudents.Columns.Count; i++)
                    {
                        columnNames[i] = dataGridViewStudents.Columns[i].HeaderText;
                    }
                    sb.AppendLine(string.Join(";", columnNames));

                    foreach (DataGridViewRow row in dataGridViewStudents.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string[] cells = new string[dataGridViewStudents.Columns.Count];
                            for (int i = 0; i < dataGridViewStudents.Columns.Count; i++)
                            {
                                cells[i] = row.Cells[i].Value?.ToString() ?? "";
                            }
                            sb.AppendLine(string.Join(";", cells));
                        }
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    Logger.LogInfo($"Выполнен экспорт в CSV: {sfd.FileName}"); // Логируем экспорт
                    MessageBox.Show("Экспорт в CSV файл выполнен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message);
                    Logger.LogError("Ошибка экспорта в CSV", ex);
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            textBoxSearch.Clear();
            LoadData();
            buttonClear_Click(null, null);
            MessageBox.Show("Действие отменено, данные актуальны.", "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Шаг 9.1: Показать лог
        private void buttonShowLog_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists("errors.log"))
                {
                    Process.Start("notepad.exe", "errors.log");
                }
                else
                {
                    MessageBox.Show("Лог-файл пока пуст или не создан.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть лог: " + ex.Message);
            }
        }

        // Шаг 5: Метод проверки на дубликат
        private bool IsStudentExists(string fullName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT COUNT(*) FROM Students WHERE FullName = @name";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@name", fullName);
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("Ошибка проверки дубликата", ex);
                return false; // при ошибке — не блокируем добавление
            }
        }

        // Шаг 4: Расшифровка ошибок SQL
        private string GetSqlErrorMessage(SqlException ex)
        {
            switch (ex.Number)
            {
                case 4060:
                    return "Не удалось открыть базу данных. Проверьте, что БД StudentDB существует.";
                case 18456:
                    return "Ошибка входа. Проверьте логин и пароль.";
                case 208:
                    return "Таблица не найдена. Проверьте, что таблица Students создана.";
                case 2627:
                    return "Нарушение уникальности. Такая запись уже существует.";
                case 547:
                    return "Нарушение ограничения CHECK. Проверьте корректность данных.";
                case -2:
                    return "Превышено время ожидания. Сервер не отвечает.";
                case 53:
                    return "Не удалось подключиться к серверу. Проверьте имя сервера и сеть.";
                default:
                    return $"Ошибка SQL (код {ex.Number}): {ex.Message}";
            }
        }
    }
}