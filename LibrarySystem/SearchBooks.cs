using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static library.Login;

namespace library
{
    public partial class SearchBooks : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public SearchBooks()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadBooks(); 
        }

        // Load categories
        private void LoadCategories()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID_CATEGORIE, NOM_CATEGORIE FROM CATEGORIE";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        categoryComboBox.Items.Add(new { ID = reader["ID_CATEGORIE"], Name = reader["NOM_CATEGORIE"] });
                    }

                    categoryComboBox.DisplayMember = "Name";
                    categoryComboBox.ValueMember = "ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading categories: " + ex.Message);
                }
            }
        }

        // Load books
        private void LoadBooks()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT LIVRE.ID_LIVRE, LIVRE.TITRE, LIVRE.AUTEUR, CATEGORIE.NOM_CATEGORIE
                    FROM LIVRE
                    INNER JOIN CATEGORIE ON LIVRE.ID_CATEGORIE = CATEGORIE.ID_CATEGORIE";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    resultsDataGridView.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading books: " + ex.Message);
                }
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SearchBook();
        }

        // Back button
        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming MenuFm is the name of your home form
            MenuFm homeForm = new MenuFm();
            homeForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            homeForm.Show();
        }

        // Search books
        private void SearchBook()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT LIVRE.ID_LIVRE, LIVRE.TITRE, LIVRE.AUTEUR, CATEGORIE.NOM_CATEGORIE
                    FROM LIVRE
                    INNER JOIN CATEGORIE ON LIVRE.ID_CATEGORIE = CATEGORIE.ID_CATEGORIE
                    WHERE LIVRE.TITRE LIKE @SearchText";

                // Check if a category is selected
                if (categoryComboBox.SelectedItem != null)
                {
                    query += " AND LIVRE.ID_CATEGORIE = @CategoryID";
                }

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SearchText", "%" + searchTextBox.Text + "%");

                // Add category parameter if selected
                if (categoryComboBox.SelectedItem != null)
                {
                    command.Parameters.AddWithValue("@CategoryID", ((dynamic)categoryComboBox.SelectedItem).ID);
                }

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    resultsDataGridView.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching books: " + ex.Message);
                }
            }
            categoryComboBox.SelectedIndex = -1;
        }

        // Delete book button
        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (resultsDataGridView.SelectedRows.Count > 0)
            {
                int selectedIndex = resultsDataGridView.SelectedRows[0].Index;
                int bookId = Convert.ToInt32(resultsDataGridView.Rows[selectedIndex].Cells["ID_LIVRE"].Value);

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string bookTitle = GetBookTitle(bookId); // Get the title of the book

                    string query = "DELETE FROM LIVRE WHERE ID_LIVRE = @BookID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@BookID", bookId);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Book deleted successfully!");

                        // Reload the books
                        LoadBooks();
                        OperationLogger.LogOperation(CurrentUser.UserID, "Delete Book", $"Book '{bookTitle}' Deleted.");

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting book: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a book to delete.");
            }
        }

        // Get the title of the book
        private string GetBookTitle(int bookId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT TITRE FROM LIVRE WHERE ID_LIVRE = @ID_LIVRE";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID_LIVRE", bookId);
                    connection.Open();
                    return command.ExecuteScalar()?.ToString();
                }
            }
        }

        // Add book button
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            AddBook addbook = new AddBook();
            addbook.FormClosed += (s, args) => this.Show();
            this.Hide();
            addbook.Show();
        }

    }
}

