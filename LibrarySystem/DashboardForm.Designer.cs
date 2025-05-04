namespace library
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label borrowedLabel;
        private System.Windows.Forms.Label returnedLabel;
        private System.Windows.Forms.Label activeStudentsLabel;
        private System.Windows.Forms.DataVisualization.Charting.Chart statisticsChart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.borrowedLabel = new System.Windows.Forms.Label();
            this.returnedLabel = new System.Windows.Forms.Label();
            this.activeStudentsLabel = new System.Windows.Forms.Label();
            this.statisticsChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dashboardButton = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.statisticsChart)).BeginInit();
            this.SuspendLayout();
            // 
            // borrowedLabel
            // 
            this.borrowedLabel.AutoSize = true;
            this.borrowedLabel.Location = new System.Drawing.Point(45, 40);
            this.borrowedLabel.Name = "borrowedLabel";
            this.borrowedLabel.Size = new System.Drawing.Size(124, 20);
            this.borrowedLabel.TabIndex = 0;
            this.borrowedLabel.Text = "Total Borrowed: ";
            // 
            // returnedLabel
            // 
            this.returnedLabel.AutoSize = true;
            this.returnedLabel.Location = new System.Drawing.Point(45, 80);
            this.returnedLabel.Name = "returnedLabel";
            this.returnedLabel.Size = new System.Drawing.Size(123, 20);
            this.returnedLabel.TabIndex = 1;
            this.returnedLabel.Text = "Total Returned: ";
            // 
            // activeStudentsLabel
            // 
            this.activeStudentsLabel.AutoSize = true;
            this.activeStudentsLabel.Location = new System.Drawing.Point(45, 120);
            this.activeStudentsLabel.Name = "activeStudentsLabel";
            this.activeStudentsLabel.Size = new System.Drawing.Size(129, 20);
            this.activeStudentsLabel.TabIndex = 2;
            this.activeStudentsLabel.Text = "Active Students: ";
            // 
            // statisticsChart
            // 
            this.statisticsChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statisticsChart.Location = new System.Drawing.Point(45, 160);
            this.statisticsChart.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.statisticsChart.Name = "statisticsChart";
            this.statisticsChart.Size = new System.Drawing.Size(630, 320);
            this.statisticsChart.TabIndex = 3;
            this.statisticsChart.Text = "chart1";
            // 
            // dashboardButton
            // 
            this.dashboardButton.CheckedState.Parent = this.dashboardButton;
            this.dashboardButton.CustomImages.Parent = this.dashboardButton;
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.HoverState.Parent = this.dashboardButton;
            this.dashboardButton.Location = new System.Drawing.Point(546, 50);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.ShadowDecoration.Parent = this.dashboardButton;
            this.dashboardButton.Size = new System.Drawing.Size(129, 30);
            this.dashboardButton.TabIndex = 11;
            this.dashboardButton.Text = "Dashboard";
            // 
            // DashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 520);
            this.Controls.Add(this.dashboardButton);
            this.Controls.Add(this.statisticsChart);
            this.Controls.Add(this.activeStudentsLabel);
            this.Controls.Add(this.returnedLabel);
            this.Controls.Add(this.borrowedLabel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DashboardForm";
            this.Text = "Library Dashboard";
            // this.Load += new System.EventHandler(this.DashboardForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.statisticsChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Guna.UI2.WinForms.Guna2Button dashboardButton;
    }
}
