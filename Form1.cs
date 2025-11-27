using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace workWithDB
{
    public partial class Form1 : Form
    {
        // 🔑 Строка подключения — прямо в коде
        private string connectionString = "server=localhost;user=your_user;password=your_password;database=library_db;";

        private int? selectedBookId = null;

        public Form1()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void LoadBooks()
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT id, title, author, genre, publication_year, is_issued FROM books";
                    var adapter = new MySqlDataAdapter(query, connection);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;

                    // Улучшим отображение "Выдана"
                    if (dataGridView1.Columns["is_issued"] != null)
                    {
                        dataGridView1.Columns["is_issued"].HeaderText = "Выдана";
                        dataGridView1.Columns["is_issued"].DefaultCellStyle.NullValue = "Нет";
                        dataGridView1.Columns["is_issued"].DefaultCellStyle.Format = "";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки книг:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"INSERT INTO books (title, author, genre, publication_year, is_issued) 
                                     VALUES (@title, @author, @genre, @year, @issued)";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@title", textBoxTitle.Text);
                        cmd.Parameters.AddWithValue("@author", textBoxAuthor.Text);
                        cmd.Parameters.AddWithValue("@genre", textBoxGenre.Text);
                        cmd.Parameters.AddWithValue("@year", int.Parse(textBoxYear.Text));
                        cmd.Parameters.AddWithValue("@issued", checkBoxIssued.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                    ClearInputs();
                    LoadBooks();
                    MessageBox.Show("Книга добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (selectedBookId == null)
            {
                MessageBox.Show("Сначала выберите книгу для редактирования.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs()) return;

            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"UPDATE books SET title=@title, author=@author, genre=@genre, 
                                     publication_year=@year, is_issued=@issued WHERE id=@id";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedBookId);
                        cmd.Parameters.AddWithValue("@title", textBoxTitle.Text);
                        cmd.Parameters.AddWithValue("@author", textBoxAuthor.Text);
                        cmd.Parameters.AddWithValue("@genre", textBoxGenre.Text);
                        cmd.Parameters.AddWithValue("@year", int.Parse(textBoxYear.Text));
                        cmd.Parameters.AddWithValue("@issued", checkBoxIssued.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                    ClearInputs();
                    selectedBookId = null;
                    LoadBooks();
                    MessageBox.Show("Книга обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (selectedBookId == null)
            {
                MessageBox.Show("Сначала выберите книгу для удаления.", "Инфо", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранную книгу?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();
                        string query = "DELETE FROM books WHERE id = @id";
                        using (var cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedBookId);
                            cmd.ExecuteNonQuery();
                        }
                        ClearInputs();
                        selectedBookId = null;
                        LoadBooks();
                        MessageBox.Show("Книга удалена.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                selectedBookId = Convert.ToInt32(row.Cells["id"].Value);
                textBoxTitle.Text = row.Cells["title"].Value?.ToString() ?? "";
                textBoxAuthor.Text = row.Cells["author"].Value?.ToString() ?? "";
                textBoxGenre.Text = row.Cells["genre"].Value?.ToString() ?? "";
                textBoxYear.Text = row.Cells["publication_year"].Value?.ToString() ?? "";
                checkBoxIssued.Checked = row.Cells["is_issued"].Value != null && Convert.ToBoolean(row.Cells["is_issued"].Value);
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(textBoxTitle.Text) || string.IsNullOrWhiteSpace(textBoxAuthor.Text))
            {
                MessageBox.Show("Поля «Название» и «Автор» обязательны.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBoxYear.Text, out int year) || year < 1000 || year > DateTime.Now.Year + 10)
            {
                MessageBox.Show($"Год должен быть числом от 1000 до {DateTime.Now.Year + 10}.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            textBoxTitle.Clear();
            textBoxAuthor.Clear();
            textBoxGenre.Clear();
            textBoxYear.Clear();
            checkBoxIssued.Checked = false;
            selectedBookId = null;
        }
    }
}