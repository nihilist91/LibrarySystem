using Guna.UI2.WinForms;
using Guna.UI2.WinForms.Suite;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static library.Login;

namespace library
{
    public partial class AddStudent : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public AddStudent()
        {
            InitializeComponent();
            FILIERE();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
           
            // Any initialization code
        }

        private void FILIERE()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID_FILIERE, FILIERE FROM FILIERE";
                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        guna2ComboBox1.Items.Add(new { ID = reader["ID_FILIERE"], Name = reader["FILIERE"] });
                    }

                    guna2ComboBox1.DisplayMember = "Name";
                    guna2ComboBox1.ValueMember = "ID";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading FILIERES: " + ex.Message);
                }
            }
        }


        private void buttonAddEtudiant_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nomTextBox.Text) || string.IsNullOrWhiteSpace(prenomTextBox.Text) || string.IsNullOrWhiteSpace(telephoneTextBox.Text))
            {
                MessageBox.Show("Please enter Last Name, First Name, and Phone Number for this Student.");
                return;
            }

            string insertQuery = "INSERT INTO ETUDIANT (NOM_ETUDIANT, PRENOM_ETUDIANT,ID_FILIERE ,TELEPHONE) VALUES (@NOM_ETUDIANT, @PRENOM_ETUDIANT,@ID_FILIERE, @TELEPHONE)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@NOM_ETUDIANT", nomTextBox.Text);
                    command.Parameters.AddWithValue("@PRENOM_ETUDIANT", prenomTextBox.Text);
                    command.Parameters.AddWithValue("@ID_FILIERE", ((dynamic)guna2ComboBox1.SelectedItem).ID);
                    command.Parameters.AddWithValue("@TELEPHONE", telephoneTextBox.Text);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student added successfully!");
                            OperationLogger.LogOperation(CurrentUser.UserID, "Add Student", $"Student {nomTextBox.Text} {prenomTextBox.Text} added.");
                            AddStudent student = new AddStudent();
                            student.FormClosed += (s, args) => this.Show();
                            NavigateToSearchStudent();
                        }
                        else
                        {
                            MessageBox.Show("Failed to add the student.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void NavigateToSearchStudent()
        {
            SearchStudent student = new SearchStudent();
            student.FormClosed += (s, args) => this.Show();
            this.Hide();
            student.Show();
        }
    }
}

