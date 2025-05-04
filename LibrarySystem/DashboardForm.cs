using System;
using System.Drawing;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace library
{
    public partial class DashboardForm : Form
    {
        private readonly string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";
        
        // Define color scheme
        private Color primaryColor = Color.FromArgb(25, 118, 210);
        private Color secondaryColor = Color.FromArgb(66, 165, 245); 
        private Color accentColor = Color.FromArgb(255, 171, 64);
        private Color textColor = Color.FromArgb(250, 250, 250);
        private Color bgColor = Color.FromArgb(245, 245, 245);

        // If these labels don't exist in the designer, we'll create them
        private Label statsTitle;
        private Label booksStatsLabel;
        private Label studentsStatsLabel;
        private Label borrowedStatsLabel;

        public DashboardForm()
        {
            InitializeComponent();
            EnhanceUI();
        }

        private void EnhanceUI()
        {
            // Form properties
            this.BackColor = bgColor;
            this.Text = "Dashboard";
            
            // Style existing controls
            foreach (Control control in this.Controls)
            {
                // Style buttons
                if (control is Button)
                {
                    Button button = control as Button;
                    button.FlatStyle = FlatStyle.Flat;
                    button.Font = new Font("Segoe UI", 11);
                    button.BackColor = primaryColor;
                    button.ForeColor = textColor;
                }
            }
            
            // Add a title panel
            Panel titlePanel = new Panel();
            titlePanel.Dock = DockStyle.Top;
            titlePanel.Height = 60;
            titlePanel.BackColor = primaryColor;
            
            Label titleLabel = new Label();
            titleLabel.Text = "Dashboard";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.ForeColor = textColor;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 15);
            titlePanel.Controls.Add(titleLabel);
            
            // Add refresh button to title panel
            Button refreshBtn = new Button();
            refreshBtn.Text = "Refresh";
            refreshBtn.FlatStyle = FlatStyle.Flat;
            refreshBtn.FlatAppearance.BorderSize = 0;
            refreshBtn.BackColor = secondaryColor;
            refreshBtn.ForeColor = textColor;
            refreshBtn.Size = new Size(100, 35);
            refreshBtn.Location = new Point(titlePanel.Width - 120, 12);
            refreshBtn.Click += refreshButton_Click;
            titlePanel.Controls.Add(refreshBtn);
            
            this.Controls.Add(titlePanel);
            
            // Create stats labels if they don't exist
            Panel statsPanel = new Panel();
            statsPanel.AutoSize = true;
            statsPanel.Location = new Point(20, 80);
            statsPanel.Size = new Size(this.ClientSize.Width - 40, 200);
            statsPanel.BackColor = Color.White;
            
            statsTitle = new Label();
            statsTitle.Text = "Library Statistics";
            statsTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            statsTitle.ForeColor = primaryColor;
            statsTitle.AutoSize = true;
            statsTitle.Location = new Point(15, 15);
            statsPanel.Controls.Add(statsTitle);
            
            booksStatsLabel = new Label();
            booksStatsLabel.Text = "Total Books: Loading...";
            booksStatsLabel.Font = new Font("Segoe UI", 12);
            booksStatsLabel.AutoSize = true;
            booksStatsLabel.Location = new Point(15, 50);
            statsPanel.Controls.Add(booksStatsLabel);
            
            studentsStatsLabel = new Label();
            studentsStatsLabel.Text = "Total Students: Loading...";
            studentsStatsLabel.Font = new Font("Segoe UI", 12);
            studentsStatsLabel.AutoSize = true;
            studentsStatsLabel.Location = new Point(15, 80);
            statsPanel.Controls.Add(studentsStatsLabel);
            
            borrowedStatsLabel = new Label();
            borrowedStatsLabel.Text = "Borrowed Books: Loading...";
            borrowedStatsLabel.Font = new Font("Segoe UI", 12);
            borrowedStatsLabel.AutoSize = true;
            borrowedStatsLabel.Location = new Point(15, 110);
            statsPanel.Controls.Add(borrowedStatsLabel);
            
            this.Controls.Add(statsPanel);
            
            // Add navigation buttons
            AddNavigationButtons();
        }
        
        private void AddNavigationButtons()
        {
            Panel navPanel = new Panel();
            navPanel.Dock = DockStyle.Bottom;
            navPanel.Height = 60;
            navPanel.BackColor = Color.White;
            navPanel.Padding = new Padding(10);
            
            // Create button array
            string[] buttonTexts = new string[] { "Books", "Students", "Loans", "History" };
            
            // Calculate button width
            int buttonWidth = (navPanel.Width - 50) / buttonTexts.Length;
            
            for (int i = 0; i < buttonTexts.Length; i++)
            {
                Button navButton = new Button();
                navButton.Text = buttonTexts[i];
                navButton.FlatStyle = FlatStyle.Flat;
                navButton.BackColor = secondaryColor;
                navButton.ForeColor = textColor;
                navButton.Size = new Size(buttonWidth, 40);
                navButton.Location = new Point(i * (buttonWidth + 10) + 10, 10);
                navButton.Tag = i; // Store index for click handler
                
                navButton.Click += (sender, e) => {
                    Button clickedButton = sender as Button;
                    if (clickedButton != null)
                    {
                        int buttonIndex = (int)clickedButton.Tag;
                        NavigateToForm(buttonIndex);
                    }
                };
                
                navPanel.Controls.Add(navButton);
            }
            
            this.Controls.Add(navPanel);
        }
        
        private void NavigateToForm(int index)
        {
            Form targetForm = null;
            
            switch (index)
            {
                case 0: // Books
                    targetForm = new SearchBooks();
                    break;
                case 1: // Students
                    targetForm = new SearchStudent();
                    break;
                case 2: // Loans
                    targetForm = new AddLouans();
                    break;
                case 3: // History
                    targetForm = new ViewHistory();
                    break;
            }
            
            if (targetForm != null)
            {
                targetForm.FormClosed += (s, args) => this.Show();
                this.Hide();
                targetForm.Show();
            }
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            this.Cursor = Cursors.WaitCursor;
            
            try
            {
                // Get data
                int totalBooks = 0;
                int totalStudents = 0;
                int borrowedBooks = 0;

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Get total books
                    string booksQuery = "SELECT COUNT(*) FROM LIVRE";
                    using (SqlCommand cmd = new SqlCommand(booksQuery, connection))
                    {
                        totalBooks = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                    }

                    // Get total students
                    string studentsQuery = "SELECT COUNT(*) FROM ETUDIANT";
                    using (SqlCommand cmd = new SqlCommand(studentsQuery, connection))
                    {
                        totalStudents = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                    }

                    // Get borrowed books
                    string borrowedQuery = "SELECT COUNT(*) FROM EMPRUNT WHERE Statut = 0";
                    using (SqlCommand cmd = new SqlCommand(borrowedQuery, connection))
                    {
                        borrowedBooks = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
                    }
                }

                // Update UI with stylized labels
                booksStatsLabel.Text = $"Total Books: {totalBooks}";
                studentsStatsLabel.Text = $"Total Students: {totalStudents}";
                borrowedStatsLabel.Text = $"Borrowed Books: {borrowedBooks}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard data: " + ex.Message);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}