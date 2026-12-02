using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Lab8_CRUD
{
    public partial class Form1 : Form
    {
        private string connectionString = @"Server=DESKTOP-3JV868R\SQLEXPRESS;Database=StudentDB;Integrated Security=True;TrustServerCertificate=True;";
        private int currentStudentId = 0;

        public Form1()
        {
            InitializeComponent();

            // Принудительно привязываем все кнопки, чтобы не было ошибок дизайнера
            this.Load += new EventHandler(Form1_Load);
            this.dataGridViewStudents.SelectionChanged += new EventHandler(dataGridViewStudents_SelectionChanged);
            this.buttonAdd.Click += new EventHandler(buttonAdd_Click);
            this.buttonUpdate.Click += new EventHandler(buttonUpdate_Click);
            this.buttonDelete.Click += new EventHandler(buttonDelete_Click);
            this.buttonClear.Click += new EventHandler(buttonClear_Click);
            this.buttonExport.Click += new EventHandler(buttonExport_Click);
            this.buttonCancel.Click += new EventHandler(buttonCancel_Click);

            // Привязка новой кнопки поиска (добавьте её на форму в конструкторе)
            this.buttonSearch.Click += new EventHandler(buttonSearch_Click);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.AllowUserToAddRows = false;
            LoadData();
        }

        // ИЗМЕНЕНИЕ 1: Метод LoadData теперь принимает необязательный параметр searchQuery для поиска
        private void LoadData(string searchQuery = "")
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql = "SELECT Id, FullName, Age, GroupName, AverageGrade FROM Students";

                    // Если введен текст для поиска, добавляем условие WHERE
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

                    // Показываем, сколько строк реально пришло из базы
                    labelStatus.Text = $"Загружено студентов из БД: {table.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        // ИЗМЕНЕНИЕ 2: Обработчик нажатия на новую кнопку поиска
        private void buttonSearch_Click(object sender, EventArgs e)
        {
            // Берем текст из поля поиска и вызываем LoadData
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

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string checkSql = "SELECT COUNT(*) FROM Students WHERE FullName = @name";
                    SqlCommand checkCmd = new SqlCommand(checkSql, connection);
                    checkCmd.Parameters.AddWithValue("@name", name);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("Студент с таким ФИО уже существует!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string sql = "INSERT INTO Students (FullName, Age, GroupName, AverageGrade) VALUES (@name, @age, @group, @grade)";
                    SqlCommand cmd = new SqlCommand(sql, connection);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@age", (int)numericAge.Value);
                    cmd.Parameters.AddWithValue("@group", textBoxGroup.Text.Trim());
                    cmd.Parameters.AddWithValue("@grade", (double)numericGrade.Value);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
                buttonClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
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
                LoadData();
                buttonClear_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления: " + ex.Message);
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
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string sql = "DELETE FROM Students WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(sql, connection);
                        cmd.Parameters.AddWithValue("@id", currentStudentId);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                    LoadData();
                    buttonClear_Click(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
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
                    MessageBox.Show("Данные успешно экспортированы!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка экспорта: " + ex.Message);
                }
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // ИЗМЕНЕНИЕ 3: Очищаем поле поиска при отмене/сбросе
            textBoxSearch.Clear();
            LoadData();
            buttonClear_Click(null, null);
            MessageBox.Show("Изменения отменены, данные перезагружены.", "Отмена", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}