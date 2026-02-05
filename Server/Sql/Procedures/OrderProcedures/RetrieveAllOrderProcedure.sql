USE CarDataBase;
GO

CREATE PROCEDURE CarSales.RetrieveAllOrders
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        OrderID,
        CarID,
        CustomerID,
        SalesPersonID,
        SellPrice
    FROM CarSales.[Order];
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlOrderRepository.Cs --
/*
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
*/