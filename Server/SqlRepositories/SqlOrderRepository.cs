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
    public class SqlOrderRepository : IOrderRepository
    {
        private readonly string connectionString;

        public SqlOrderRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Method to retrieve order by its ID
        public Order GetOrderById(int orderId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetOrderById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderId", orderId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Order(
                                reader.GetInt32(reader.GetOrdinal("OrderId")),
                                reader.GetInt32(reader.GetOrdinal("CarId")),
                                reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                                reader.GetDecimal(reader.GetOrdinal("SellPrice"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to retrieve all orders by customer ID
        public List<Order> GetOrdersByCustomerId(int customerId)
        {
            var orders = new List<Order>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetOrdersByCustomerId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order(
                                reader.GetInt32(reader.GetOrdinal("OrderId")),
                                reader.GetInt32(reader.GetOrdinal("CarId")),
                                customerId,  // We already have the CustomerId
                                reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                                reader.GetDecimal(reader.GetOrdinal("SellPrice"))
                            ));
                        }
                    }
                }
            }

            return orders;
        }

        // Method to create a new order
        public void CreateOrder(int carId, int customerId, int salesPersonId, decimal sellPrice, out int orderId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.CreateOrder", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@CarId", carId);
                    command.Parameters.AddWithValue("@CustomerId", customerId);
                    command.Parameters.AddWithValue("@SalesPersonId", salesPersonId);
                    command.Parameters.AddWithValue("@SellPrice", sellPrice);

                    var orderIdParam = new SqlParameter("@OrderId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(orderIdParam);

                    connection.Open();

                    command.ExecuteNonQuery();

                    orderId = (int)orderIdParam.Value;
                }
            }
        }

        public IReadOnlyList<Order> RetrieveAllOrders()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarSales.RetrieveAllOrders", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var orders = new List<Order>();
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

    }
}
