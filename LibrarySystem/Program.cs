using System;
using System.IO;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace library
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Initialize SQL Server database if needed
            InitializeSQLServerDatabase();
            
            Application.Run(new MenuFm());
        }
        
        private static void InitializeSQLServerDatabase()
        {
            string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=master;Integrated Security=True";
            string dbName = "bibliotheque";
            
            try
            {
                // First check if database exists
                bool dbExists = false;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand($"SELECT database_id FROM sys.databases WHERE Name = '{dbName}'", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        dbExists = (result != null);
                    }
                }
                
                // If database doesn't exist, create it
                if (!dbExists)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand($"CREATE DATABASE {dbName}", conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    
                    // Now create tables in the new database
                    connectionString = $"Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog={dbName};Integrated Security=True";
                    
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand())
                        {
                            cmd.Connection = conn;
                            
                            // Create tables and insert initial data
                            cmd.CommandText = @"
                            IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'USER')
                            BEGIN
                                CREATE TABLE [USER] (ID_USER INT PRIMARY KEY IDENTITY(1,1), USERNAME NVARCHAR(50) NOT NULL, PASSWORD NVARCHAR(50) NOT NULL);
                                INSERT INTO [USER] VALUES('admin', 'admin');
                                
                                CREATE TABLE CATEGORIE (ID_CATEGORIE INT PRIMARY KEY IDENTITY(1,1), NOM_CATEGORIE NVARCHAR(100));
                                INSERT INTO CATEGORIE VALUES('Roman');
                                INSERT INTO CATEGORIE VALUES('Science Fiction');
                                INSERT INTO CATEGORIE VALUES('Thriller');
                                INSERT INTO CATEGORIE VALUES('Mystery');
                                
                                CREATE TABLE LIVRE (ID_LIVRE INT PRIMARY KEY IDENTITY(1,1), TITRE NVARCHAR(200), AUTEUR NVARCHAR(100), ID_CATEGORIE INT);
                                INSERT INTO LIVRE VALUES('The Great Gatsby', 'F. Scott Fitzgerald', 1);
                                INSERT INTO LIVRE VALUES('To Kill a Mockingbird', 'Harper Lee', 4);
                                INSERT INTO LIVRE VALUES('1984', 'George Orwell', 3);
                                
                                CREATE TABLE FILIERE (ID_FILIERE INT PRIMARY KEY IDENTITY(1,1), FILIERE NVARCHAR(100));
                                INSERT INTO FILIERE VALUES('CPI');
                                INSERT INTO FILIERE VALUES('Génie informatique');
                                INSERT INTO FILIERE VALUES('Informatique et Gestion');
                                
                                CREATE TABLE ETUDIANT (ID_ETUDIANT INT PRIMARY KEY IDENTITY(1,1), ID_FILIERE INT, NOM_ETUDIANT NVARCHAR(100), PRENOM_ETUDIANT NVARCHAR(100), TELEPHONE NVARCHAR(20));
                                INSERT INTO ETUDIANT VALUES(NULL, 'John', 'Doe', '1234567890');
                                
                                CREATE TABLE EMPRUNT (ID_EMPRUNT INT PRIMARY KEY IDENTITY(1,1), ID_Livre INT, ID_ETUDIANT INT, Date_Emprunt NVARCHAR(50), Date_Retour NVARCHAR(50), Statut INT);
                                
                                CREATE TABLE historique (ID INT PRIMARY KEY IDENTITY(1,1), UserID INT, Operation NVARCHAR(200), OperationDate NVARCHAR(50), Details NVARCHAR(MAX));
                            END";
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}");
            }
        }
    }
}
