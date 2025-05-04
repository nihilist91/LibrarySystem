using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using Xceed.Words.NET;

namespace library
{
    public partial class ViewHistory : Form
    {
        private readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public ViewHistory()
        {
            InitializeComponent();
        }

        private void ViewHistory_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM HISTORIQUE";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                historyDataGridView.DataSource = dataTable;
            }
        }

        private void filterButton_Click(object sender, EventArgs e)
        {
            FilterHistoryByDate(startDatePicker.Value, endDatePicker.Value);
        }

        private void FilterHistoryByDate(DateTime startDate, DateTime endDate)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM HISTORIQUE WHERE OperationDate BETWEEN @StartDate AND @EndDate";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.SelectCommand.Parameters.AddWithValue("@StartDate", startDate);
                adapter.SelectCommand.Parameters.AddWithValue("@EndDate", endDate);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                historyDataGridView.DataSource = dataTable;
            }
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF files (*.pdf)|*.pdf|Excel files (*.xlsx)|*.xlsx|Word files (*.docx)|*.docx";
                saveFileDialog.Title = "Save as";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    if (filePath.EndsWith(".pdf"))
                    {
                        ExportToPDF(filePath);
                    }
                    else if (filePath.EndsWith(".xlsx"))
                    {
                        ExportToExcel(filePath);
                    }
                    else if (filePath.EndsWith(".docx"))
                    {
                        ExportToWord(filePath);
                    }
                }
            }
        }

        private void ExportToPDF(string filePath)
        {
            Document document = new Document();
            PdfWriter.GetInstance(document, new System.IO.FileStream(filePath, System.IO.FileMode.Create));

            document.Open();
            PdfPTable table = new PdfPTable(historyDataGridView.Columns.Count);

            foreach (DataGridViewColumn column in historyDataGridView.Columns)
            {
                table.AddCell(new Phrase(column.HeaderText));
            }

            foreach (DataGridViewRow row in historyDataGridView.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    table.AddCell(new Phrase(cell.Value?.ToString() ?? ""));
                }
            }

            document.Add(table);
            document.Close();

            MessageBox.Show("Data exported successfully to PDF!", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToExcel(string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("History");
                for (int i = 0; i < historyDataGridView.Columns.Count; i++)
                {
                    worksheet.Cell(1, i + 1).Value = historyDataGridView.Columns[i].HeaderText;
                }

                for (int i = 0; i < historyDataGridView.Rows.Count; i++)
                {
                    for (int j = 0; j < historyDataGridView.Columns.Count; j++)
                    {
                        worksheet.Cell(i + 2, j + 1).Value = historyDataGridView.Rows[i].Cells[j].Value?.ToString() ?? "";
                    }
                }

                workbook.SaveAs(filePath);
            }

            MessageBox.Show("Data exported successfully to Excel!", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ExportToWord(string filePath)
        {
            var doc = DocX.Create(filePath);
            var table = doc.AddTable(historyDataGridView.Rows.Count + 1, historyDataGridView.Columns.Count);

            for (int i = 0; i < historyDataGridView.Columns.Count; i++)
            {
                table.Rows[0].Cells[i].Paragraphs[0].Append(historyDataGridView.Columns[i].HeaderText);
            }

            for (int i = 0; i < historyDataGridView.Rows.Count; i++)
            {
                for (int j = 0; j < historyDataGridView.Columns.Count; j++)
                {
                    table.Rows[i + 1].Cells[j].Paragraphs[0].Append(historyDataGridView.Rows[i].Cells[j].Value?.ToString() ?? "");
                }
            }

            doc.InsertTable(table);
            doc.Save();

            MessageBox.Show("Data exported successfully to Word!", "Export Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void backButton_Click(object sender, EventArgs e)
        {

        }

        private void backButton_Click_1(object sender, EventArgs e)
        {
            // Assuming MenuFm is the name of your home form
            MenuFm homeForm = new MenuFm();
            homeForm.Show();
            this.Hide();
        }
    }
}

