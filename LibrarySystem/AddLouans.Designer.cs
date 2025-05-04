namespace library
{
    partial class AddLouans
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.empruntDataGridView = new Guna.UI2.WinForms.Guna2DataGridView();
            this.idLivreTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.idEtudiantTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.dateEmpruntDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.dateRetourDateTimePicker = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.statutTextBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.addEmpruntButton = new Guna.UI2.WinForms.Guna2Button();
            this.refreshButton = new Guna.UI2.WinForms.Guna2Button();
            this.backButton = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.dashboardButton = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.empruntDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // empruntDataGridView
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.empruntDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.empruntDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.empruntDataGridView.BackgroundColor = System.Drawing.Color.White;
            this.empruntDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.empruntDataGridView.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.empruntDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.empruntDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.empruntDataGridView.ColumnHeadersHeight = 34;
            this.empruntDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.empruntDataGridView.DefaultCellStyle = dataGridViewCellStyle3;
            this.empruntDataGridView.EnableHeadersVisualStyles = false;
            this.empruntDataGridView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.empruntDataGridView.Location = new System.Drawing.Point(12, 95);
            this.empruntDataGridView.Name = "empruntDataGridView";
            this.empruntDataGridView.RowHeadersVisible = false;
            this.empruntDataGridView.RowHeadersWidth = 62;
            this.empruntDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.empruntDataGridView.Size = new System.Drawing.Size(1204, 430);
            this.empruntDataGridView.TabIndex = 0;
            this.empruntDataGridView.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Default;
            this.empruntDataGridView.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.empruntDataGridView.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.empruntDataGridView.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.empruntDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.empruntDataGridView.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.empruntDataGridView.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.empruntDataGridView.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.empruntDataGridView.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.empruntDataGridView.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.empruntDataGridView.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.empruntDataGridView.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.empruntDataGridView.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.empruntDataGridView.ThemeStyle.HeaderStyle.Height = 34;
            this.empruntDataGridView.ThemeStyle.ReadOnly = false;
            this.empruntDataGridView.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.empruntDataGridView.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.empruntDataGridView.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.empruntDataGridView.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.empruntDataGridView.ThemeStyle.RowsStyle.Height = 22;
            this.empruntDataGridView.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.empruntDataGridView.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // idLivreTextBox
            // 
            this.idLivreTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.idLivreTextBox.DefaultText = "";
            this.idLivreTextBox.DisabledState.Parent = this.idLivreTextBox;
            this.idLivreTextBox.FocusedState.Parent = this.idLivreTextBox;
            this.idLivreTextBox.HoverState.Parent = this.idLivreTextBox;
            this.idLivreTextBox.Location = new System.Drawing.Point(12, 48);
            this.idLivreTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.idLivreTextBox.Name = "idLivreTextBox";
            this.idLivreTextBox.PasswordChar = '\0';
            this.idLivreTextBox.PlaceholderText = "ID Livre";
            this.idLivreTextBox.SelectedText = "";
            this.idLivreTextBox.ShadowDecoration.Parent = this.idLivreTextBox;
            this.idLivreTextBox.Size = new System.Drawing.Size(143, 36);
            this.idLivreTextBox.TabIndex = 1;
            // 
            // idEtudiantTextBox
            // 
            this.idEtudiantTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.idEtudiantTextBox.DefaultText = "";
            this.idEtudiantTextBox.DisabledState.Parent = this.idEtudiantTextBox;
            this.idEtudiantTextBox.FocusedState.Parent = this.idEtudiantTextBox;
            this.idEtudiantTextBox.HoverState.Parent = this.idEtudiantTextBox;
            this.idEtudiantTextBox.Location = new System.Drawing.Point(237, 48);
            this.idEtudiantTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.idEtudiantTextBox.Name = "idEtudiantTextBox";
            this.idEtudiantTextBox.PasswordChar = '\0';
            this.idEtudiantTextBox.PlaceholderText = "ID Etudiant";
            this.idEtudiantTextBox.SelectedText = "";
            this.idEtudiantTextBox.ShadowDecoration.Parent = this.idEtudiantTextBox;
            this.idEtudiantTextBox.Size = new System.Drawing.Size(145, 36);
            this.idEtudiantTextBox.TabIndex = 2;
            // 
            // dateEmpruntDateTimePicker
            // 
            this.dateEmpruntDateTimePicker.CheckedState.Parent = this.dateEmpruntDateTimePicker;
            this.dateEmpruntDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateEmpruntDateTimePicker.HoverState.Parent = this.dateEmpruntDateTimePicker;
            this.dateEmpruntDateTimePicker.Location = new System.Drawing.Point(684, 48);
            this.dateEmpruntDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateEmpruntDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateEmpruntDateTimePicker.Name = "dateEmpruntDateTimePicker";
            this.dateEmpruntDateTimePicker.ShadowDecoration.Parent = this.dateEmpruntDateTimePicker;
            this.dateEmpruntDateTimePicker.Size = new System.Drawing.Size(200, 36);
            this.dateEmpruntDateTimePicker.TabIndex = 3;
            this.dateEmpruntDateTimePicker.Value = new System.DateTime(2024, 5, 25, 23, 3, 47, 784);
            // 
            // dateRetourDateTimePicker
            // 
            this.dateRetourDateTimePicker.CheckedState.Parent = this.dateRetourDateTimePicker;
            this.dateRetourDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateRetourDateTimePicker.HoverState.Parent = this.dateRetourDateTimePicker;
            this.dateRetourDateTimePicker.Location = new System.Drawing.Point(900, 48);
            this.dateRetourDateTimePicker.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dateRetourDateTimePicker.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dateRetourDateTimePicker.Name = "dateRetourDateTimePicker";
            this.dateRetourDateTimePicker.ShadowDecoration.Parent = this.dateRetourDateTimePicker;
            this.dateRetourDateTimePicker.Size = new System.Drawing.Size(200, 36);
            this.dateRetourDateTimePicker.TabIndex = 4;
            this.dateRetourDateTimePicker.Value = new System.DateTime(2024, 5, 25, 23, 3, 47, 778);
            // 
            // statutTextBox
            // 
            this.statutTextBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.statutTextBox.DefaultText = "";
            this.statutTextBox.DisabledState.Parent = this.statutTextBox;
            this.statutTextBox.FocusedState.Parent = this.statutTextBox;
            this.statutTextBox.HoverState.Parent = this.statutTextBox;
            this.statutTextBox.Location = new System.Drawing.Point(1116, 48);
            this.statutTextBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.statutTextBox.Name = "statutTextBox";
            this.statutTextBox.PasswordChar = '\0';
            this.statutTextBox.PlaceholderText = "Statut";
            this.statutTextBox.SelectedText = "";
            this.statutTextBox.ShadowDecoration.Parent = this.statutTextBox;
            this.statutTextBox.Size = new System.Drawing.Size(100, 36);
            this.statutTextBox.TabIndex = 5;
            // 
            // addEmpruntButton
            // 
            this.addEmpruntButton.CheckedState.Parent = this.addEmpruntButton;
            this.addEmpruntButton.CustomImages.Parent = this.addEmpruntButton;
            this.addEmpruntButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.addEmpruntButton.ForeColor = System.Drawing.Color.White;
            this.addEmpruntButton.HoverState.Parent = this.addEmpruntButton;
            this.addEmpruntButton.Location = new System.Drawing.Point(12, 539);
            this.addEmpruntButton.Name = "addEmpruntButton";
            this.addEmpruntButton.ShadowDecoration.Parent = this.addEmpruntButton;
            this.addEmpruntButton.Size = new System.Drawing.Size(203, 38);
            this.addEmpruntButton.TabIndex = 6;
            this.addEmpruntButton.Text = "Add Louan";
            this.addEmpruntButton.Click += new System.EventHandler(this.addEmpruntButton_Click_1);
            // 
            // refreshButton
            // 
            this.refreshButton.CheckedState.Parent = this.refreshButton;
            this.refreshButton.CustomImages.Parent = this.refreshButton;
            this.refreshButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.refreshButton.ForeColor = System.Drawing.Color.White;
            this.refreshButton.HoverState.Parent = this.refreshButton;
            this.refreshButton.Location = new System.Drawing.Point(1013, 539);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.ShadowDecoration.Parent = this.refreshButton;
            this.refreshButton.Size = new System.Drawing.Size(203, 38);
            this.refreshButton.TabIndex = 7;
            this.refreshButton.Text = "Refresh";
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click_1);
            // 
            // backButton
            // 
            this.backButton.CheckedState.Parent = this.backButton;
            this.backButton.CustomImages.Parent = this.backButton;
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.backButton.ForeColor = System.Drawing.Color.White;
            this.backButton.HoverState.Parent = this.backButton;
            this.backButton.Location = new System.Drawing.Point(10, 10);
            this.backButton.Name = "backButton";
            this.backButton.ShadowDecoration.Parent = this.backButton;
            this.backButton.Size = new System.Drawing.Size(100, 30);
            this.backButton.TabIndex = 8;
            this.backButton.Text = "Back";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.CheckedState.Parent = this.guna2Button2;
            this.guna2Button2.CustomImages.Parent = this.guna2Button2;
            this.guna2Button2.FillColor = System.Drawing.Color.Red;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.HoverState.Parent = this.guna2Button2;
            this.guna2Button2.Location = new System.Drawing.Point(538, 539);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.ShadowDecoration.Parent = this.guna2Button2;
            this.guna2Button2.Size = new System.Drawing.Size(136, 38);
            this.guna2Button2.TabIndex = 9;
            this.guna2Button2.Text = "Delete";
            this.guna2Button2.Click += new System.EventHandler(this.deleteButton_Click);
            // 
            // dashboardButton
            // 
            this.dashboardButton.CheckedState.Parent = this.dashboardButton;
            this.dashboardButton.CustomImages.Parent = this.dashboardButton;
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.HoverState.Parent = this.dashboardButton;
            this.dashboardButton.Location = new System.Drawing.Point(474, 10);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.ShadowDecoration.Parent = this.dashboardButton;
            this.dashboardButton.Size = new System.Drawing.Size(129, 30);
            this.dashboardButton.TabIndex = 10;
            this.dashboardButton.Text = "Dashboard";
            this.dashboardButton.Click += new System.EventHandler(this.dashboardButton_Click);
            // 
            // AddLouans
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1252, 599);
            this.Controls.Add(this.dashboardButton);
            this.Controls.Add(this.guna2Button2);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.addEmpruntButton);
            this.Controls.Add(this.statutTextBox);
            this.Controls.Add(this.dateRetourDateTimePicker);
            this.Controls.Add(this.dateEmpruntDateTimePicker);
            this.Controls.Add(this.idEtudiantTextBox);
            this.Controls.Add(this.idLivreTextBox);
            this.Controls.Add(this.empruntDataGridView);
            this.Controls.Add(this.backButton);
            this.Name = "AddLouans";
            this.Text = "Add Louans";
            this.Load += new System.EventHandler(this.Form7_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.empruntDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2DataGridView empruntDataGridView;
        private Guna.UI2.WinForms.Guna2TextBox idLivreTextBox;
        private Guna.UI2.WinForms.Guna2TextBox idEtudiantTextBox;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateEmpruntDateTimePicker;
        private Guna.UI2.WinForms.Guna2DateTimePicker dateRetourDateTimePicker;
        private Guna.UI2.WinForms.Guna2TextBox statutTextBox;
        private Guna.UI2.WinForms.Guna2Button addEmpruntButton;
        private Guna.UI2.WinForms.Guna2Button refreshButton;
        private Guna.UI2.WinForms.Guna2Button backButton;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button dashboardButton;
    }
}
