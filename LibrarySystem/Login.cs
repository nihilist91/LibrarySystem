using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace library
{
    public partial class Login : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";
        
        // Define color scheme - modern gradient colors
        private Color gradientStart = Color.FromArgb(0, 180, 170);    // Teal
        private Color gradientEnd = Color.FromArgb(0, 150, 145);      // Darker teal
        private Color accentColor = Color.FromArgb(255, 64, 129);     // Pink
        private Color buttonStartColor = Color.FromArgb(126, 87, 194); // Light purple
        private Color buttonEndColor = Color.FromArgb(255, 64, 129);  // Pink
        private Color textColor = Color.FromArgb(250, 250, 250);      // White
        private Color darkTextColor = Color.FromArgb(70, 70, 70);     // Dark gray
        
        // Error label
        private Label authErrorLabel;
        
        // New password text box
        private TextBox newPasswordTextBox;
        // Panel to create a rounded border for the password textbox
        private Panel passwordContainer;

        public Login()
        {
            InitializeComponent();
            EnhanceUIWithExistingControls();
        }

        public static class CurrentUser
        {
            public static int UserID { get; set; }
        }

        private void EnhanceUIWithExistingControls()
        {
            // Set form properties
            this.Text = "Library Management System - Login";
            this.Size = new Size(850, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Style the existing gradientPanel
            if (gradientPanel != null)
            {
                // Set panel colors for gradient
                gradientPanel.FillColor = gradientStart;
                gradientPanel.FillColor2 = gradientEnd;
                gradientPanel.Width = this.ClientSize.Width / 2;
                gradientPanel.Dock = DockStyle.Left;
                
                // Create white panel for the right side
                Panel rightPanel = new Panel();
                rightPanel.Dock = DockStyle.Fill;
                rightPanel.BackColor = Color.White;
                this.Controls.Add(rightPanel);
                rightPanel.BringToFront();
                
                // Reposition and style existing controls
                if (titleLabel != null)
                {
                    gradientPanel.Controls.Add(titleLabel);
                    titleLabel.Parent = gradientPanel;
                    titleLabel.BackColor = Color.Transparent;
                    titleLabel.Text = "Library Management";
                    titleLabel.Font = new Font("Segoe UI", 22, FontStyle.Bold);
                    titleLabel.ForeColor = textColor;
                    titleLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
                    titleLabel.Location = new Point(
                        (gradientPanel.Width - titleLabel.Width) / 2,
                        120
                    );
                }
                
                // Add System subtitle under Library Management
                Label systemLabel = new Label();
                systemLabel.Text = "System";
                systemLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                systemLabel.ForeColor = textColor;
                systemLabel.BackColor = Color.Transparent;
                systemLabel.AutoSize = true;
                systemLabel.Location = new Point(
                    (gradientPanel.Width - 90) / 2,
                    titleLabel.Bottom + 10
                );
                gradientPanel.Controls.Add(systemLabel);
                
                // Add book icon
                Label iconLabel = new Label();
                iconLabel.Text = "📚";
                iconLabel.Font = new Font("Segoe UI", 48);
                iconLabel.ForeColor = textColor;
                iconLabel.BackColor = Color.Transparent;
                iconLabel.AutoSize = true;
                iconLabel.Location = new Point(
                    (gradientPanel.Width - 70) / 2,
                    systemLabel.Bottom + 30
                );
                gradientPanel.Controls.Add(iconLabel);
                
                // Move and style usernameLabel
                if (usernameLabel != null)
                {
                    // First remove from current parent
                    if (usernameLabel.Parent != null)
                        usernameLabel.Parent.Controls.Remove(usernameLabel);
                        
                    rightPanel.Controls.Add(usernameLabel);
                    usernameLabel.Text = "Username";
                    usernameLabel.Font = new Font("Segoe UI", 10);
                    usernameLabel.ForeColor = darkTextColor;
                    usernameLabel.Location = new Point(40, 160);
                    usernameLabel.AutoSize = true;
                    usernameLabel.BringToFront();
                }
                
                // Move and style passwordLabel
                if (passwordLabel != null)
                {
                    // First remove from current parent
                    if (passwordLabel.Parent != null)
                        passwordLabel.Parent.Controls.Remove(passwordLabel);
                        
                    rightPanel.Controls.Add(passwordLabel);
                    passwordLabel.Text = "Password";
                    passwordLabel.Font = new Font("Segoe UI", 10);
                    passwordLabel.ForeColor = darkTextColor;
                    passwordLabel.Location = new Point(40, 240);
                    passwordLabel.AutoSize = true;
                    passwordLabel.BringToFront();
                }
                
                // Move and style usernameTextBox
                if (usernameTextBox != null)
                {
                    // First remove from current parent
                    if (usernameTextBox.Parent != null)
                        usernameTextBox.Parent.Controls.Remove(usernameTextBox);
                        
                    rightPanel.Controls.Add(usernameTextBox);
                    usernameTextBox.Location = new Point(40, 185);
                    usernameTextBox.Size = new Size(330, 40);
                    usernameTextBox.FillColor = Color.WhiteSmoke;
                    usernameTextBox.BorderRadius = 3;
                    usernameTextBox.PlaceholderText = "Enter your username";
                    usernameTextBox.BringToFront();
                }
                
                // Create a panel container for better styling of password field
                passwordContainer = new Panel();
                passwordContainer.Size = new Size(330, 40);
                passwordContainer.Location = new Point(40, 265);
                passwordContainer.BackColor = Color.WhiteSmoke;
                passwordContainer.Paint += PasswordContainer_Paint;
                rightPanel.Controls.Add(passwordContainer);
                
                // Create a new password textbox (standard Windows Forms TextBox)
                newPasswordTextBox = new TextBox();
                newPasswordTextBox.BorderStyle = BorderStyle.None;
                newPasswordTextBox.Font = new Font("Segoe UI", 11);
                newPasswordTextBox.BackColor = Color.WhiteSmoke;
                newPasswordTextBox.UseSystemPasswordChar = true;  // This should mask the password
                newPasswordTextBox.PasswordChar = '•'; // Fallback character
                newPasswordTextBox.MaxLength = 14;
                newPasswordTextBox.Size = new Size(310, 25);
                newPasswordTextBox.Location = new Point(10, (passwordContainer.Height - newPasswordTextBox.Height) / 2);
                
                // Add a placeholder text effect
                newPasswordTextBox.Text = "Enter your password";
                newPasswordTextBox.ForeColor = Color.Gray;
                newPasswordTextBox.GotFocus += (s, e) => {
                    if (newPasswordTextBox.Text == "Enter your password")
                    {
                        newPasswordTextBox.Text = "";
                        newPasswordTextBox.ForeColor = Color.Black;
                        newPasswordTextBox.UseSystemPasswordChar = true;
                    }
                };
                newPasswordTextBox.LostFocus += (s, e) => {
                    if (string.IsNullOrWhiteSpace(newPasswordTextBox.Text))
                    {
                        newPasswordTextBox.Text = "Enter your password";
                        newPasswordTextBox.ForeColor = Color.Gray;
                        newPasswordTextBox.UseSystemPasswordChar = false;
                    }
                };
                
                passwordContainer.Controls.Add(newPasswordTextBox);
                
                // Hide the original password textbox
                if (passwordTextBox != null && passwordTextBox.Parent != null)
                {
                    passwordTextBox.Parent.Controls.Remove(passwordTextBox);
                    passwordTextBox.Visible = false;
                }
                
                // Move and style loginButton
                if (loginButton != null)
                {
                    // First remove from current parent
                    if (loginButton.Parent != null)
                        loginButton.Parent.Controls.Remove(loginButton);
                        
                    rightPanel.Controls.Add(loginButton);
                    loginButton.Location = new Point(40, 330);
                    loginButton.Size = new Size(330, 45);
                    loginButton.BorderRadius = 5;
                    loginButton.FillColor = buttonStartColor;
                    loginButton.FillColor2 = buttonEndColor;
                    loginButton.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    loginButton.Text = "Login";
                    loginButton.BringToFront();
                }
                
                // Add "Library Login" title to right panel
                Label loginLabel = new Label();
                loginLabel.Text = "Library Login";
                loginLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                loginLabel.ForeColor = gradientStart;
                loginLabel.AutoSize = true;
                loginLabel.Location = new Point(40, 80);
                rightPanel.Controls.Add(loginLabel);
                
                // Add instructions
                Label instructionsLabel = new Label();
                instructionsLabel.Text = "Please enter your credentials to continue";
                instructionsLabel.Font = new Font("Segoe UI", 9);
                instructionsLabel.ForeColor = Color.Gray;
                instructionsLabel.AutoSize = true;
                instructionsLabel.Location = new Point(40, 115);
                rightPanel.Controls.Add(instructionsLabel);
            }
        }
        
        private void PasswordContainer_Paint(object sender, PaintEventArgs e)
        {
            // Create rounded rectangle for the password container
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            
            int radius = 5; // Border radius
            RectangleF rect = new RectangleF(0, 0, passwordContainer.Width - 1, passwordContainer.Height - 1);
            GraphicsPath path = CreateRoundedRectangle(rect, radius);
            
            // Fill background
            using (SolidBrush brush = new SolidBrush(Color.WhiteSmoke))
            {
                g.FillPath(brush, path);
            }
            
            // Draw border
            using (Pen pen = new Pen(Color.LightGray, 1))
            {
                g.DrawPath(pen, path);
            }
        }
        
        private GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            
            path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
            path.AddArc(rect.Width - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
            path.AddArc(rect.Width - radius * 2, rect.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(rect.X, rect.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseAllFigures();
            
            return path;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Remove previous error label if exists
            if (authErrorLabel != null && this.Controls.Contains(authErrorLabel))
            {
                this.Controls.Remove(authErrorLabel);
            }

            string username = usernameTextBox.Text;
            
            // Use the new password textbox, checking for placeholder text
            string password = "";
            if (newPasswordTextBox != null)
            {
                password = newPasswordTextBox.Text;
                if (password == "Enter your password")
                    password = ""; // Clear placeholder text
            }
            else if (passwordTextBox != null)
            {
                password = passwordTextBox.Text;
            }

            // Basic validation
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ShowError("Please enter both username and password");
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                
                int userId;
                if (AuthenticateUser(username, password, out userId))
                {
                    CurrentUser.UserID = userId;
                    MenuFm menuFm = new MenuFm();
                    menuFm.FormClosed += (s, args) => this.Close();
                    this.Hide();
                    menuFm.Show();
                }
                else
                {
                    ShowError("Invalid username or password!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void ShowError(string message)
        {
            // Find the right panel
            Panel rightPanel = null;
            foreach (Control c in this.Controls)
            {
                if (c is Panel && c.BackColor == Color.White)
                {
                    rightPanel = c as Panel;
                    break;
                }
            }
            
            if (rightPanel == null)
            {
                // If we can't find the right panel, show a message box instead
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            authErrorLabel = new Label();
            authErrorLabel.Text = "⚠️ " + message;
            authErrorLabel.Font = new Font("Segoe UI", 9);
            authErrorLabel.ForeColor = Color.FromArgb(211, 47, 47); // Red
            authErrorLabel.AutoSize = true;
            authErrorLabel.Location = new Point(40, 290);
            rightPanel.Controls.Add(authErrorLabel);
            
            // Auto-hide after 3 seconds
            Timer timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, args) => {
                if (rightPanel.Controls.Contains(authErrorLabel))
                {
                    rightPanel.Controls.Remove(authErrorLabel);
                }
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();
        }

        private bool AuthenticateUser(string username, string password, out int userId)
        {
            bool isAuthenticated = false;
            userId = -1;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT ID_USER FROM [USER] WHERE USERNAME = @Username AND PASSWORD = @Password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    var result = command.ExecuteScalar();
                    if (result != null)
                    {
                        userId = Convert.ToInt32(result);
                        isAuthenticated = true;
                    }
                }
            }

            return isAuthenticated;
        }
    }
}