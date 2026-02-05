USE CarDataBase;
GO

-- Stored procedure to get an order by order Id
CREATE OR ALTER PROCEDURE CarSales.GetOrderById
    @OrderId INT
AS
BEGIN
    SELECT OrderId, CarId, CustomerId, SalesPersonId, SellPrice
    FROM CarSales.[Order]
    WHERE OrderId = @OrderId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlOrderRepository.Cs --
/*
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
*/