using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static library.Login;

namespace library
{
    public partial class SearchStudent : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public SearchStudent()
        {
            InitializeComponent();
        }

        private void Form6_Load_1(object sender, EventArgs e)
        {
            LoadAllStudents();
            InitializeSearchCriterion();
        }

        private void LoadAllStudents()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                        SELECT E.ID_ETUDIANT, E.NOM_ETUDIANT, E.PRENOM_ETUDIANT, E.TELEPHONE, F.FILIERE
                        FROM ETUDIANT E
                        JOIN FILIERE F ON E.ID_FILIERE = F.ID_FILIERE";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    studentsDataGridView.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading students: " + ex.Message);
                }
            }
        }

        private void InitializeSearchCriterion()
        {
            searchCriterionComboBox.Items.Add("Phone Number");
            searchCriterionComboBox.Items.Add("Last Name");
            searchCriterionComboBox.SelectedIndex = 0; // Default to the first item
        }

        private void searchButton_Click_1(object sender, EventArgs e)
        {
            SearchStudents();
        }

        private void SearchStudents()
        {
            string searchCriterion = searchCriterionComboBox.SelectedItem.ToString();
            string searchText = searchTextBox.Text;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM ETUDIANT WHERE ";

                if (searchCriterion == "Phone Number")
                {
                    query += "TELEPHONE LIKE @SearchText"; // Adjust column name as needed
                }
                else if (searchCriterion == "Last Name")
                {
                    query += "NOM_ETUDIANT LIKE @SearchText"; // Adjust column name as needed
                }

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@SearchText", "%" + searchText + "%");

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    studentsDataGridView.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching students: " + ex.Message);
                }
            }
            searchCriterionComboBox.SelectedIndex = -1;
        }

        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming MenuFm is the name of your home form
            MenuFm homeForm = new MenuFm();
            homeForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            homeForm.Show();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            AddStudent addStudent = new AddStudent();
            addStudent.FormClosed += (s, args) => this.Show();
            this.Hide();
            addStudent.Show();

        }
        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (studentsDataGridView.SelectedRows.Count > 0)
            {
                int selectedIndex = studentsDataGridView.SelectedRows[0].Index;
                int studentId = Convert.ToInt32(studentsDataGridView.Rows[selectedIndex].Cells["ID_ETUDIANT"].Value);

                string studentFullName = GetStudentName(studentId); 

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM ETUDIANT WHERE ID_ETUDIANT = @StudentID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@StudentID", studentId);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Student deleted successfully!");

                        // Reload the students
                        LoadAllStudents();
                        OperationLogger.LogOperation(CurrentUser.UserID, "Delete Student", $"Student {studentFullName} Deleted.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting student: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a student to delete.");
            }
        }

        private string GetStudentName(int studentId)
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

    }
}

