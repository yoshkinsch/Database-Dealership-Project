using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Server.InterfaceRepositories;
using Server.Models;

namespace Server.SqlRepositories
{
    public class SqlSalesPersonRepository
    {
        private readonly string connectionString;

        public SqlSalesPersonRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Method to retrieve salesperson by their ID
        public SalesPerson GetSalesPersonById(int salesPersonId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetSalesPersonById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SalesPersonId", salesPersonId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new SalesPerson(
                                reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                                reader.GetInt32(reader.GetOrdinal("DealerId")),
                                reader.GetString(reader.GetOrdinal("Username"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to retrieve all salespersons by dealer ID
        public List<SalesPerson> GetSalesPersonsByDealerId(int dealerId)
        {
            var salesPersons = new List<SalesPerson>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetSalesPersonsByDealerId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DealerId", dealerId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            salesPersons.Add(new SalesPerson(
                                reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                                dealerId,  // We already have the DealerId
                                reader.GetString(reader.GetOrdinal("Username"))
                            ));
                        }
                    }
                }
            }

            return salesPersons;
        }

        // Method to create a new salesperson
        public void CreateSalesPerson(int dealerId, string username, out int salesPersonId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.CreateSalesPerson", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@DealerId", dealerId);
                    command.Parameters.AddWithValue("@Username", username);

                    var salesPersonIdParam = new SqlParameter("@SalesPersonId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(salesPersonIdParam);

                    connection.Open();

                    command.ExecuteNonQuery();

                    salesPersonId = (int)salesPersonIdParam.Value;
                }
            }
        }

        public IReadOnlyList<SalesPerson> RetrieveAllSalesPeople()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarSales.RetrieveAllSalesPeople", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var salesPeople = new List<SalesPerson>();
                    while (reader.Read())
                    {
                        var salesPerson = new SalesPerson(
                            reader.GetInt32(reader.GetOrdinal("SalesPersonID")),
                            reader.GetInt32(reader.GetOrdinal("DealerID")),
                            reader.GetString(reader.GetOrdinal("Username"))
                        );
                        salesPeople.Add(salesPerson);
                    }
                    return salesPeople;
                }
            }
        }

        public Dictionary<string,decimal> GetTotalSalesBySalesperson()
        {
            var totalSalesList = new Dictionary<string, decimal>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.TotalSalesBySalesperson", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string spUsername = reader.GetString(reader.GetOrdinal("SalesPersonName"));
                            decimal totalSales = reader.GetDecimal(reader.GetOrdinal("TotalSales"));

                            totalSalesList.Add(spUsername, totalSales);
                        }
                    }
                }
            }

            return totalSalesList;
        }
    }

}

