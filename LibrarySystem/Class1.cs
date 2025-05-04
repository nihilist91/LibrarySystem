using System;
using System.Data.SqlClient;

namespace library
{
    public static class OperationLogger
    {
        private static readonly string connectionString = "Data Source=NIHILIST\\SQLEXPRESS;Initial Catalog=bibliotheque;Integrated Security=True";

        public static void LogOperation(int userId, string operation, string details)
        {
            string logQuery = "INSERT INTO historique (UserID, Operation, OperationDate, Details) VALUES (@UserID, @Operation, @OperationDate, @Details)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(logQuery, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);
                    command.Parameters.AddWithValue("@Operation", operation);
                    command.Parameters.AddWithValue("@OperationDate", DateTime.Now);
                    command.Parameters.AddWithValue("@Details", details);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
