using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace library
{
    public partial class MenuFm : Form
    {
        // Define color scheme - modern colors to match the login form
        private Color primaryColor = Color.FromArgb(0, 120, 215);     // Microsoft blue
        private Color darkPrimaryColor = Color.FromArgb(0, 90, 158);  // Darker blue for active items
        private Color accentColor = Color.FromArgb(255, 64, 129);     // Pink accent
        private Color lightAccentColor = Color.FromArgb(3, 169, 244); // Light blue accent
        private Color greenAccentColor = Color.FromArgb(0, 150, 136); // Teal accent
        private Color orangeAccentColor = Color.FromArgb(255, 152, 0); // Orange accent
        private Color purpleAccentColor = Color.FromArgb(156, 39, 176); // Purple accent
        private Color textColor = Color.FromArgb(250, 250, 250);      // White
        private Color darkTextColor = Color.FromArgb(60, 60, 60);     // Dark gray for content text
        private Color bgColor = Color.FromArgb(245, 245, 245);        // Light gray
        private Color cardColor = Color.White;                        // White for cards
        
        private Button activeButton;
        private Panel dashboardPanel;

        public MenuFm()
        {
            InitializeComponent();
            CreateModernMenu();
        }

        private void CreateModernMenu()
        {
            // Enable Double‑Buffering for smooth drawing
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                        ControlStyles.OptimizedDoubleBuffer |
                        ControlStyles.UserPaint, true);

            // Form basics
            this.Size = new Size(1300, 700);
            this.BackColor = bgColor;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Sidebar
            var sidebar = new Panel {
                Width = 240,
                Dock = DockStyle.Left,
                BackColor = primaryColor
            };
            this.Controls.Add(sidebar);

            // Logo
            var logo = new Label {
                Text = "Library System",
                Dock = DockStyle.Top,
                Height = 70,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = darkPrimaryColor
            };
            sidebar.Controls.Add(logo);

            // Menu buttons container
            var navContainer = new FlowLayoutPanel {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 10),
                AutoScroll = true
            };
            sidebar.Controls.Add(navContainer);

            string[] names  = { "Dashboard", "Search Books", "Add Book", "Search Students", "Add Student", "Manage Loans", "History" };
            string[] icons  = { "📊",       "🔍",          "📕",       "👥",             "➕",           "📖",           "📅" };
            string[] events = { "dashboard", "book",      "addbook", "student",        "addstudent",  "emprunt",      "history" };
            for (int i = 0; i < names.Length; i++)
            {
                // Capture the current index in local variables for use in the closure
                string name = names[i];
                string eventName = events[i];
                
                var btn = new Button {
                    Text = $"{icons[i]}  {names[i]}",
                    Height = 45,
                    Width  = sidebar.Width - 20,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 11),
                    ForeColor = textColor,
                    BackColor = primaryColor,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(20, 0, 0, 0),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(10, 2, 10, 2),
                    Name = events[i] + "_btn"
                };
                btn.FlatAppearance.BorderSize = 0;
                // Hover
                btn.MouseEnter += (s,e) => { if (activeButton != btn) btn.BackColor = darkPrimaryColor; };
                btn.MouseLeave += (s,e) => { if (activeButton != btn) btn.BackColor = primaryColor; };
                // Click hook
                btn.Click += (s,e) => {
                    ActivateButton(btn);
                    switch(eventName) // Use the captured variable instead of events[i]
                    {
                        case "dashboard": dashboardPanel.BringToFront(); break;
                        case "book":      book_Click(s,e); break;
                        case "addbook":   addbook_Click(s,e); break;
                        case "student":   guna2CircleButton1_Click(s,e); break;
                        case "addstudent":addstudent_Click(s,e); break;
                        case "emprunt":   emprunt_Click(s,e); break;
                        case "history":   history_Click(s,e); break;
                    }
                };
                navContainer.Controls.Add(btn);
                if (i == 0) ActivateButton(btn);
            }

            // Logout
            var logout = new Button {
                Text = "Logout",
                Dock = DockStyle.Bottom,
                Height = 50,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11),
                ForeColor = textColor,
                BackColor = Color.FromArgb(211, 47, 47),
                Cursor = Cursors.Hand
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.Click += logoutButton_Click;
            sidebar.Controls.Add(logout);

            // Content Area
            var content = new Panel {
                Dock = DockStyle.Fill,
                BackColor = bgColor
            };
            this.Controls.Add(content);

            // Header
            var header = new Panel {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.White
            };
            header.Paint += (s,e) => ControlPaint.DrawBorder(e.Graphics, header.ClientRectangle,
                                Color.FromArgb(220, 220, 220), 0, ButtonBorderStyle.Solid,
                                Color.FromArgb(220, 220, 220), 0, ButtonBorderStyle.Solid,
                                Color.FromArgb(220, 220, 220), 1, ButtonBorderStyle.Solid,
                                Color.FromArgb(220, 220, 220), 0, ButtonBorderStyle.Solid);
            content.Controls.Add(header);

            var title = new Label {
                Text = "Library Management System",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = darkTextColor,
                AutoSize = true,
                Location = new Point(20, 16)
            };
            header.Controls.Add(title);

            var dateLbl = new Label {
                Text = DateTime.Now.ToString("dddd, MMMM d, yyyy"),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = true
            };
            dateLbl.Location = new Point(header.Width - dateLbl.Width - 20, 20);
            header.Controls.Add(dateLbl);
            header.Resize += (s,e) => dateLbl.Location = new Point(header.Width - dateLbl.Width - 20, 20);

            // Dashboard Panel (cards)
            dashboardPanel = new Panel {
                Dock = DockStyle.Fill,
                BackColor = bgColor
            };
            content.Controls.Add(dashboardPanel);
            dashboardPanel.BringToFront();

            var table = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(30),
                AutoScroll = true
            };
            for (int c = 0; c < 3; c++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            for (int r = 0; r < 2; r++) table.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            dashboardPanel.Controls.Add(table);

            // Card factory
            Action<string,string,string,Color> addCard = (t, d, icon, accent) => {
                var card = new Panel { Margin = new Padding(10), BackColor = cardColor, Height = 180, Width = 300, Cursor = Cursors.Hand };
                card.Paint += (s,e) => {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var rect = new Rectangle(0,0,card.Width-1,card.Height-1);
                    using (var path = CreateRoundedRectangle(rect, 8))
                    using (var brush = new SolidBrush(cardColor))
                    using (var pen   = new Pen(Color.FromArgb(230,230,230),1))
                    {
                        e.Graphics.FillPath(brush, path);
                        e.Graphics.DrawPath(pen, path);
                        using (var shadow = new SolidBrush(Color.FromArgb(20,0,0,0)))
                            e.Graphics.FillRectangle(shadow, 3, 3, card.Width, card.Height);
                    }
                };
                // accent bar
                var bar = new Panel { Height = 5, Dock = DockStyle.Top, BackColor = accent };
                card.Controls.Add(bar);
                // icon circle
                var icoCt = new Panel { Size = new Size(50,50), Location=new Point(20,25) };
                icoCt.Paint += (s,e) => {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var b = new SolidBrush(Color.FromArgb(20,accent.R,accent.G,accent.B)))
                        e.Graphics.FillEllipse(b,0,0,50,50);
                };
                card.Controls.Add(icoCt);
                var ico = new Label { Text = icon, Font=new Font("Segoe UI",20), ForeColor=accent, AutoSize=true, Location=new Point(12,8) };
                icoCt.Controls.Add(ico);
                // title & desc
                var lbl = new Label { Text=t, Font=new Font("Segoe UI",14,FontStyle.Bold), ForeColor=darkTextColor, AutoSize=true, Location=new Point(20,90) };
                card.Controls.Add(lbl);
                var desc = new Label { Text=d, Font=new Font("Segoe UI",9), ForeColor=Color.Gray, MaximumSize=new Size(260,0), AutoSize=true, Location=new Point(20,125) };
                card.Controls.Add(desc);

                // Capture the card title in a local variable
                string cardTitle = t;
                
                // Add hover effect
                card.MouseEnter += (s,e) => { card.BackColor = Color.FromArgb(250, 250, 250); };
                card.MouseLeave += (s,e) => { card.BackColor = cardColor; };
                
                // click - make the whole card and all its controls clickable
                EventHandler clickHandler = (s,e) => {
                    switch(cardTitle)
                    {
                        case "Manage Books":      book_Click(s,e); break;
                        case "Manage Students":   guna2CircleButton1_Click(s,e); break;
                        case "Book Loans":        emprunt_Click(s,e); break;
                        case "View History":      history_Click(s,e); break;
                        case "Settings":          MessageBox.Show("Setup not ready", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information); break;
                        case "Reports":           MessageBox.Show("Reports not ready", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information); break;
                    }
                };
                
                // Add click handler to the card and all its child controls
                card.Click += clickHandler;
                foreach (Control control in card.Controls)
                {
                    control.Click += clickHandler;
                    // Also add to deeper nested controls
                    foreach (Control nestedControl in control.Controls)
                    {
                        nestedControl.Click += clickHandler;
                    }
                }
                
                table.Controls.Add(card);
            };

            addCard("Manage Books",    "Search, add, edit, and delete books.",   "📚", lightAccentColor);
            addCard("Manage Students", "Register students and manage profiles.",  "👥", greenAccentColor);
            addCard("Book Loans",      "Issue books and manage returns.",         "📖", orangeAccentColor);
            addCard("View History",    "Check loan history and generate reports.","📊", purpleAccentColor);
            addCard("Settings",        "Configure system settings and access.",  "⚙️", accentColor);
            addCard("Reports",         "Generate and export various reports.",   "📝", Color.FromArgb(233, 30, 99));

            // Footer
            var footer = new Panel {
                Dock = DockStyle.Bottom,
                Height = 40,
                BackColor = Color.White
            };
            footer.Paint += (s,e) => ControlPaint.DrawBorder(e.Graphics, footer.ClientRectangle,
                                Color.FromArgb(220,220,220), 1, ButtonBorderStyle.Solid, 
                                Color.Transparent, 0, ButtonBorderStyle.None, 
                                Color.Transparent, 0, ButtonBorderStyle.None, 
                                Color.Transparent, 0, ButtonBorderStyle.None);
            var fLbl = new Label {
                Text = $"© {DateTime.Now.Year} Library Management System",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(20, 12)
            };
            footer.Controls.Add(fLbl);
            dashboardPanel.Controls.Add(footer);
        }


        private Button FindButtonByName(Control parent, string name)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button && control.Name == name)
                {
                    return control as Button;
                }
                
                if (control.Controls.Count > 0)
                {
                    Button found = FindButtonByName(control, name);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }
            
            return null;
        }

        private void CreateFeatureCard(string title, string description, string icon, 
            int colIndex, int rowIndex, Panel parent, Color cardAccentColor, 
            int cardWidth, int cardHeight, int horizontalGap, int verticalGap)
        {
            // Calculate position based on grid layout
            int x = colIndex * (cardWidth + horizontalGap);
            int y = rowIndex * (cardHeight + verticalGap);
            
            Panel card = new Panel();
            card.Size = new Size(cardWidth, cardHeight);
            card.Location = new Point(x, y);
            card.BackColor = cardColor;
            card.Cursor = Cursors.Hand;
            
            // Add shadow and rounded corner effect
            card.Paint += (s, e) => {
                // Create rounded rectangle
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                
                int radius = 8; // Border radius
                RectangleF rect = new RectangleF(0, 0, card.Width - 1, card.Height - 1);
                GraphicsPath path = CreateRoundedRectangle(rect, radius);
                
                // Draw shadow
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(shadowBrush, new Rectangle(3, 3, card.Width, card.Height));
                }
                
                // Fill background
                using (SolidBrush brush = new SolidBrush(cardColor))
                {
                    g.FillPath(brush, path);
                }
                
                // Draw border
                using (Pen pen = new Pen(Color.FromArgb(230, 230, 230), 1))
                {
                    g.DrawPath(pen, path);
                }
            };
            
            // Add a small colored accent bar at the top
            Panel accentBar = new Panel();
            accentBar.Size = new Size(card.Width, 5);
            accentBar.Location = new Point(0, 0);
            accentBar.BackColor = cardAccentColor;
            card.Controls.Add(accentBar);
            
            // Add icon with colored circle background
            Panel iconCircle = new Panel();
            iconCircle.Size = new Size(50, 50);
            iconCircle.Location = new Point(20, 25);
            iconCircle.BackColor = Color.Transparent;
            iconCircle.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(20, cardAccentColor.R, cardAccentColor.G, cardAccentColor.B)))
                {
                    e.Graphics.FillEllipse(brush, 0, 0, 50, 50);
                }
            };
            card.Controls.Add(iconCircle);
            
            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Font = new Font("Segoe UI", 20);
            iconLabel.ForeColor = cardAccentColor;
            iconLabel.AutoSize = true;
            iconLabel.BackColor = Color.Transparent;
            iconLabel.Location = new Point(12, 8);
            iconCircle.Controls.Add(iconLabel);
            
            // Add title
            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            titleLabel.ForeColor = darkTextColor;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 90);
            card.Controls.Add(titleLabel);
            
            // Add description
            Label descLabel = new Label();
            descLabel.Text = description;
            descLabel.Font = new Font("Segoe UI", 9);
            descLabel.ForeColor = Color.Gray;
            descLabel.Size = new Size(cardWidth - 40, 50);
            descLabel.Location = new Point(20, 125);
            card.Controls.Add(descLabel);
            
            // Add the card to the parent
            parent.Controls.Add(card);
            
            // Handle click based on title
            card.Click += (s, e) => {
                switch (title)
                {
                    case "Manage Books":
                        book_Click(s, e);
                        break;
                    case "Manage Students":
                        guna2CircleButton1_Click(s, e);
                        break;
                    case "Book Loans":
                        emprunt_Click(s, e);
                        break;
                    case "View History":
                        history_Click(s, e);
                        break;
                    case "Settings":
                        // If you have settings functionality
                        MessageBox.Show("Settings feature not implemented yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                    case "Reports":
                        // If you have reports functionality
                        MessageBox.Show("Reports feature not implemented yet.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        break;
                }
            };
            
            // Add hover effect
            card.MouseEnter += (s, e) => {
                card.BackColor = Color.FromArgb(250, 250, 250);
            };
            
            card.MouseLeave += (s, e) => {
                card.BackColor = cardColor;
            };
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

        private void CreateNavButton(string text, string name, string icon, Panel parent, int position, int startY)
        {
            int buttonHeight = 45;
            int buttonSpacing = 2;
            int yPosition = startY + ((buttonHeight + buttonSpacing) * position);
            
            Button btn = new Button();
            btn.Text = $"{icon}  {text}";
            btn.Name = name + "_btn";
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Size = new Size(parent.Width, buttonHeight);
            btn.Location = new Point(0, yPosition);
            btn.Font = new Font("Segoe UI", 11);
            btn.ForeColor = textColor;
            btn.BackColor = primaryColor;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(20, 0, 0, 0);
            btn.Cursor = Cursors.Hand;

            // Add hover effect
            btn.MouseEnter += (s, e) => {
                if (activeButton != btn)
                    btn.BackColor = Color.FromArgb(30, 128, 220);
            };
            btn.MouseLeave += (s, e) => {
                if (activeButton != btn)
                    btn.BackColor = primaryColor;
            };

            // Map existing click handlers
            switch (name)
            {
                case "dashboard":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        // We now show the dashboard panel in the content area
                        dashboardPanel.Visible = true;
                    };
                    break;
                case "book":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        book_Click(s, e);
                    };
                    break;
                case "student":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        guna2CircleButton1_Click(s, e);
                    };
                    break;
                case "emprunt":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        emprunt_Click(s, e);
                    };
                    break;
                case "addbook":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        addbook_Click(s, e);
                    };
                    break;
                case "addstudent":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        addstudent_Click(s, e);
                    };
                    break;
                case "history":
                    btn.Click += (s, e) => {
                        ActivateButton(btn);
                        history_Click(s, e);
                    };
                    break;
            }

            parent.Controls.Add(btn);
        }

        private void ActivateButton(Button btn)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = primaryColor;
            }
            btn.BackColor = darkPrimaryColor;
            activeButton = btn;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason != CloseReason.WindowsShutDown)
            {
                Application.Exit();
            }
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            SearchStudent searchStudent = new SearchStudent();
            searchStudent.FormClosed += (s, args) => this.Show();
            this.Hide();
            searchStudent.Show();
        }

        private void book_Click(object sender, EventArgs e)
        {
            SearchBooks searchBooks = new SearchBooks();
            searchBooks.FormClosed += (s, args) => this.Show();
            this.Hide();
            searchBooks.Show();
        }

        private void emprunt_Click(object sender, EventArgs e)
        {
            AddLouans addLouans = new AddLouans();
            addLouans.FormClosed += (s, args) => this.Show();
            this.Hide();
            addLouans.Show();
        }

        private void addbook_Click(object sender, EventArgs e)
        {
            AddBook addBook = new AddBook();
            addBook.FormClosed += (s, args) => this.Show();
            this.Hide();
            addBook.Show();
        }

        private void addstudent_Click(object sender, EventArgs e)
        {
            AddStudent addStudent = new AddStudent();
            addStudent.FormClosed += (s, args) => this.Show();
            this.Hide();
            addStudent.Show();
        }

        private void history_Click(object sender, EventArgs e)
        {
            ViewHistory history = new ViewHistory();
            history.FormClosed += (s, args) => this.Show();
            this.Hide();
            history.Show();
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.FormClosed += (s, args) => this.Close();
            this.Hide();
            loginForm.Show();
        }
    }
}
