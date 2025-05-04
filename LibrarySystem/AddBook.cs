using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using static library.Login;

namespace library
{
    public partial class AddBook : Form
    {
        // Define color scheme
        private Color primaryColor = Color.FromArgb(25, 118, 210);
        private Color secondaryColor = Color.FromArgb(66, 165, 245);
        private Color accentColor = Color.FromArgb(255, 171, 64);
        private Color textColor = Color.FromArgb(250, 250, 250);
        private Color bgColor = Color.FromArgb(245, 245, 245);
        
        // Define error message label
        private Label errorMessageLabel;
        
        // Declare the connection string as a class-level variable
        private readonly string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public AddBook()
        {
            InitializeComponent();
            EnhanceUI();
        }

        private void EnhanceUI()
        {
            // Form properties
            this.BackColor = bgColor;
            this.Text = "Add New Book";
            
            // Find and style controls
            foreach (Control control in this.Controls)
            {
                // Style TextBoxes
                if (control is TextBox)
                {
                    TextBox textBox = control as TextBox;
                    textBox.Font = new Font("Segoe UI", 11);
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }
                
                // Style ComboBox
                else if (control is ComboBox)
                {
                    ComboBox comboBox = control as ComboBox;
                    comboBox.Font = new Font("Segoe UI", 11);
                    comboBox.FlatStyle = FlatStyle.Flat;
                }
                
                // Style Buttons
                else if (control is Button)
                {
                    Button button = control as Button;
                    button.FlatStyle = FlatStyle.Flat;
                    button.Font = new Font("Segoe UI", 11);
                    button.ForeColor = textColor;
                    
                    // Main action button should be primary color
                    if (button.Text.Contains("Add") || button.Text.Contains("Save"))
                    {
                        button.BackColor = primaryColor;
                    }
                    // Back/Cancel buttons should be secondary
                    else if (button.Text.Contains("Back") || button.Text.Contains("Cancel"))
                    {
                        button.BackColor = Color.FromArgb(158, 158, 158);
                    }
                }
                
                // Style Labels
                else if (control is Label)
                {
                    Label label = control as Label;
                    label.Font = new Font("Segoe UI", 10);
                    label.ForeColor = Color.FromArgb(70, 70, 70);
                }
            }
            
            // Add a header if it doesn't exist
            if (!this.Controls.ContainsKey("headerLabel"))
            {
                Label headerLabel = new Label();
                headerLabel.Name = "headerLabel";
                headerLabel.Text = "Add New Book";
                headerLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                headerLabel.ForeColor = primaryColor;
                headerLabel.AutoSize = true;
                headerLabel.Location = new Point(20, 20);
                this.Controls.Add(headerLabel);
                headerLabel.BringToFront();
            }
            
            // Create error message label for validation
            errorMessageLabel = new Label();
            errorMessageLabel.AutoSize = true;
            errorMessageLabel.Font = new Font("Segoe UI", 9);
            errorMessageLabel.ForeColor = Color.FromArgb(211, 47, 47);
            errorMessageLabel.Visible = false;
            errorMessageLabel.Location = new Point(20, this.ClientSize.Height - 50);
            this.Controls.Add(errorMessageLabel);
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            
            try
            {
                // Use the class-level connection string
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "SELECT ID_CATEGORIE, NOM_CATEGORIE FROM CATEGORIE";
                    SqlCommand command = new SqlCommand(query, connection);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    guna2ComboBox1.Items.Clear();
                    
                    while (reader.Read())
                    {
                        int id = reader.GetInt32(0);
                        string name = reader.GetString(1);
                        
                        guna2ComboBox1.Items.Add(new { ID = reader["ID_CATEGORIE"], Name = reader["NOM_CATEGORIE"] });
                    }

                    guna2ComboBox1.DisplayMember = "Name";
                    guna2ComboBox1.ValueMember = "ID";
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading categories: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // Define the backButton_Click method
        private void backButton_Click(object sender, EventArgs e)
        {
            // Assuming SearchBooks is the name of your home form
            SearchBooks books = new SearchBooks();
            books.FormClosed += (s, args) => this.Show();
            this.Hide();
            books.Show();
        }

        private void AddBookButton(object sender, EventArgs e)
        {
            // Hide previous error if any
            errorMessageLabel.Visible = false;
            
            // Check if any of the fields are empty
            if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text) || guna2ComboBox1.SelectedItem == null)
            {
                ShowError("Please enter book title, author, and select a category.");
                return;
            }
            
            this.Cursor = Cursors.WaitCursor;
            
            try
            {
                string BookName = guna2TextBox1.Text;
                string Author = guna2TextBox2.Text;
                // Use the class-level connection string
                string insertQuery = "INSERT INTO LIVRE (TITRE, AUTEUR, ID_CATEGORIE) VALUES (@TITRE, @AUTEUR, @ID_CATEGORIE)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(insertQuery, connection))
                    {
                        // Add parameters to the SqlCommand
                        command.Parameters.AddWithValue("@TITRE", guna2TextBox1.Text);
                        command.Parameters.AddWithValue("@AUTEUR", guna2TextBox2.Text);
                        command.Parameters.AddWithValue("@ID_CATEGORIE", ((dynamic)guna2ComboBox1.SelectedItem).ID);

                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Book added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            OperationLogger.LogOperation(CurrentUser.UserID, "Add Book", $"Book Name: {BookName}, Author: '{Author}' Added.");
                            
                            // Reset form
                            guna2TextBox1.Text = "";
                            guna2TextBox2.Text = "";
                            guna2ComboBox1.SelectedIndex = -1;
                        }
                        else
                        {
                            ShowError("Failed to add the book.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("Error: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }
        
        private void ShowError(string message)
        {
            errorMessageLabel.Text = message;
            errorMessageLabel.Visible = true;
            
            // Auto-hide after 5 seconds
            Timer timer = new Timer();
            timer.Interval = 5000;
            timer.Tick += (s, e) => {
                errorMessageLabel.Visible = false;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}