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
    public class SqlDealerRepository : IDealerRepository
    {
        private readonly string connectionString;

        public SqlDealerRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Method to retrieve dealer by their ID
        public Dealer GetDealerById(int dealerId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetDealerById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DealerId", dealerId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dealer(
                                reader.GetInt32(reader.GetOrdinal("DealerId")),
                                reader.GetString(reader.GetOrdinal("DealerName")),
                                reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to retrieve dealer by their Name
        public Dealer GetDealerByName(string dealerName)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetDealerByName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DealerName", dealerName);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Dealer(
                                reader.GetInt32(reader.GetOrdinal("DealerId")),
                                reader.GetString(reader.GetOrdinal("DealerName")),
                                reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                                reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to create a new dealer
        public void CreateDealer(string dealerName, string address, string phoneNumber, out int dealerId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.CreateDealer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@DealerName", dealerName);
                    command.Parameters.AddWithValue("@Address", address);
                    command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

                    var dealerIdParam = new SqlParameter("@DealerId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(dealerIdParam);

                    connection.Open();

                    command.ExecuteNonQuery();

                    dealerId = (int)dealerIdParam.Value;
                }
            }
        }

        public IReadOnlyList<Dealer> RetrieveAllDealers()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarSales.RetrieveAllDealers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var dealers = new List<Dealer>();
                    while (reader.Read())
                    {
                        var dealer = new Dealer(
                            reader.GetInt32(reader.GetOrdinal("DealerID")),
                            reader.GetString(reader.GetOrdinal("DealerName")),
                            reader.GetString(reader.GetOrdinal("Address")),
                            reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
                        );
                        dealers.Add(dealer);
                    }
                    return dealers;
                }
            }
        }

        public IReadOnlyList<Order> GetOrdersByDealer(int dealerId)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarSales.GetOrdersByDealer", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add dealerId as a parameter
                command.Parameters.AddWithValue("@DealerId", dealerId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var orders = new List<Order>();

                    // Read the data and map it to Order objects
                    while (reader.Read())
                    {
                        var order = new Order(
                            reader.GetInt32(reader.GetOrdinal("OrderID")),
                            reader.GetInt32(reader.GetOrdinal("CarID")),
                            reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            reader.GetInt32(reader.GetOrdinal("SalesPersonID")),
                            reader.GetDecimal(reader.GetOrdinal("SellPrice"))
                        );

                        orders.Add(order);
                    }

                    return orders;
                }
            }
        }

        public double GetAverageMileageByDealer(int dealerId)
        {
            double averageMileage = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Prepare the SQL command to execute the stored procedure
                    using (SqlCommand cmd = new SqlCommand("AvgMileageByDealer", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@DealerID", dealerId);

                        // Execute the query and retrieve the result
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int totalMileage = reader.GetInt32(reader.GetOrdinal("TotalMileage"));
                                int carCount = reader.GetInt32(reader.GetOrdinal("CarCount"));

                                // Calculate the overall average mileage for all cars at the dealer
                                if (carCount > 0)
                                {
                                    averageMileage = totalMileage / carCount;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions (log or rethrow)
                    Console.WriteLine($"Error occurred: {ex.Message}");
                }
            }

            return averageMileage;
        }

        public Dictionary<string, int> GetTotalCarsByDealership()
        {
            // Initialize the dictionary to hold dealer names and the total car count
            Dictionary<string, int> dealerCarCounts = new Dictionary<string, int>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Prepare the SQL command to execute the stored procedure
                    using (SqlCommand cmd = new SqlCommand("TotalCarsByDealership", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Execute the query and retrieve the result
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string dealerName = reader.GetString(reader.GetOrdinal("DealerName"));
                                int totalCars = reader.GetInt32(reader.GetOrdinal("TotalCars"));

                                // Add the result to the dictionary
                                // If the dealer already exists, it will update the value (though it shouldn't happen in this context)
                                if (!dealerCarCounts.ContainsKey(dealerName))
                                {
                                    dealerCarCounts.Add(dealerName, totalCars);
                                }
                                else
                                {
                                    dealerCarCounts[dealerName] = totalCars;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions (log or rethrow)
                    Console.WriteLine($"Error occurred: {ex.Message}");
                }
            }

            return dealerCarCounts;
        }

        public Dictionary<string, decimal> GetTotalSalesByDealer()
        {
            // Create a dictionary to hold the dealer name and total sales amount
            var dealerSales = new Dictionary<string, decimal>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // Prepare the SQL command to execute the stored procedure
                    using (SqlCommand cmd = new SqlCommand("TotalSalesByDealer", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Execute the query and retrieve the result
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string dealerName = reader.GetString(reader.GetOrdinal("DealerName"));
                                decimal totalSales = reader.GetDecimal(reader.GetOrdinal("TotalSalesAmount"));

                                // Add the result to the dictionary
                                dealerSales.Add(dealerName, totalSales);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions (log or rethrow)
                    Console.WriteLine($"Error occurred: {ex.Message}");
                }
            }

            return dealerSales;
        }

        public Dictionary<string, decimal> GetAveragePriceByDealer()
        {
            var avgPricesByDealer = new Dictionary<string, decimal>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("AvgPriceByDealer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dealerName = reader["DealerName"].ToString();
                            decimal avgPrice = reader["AvgPrice"] != DBNull.Value ? Convert.ToDecimal(reader["AvgPrice"]) : 0;

                            avgPricesByDealer.Add(dealerName, avgPrice);
                        }
                    }
                }
            }

            return avgPricesByDealer;
        }

        public Dictionary<string, decimal> GetAverageMileageByModelAndDealer(int dealerId)
        {
            var modelMileageList = new Dictionary<string, decimal>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("AvgMileageByModelAndDealer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@DealerID", dealerId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string modelName = reader.GetString(reader.GetOrdinal("ModelName"));
                            decimal avgMileage = reader["AvgMileage"] != DBNull.Value ? Convert.ToDecimal(reader["AvgMileage"]) : 0;
                            modelMileageList.Add(modelName, avgMileage);
                        }
                    }
                }
            }

            return modelMileageList;
        }

    }
}
