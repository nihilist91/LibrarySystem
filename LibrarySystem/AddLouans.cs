using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static library.Login;

namespace library
{
    public partial class AddLouans : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public AddLouans()
        {
            InitializeComponent();
            empruntDataGridView.CellValueChanged += new DataGridViewCellEventHandler(empruntDataGridView_CellValueChanged);
            empruntDataGridView.CurrentCellDirtyStateChanged += new EventHandler(empruntDataGridView_CurrentCellDirtyStateChanged);
        }

        private void Form7_Load_1(object sender, EventArgs e)
        {
            LoadEmprunts();
        }

        private void EmpruntDataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("An error occurred while displaying the data. Please check the data source and the DataGridView configuration.");
            e.ThrowException = false; // Suppress the default error dialog
        }

        private void LoadEmprunts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT e.ID_EMPRUNT, e.ID_Livre, e.ID_ETUDIANT, l.TITRE AS Livre, s.NOM_ETUDIANT || ' ' || s.PRENOM_ETUDIANT AS Etudiant, e.Date_Emprunt, e.Date_Retour, e.Statut " +
                               "FROM EMPRUNT e " +
                               "JOIN LIVRE l ON e.ID_Livre = l.ID_LIVRE " +
                               "JOIN ETUDIANT s ON e.ID_ETUDIANT = s.ID_ETUDIANT";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                empruntDataGridView.DataSource = dataTable;

                // Remove existing Status column if it exists
                if (empruntDataGridView.Columns.Contains("Statut"))
                {
                    empruntDataGridView.Columns.Remove("Statut");
                }

                // Add ComboBox column for Statut
                DataGridViewComboBoxColumn statusColumn = new DataGridViewComboBoxColumn();
                statusColumn.Name = "Statut";
                statusColumn.HeaderText = "Status";
                statusColumn.DataPropertyName = "Statut"; // Bind to the "Statut" field in the DataTable
                statusColumn.Items.AddRange("Borrowed", "Returned");
                empruntDataGridView.Columns.Add(statusColumn);

                // Hide the ID columns
                empruntDataGridView.Columns["ID_Livre"].Visible = false;
                empruntDataGridView.Columns["ID_ETUDIANT"].Visible = false;
            }

            // Add DataError event handler
            empruntDataGridView.DataError += EmpruntDataGridView_DataError;
        }

        private void addEmpruntButton_Click_1(object sender, EventArgs e)
        {
            // Check if book ID and student ID are empty
            if (string.IsNullOrEmpty(idLivreTextBox.Text) || string.IsNullOrEmpty(idEtudiantTextBox.Text))
            {
                MessageBox.Show("Please enter both Book ID and Student ID.");
                return;
            }

            string bookName = GetBookName(idLivreTextBox.Text);
            string studentName = GetStudentName(idEtudiantTextBox.Text);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO EMPRUNT (ID_Livre, ID_ETUDIANT, Date_Emprunt, Date_Retour, Statut)
                    VALUES (@ID_Livre, @ID_ETUDIANT, @Date_Emprunt, @Date_Retour, @Statut)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID_Livre", idLivreTextBox.Text);
                    command.Parameters.AddWithValue("@ID_ETUDIANT", idEtudiantTextBox.Text);
                    command.Parameters.AddWithValue("@Date_Emprunt", dateEmpruntDateTimePicker.Value);
                    command.Parameters.AddWithValue("@Date_Retour", dateRetourDateTimePicker.Value);
                    command.Parameters.AddWithValue("@Statut", "Borrowed"); // Set initial status as Borrowed

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Loan added successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error adding loan: " + ex.Message);
                    }
                }
            }

            LoadEmprunts(); // Refresh the DataGridView to show the new loan
            OperationLogger.LogOperation(CurrentUser.UserID, "Add Loan", $"Loan for book '{bookName}' and student '{studentName}' added.");
        }

        private string GetBookName(string bookId)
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

        private string GetStudentName(string studentId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT NOM_ETUDIANT || ' ' || PRENOM_ETUDIANT FROM ETUDIANT WHERE ID_ETUDIANT = @ID_ETUDIANT";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ID_ETUDIANT", studentId);
                    connection.Open();
                    return command.ExecuteScalar()?.ToString();
                }
            }
        }

        private void refreshButton_Click_1(object sender, EventArgs e)
        {
            LoadEmprunts(); // Refresh the DataGridView to show the latest data
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming MenuFm is the name of your home form
            MenuFm homeForm = new MenuFm();
            homeForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            homeForm.Show();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (empruntDataGridView.SelectedRows.Count > 0)
            {
                int selectedIndex = empruntDataGridView.SelectedRows[0].Index;
                int loanId = Convert.ToInt32(empruntDataGridView.Rows[selectedIndex].Cells["ID_EMPRUNT"].Value);

                // Access the hidden ID_Livre and ID_ETUDIANT columns
                int bookId = Convert.ToInt32(empruntDataGridView.Rows[selectedIndex].Cells["ID_Livre"].Value);
                int studentId = Convert.ToInt32(empruntDataGridView.Rows[selectedIndex].Cells["ID_ETUDIANT"].Value);

                string bookName = GetBookName(bookId.ToString());
                string studentName = GetStudentName(studentId.ToString());

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM EMPRUNT WHERE ID_EMPRUNT = @LoanID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@LoanID", loanId);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Loan deleted successfully!");

                        // Reload the loans
                        LoadEmprunts();
                        OperationLogger.LogOperation(CurrentUser.UserID, "Delete Loan", $"Loan for book '{bookName}' and student '{studentName}' Deleted.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting loan: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a loan to delete.");
            }
        }

        private void empruntDataGridView_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (empruntDataGridView.IsCurrentCellDirty)
            {
                empruntDataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void empruntDataGridView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == empruntDataGridView.Columns["Statut"].Index && e.RowIndex >= 0)
            {
                // Check if the cell value is not null
                if (empruntDataGridView.Rows[e.RowIndex].Cells["ID_EMPRUNT"].Value != DBNull.Value &&
                    empruntDataGridView.Rows[e.RowIndex].Cells["Statut"].Value != DBNull.Value)
                {
                    // Get the loan ID and new status
                    int loanId = Convert.ToInt32(empruntDataGridView.Rows[e.RowIndex].Cells["ID_EMPRUNT"].Value);
                    string newStatus = empruntDataGridView.Rows[e.RowIndex].Cells["Statut"].Value.ToString();

                    // Update the status in the database, and the return date if the book is returned
                    if (newStatus == "Returned")
                    {
                        UpdateLoanStatus(loanId, newStatus, DateTime.Now);
                    }
                    else
                    {
                        UpdateLoanStatus(loanId, newStatus);
                    }
                }
            }
        }

        private void UpdateLoanStatus(int loanId, string newStatus, DateTime? returnDate = null)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE EMPRUNT SET Statut = @Statut, Date_Retour = @Date_Retour WHERE ID_EMPRUNT = @LoanID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Statut", newStatus);
                    command.Parameters.AddWithValue("@LoanID", loanId);
                    command.Parameters.AddWithValue("@Date_Retour", returnDate ?? (object)DBNull.Value);

                    try
                    {
                        empruntDataGridView.DataError += EmpruntDataGridView_DataError;
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Loan status updated successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error updating loan status: " + ex.Message);
                    }
                }
            }
        }

        private void dashboardButton_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.FormClosed += (s, args) => this.Show();
            this.Hide();
            dashboard.Show();

        }
    }
}

