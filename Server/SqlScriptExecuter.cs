using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public static class SqlScriptExecutor
    {
        private static readonly string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static void ExecuteSqlFile(string filePath)
        {
            string script = File.ReadAllText(filePath);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(script, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void InitializeDatabase()
        {
            // Example: Execute all SQL scripts in the Tables folder
            string[] tableScripts = Directory.GetFiles(@"Sql\Tables", "*.sql");

            foreach (string script in tableScripts)
            {
                ExecuteSqlFile(script);
            }

            // Example: Insert sample data
            ExecuteSqlFile(@"Sql\Data\InsertSampleData.sql");
        }
    }
}
