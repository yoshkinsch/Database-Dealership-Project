USE CarDataBase;
GO

-- Stored procedure to get an order by customer Id
CREATE OR ALTER PROCEDURE CarSales.GetOrdersByCustomerId
    @CustomerId INT
AS
BEGIN
    SELECT OrderId, CarId, SalesPersonId, SellPrice
    FROM CarSales.[Order]
    WHERE CustomerId = @CustomerId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlOrderRepository.Cs --
/*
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
*/