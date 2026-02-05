USE CarDataBase;
GO

-- Procedure to get orders where the CarID and SalesPerson's DealerID are in the same order
CREATE PROCEDURE CarSales.GetOrdersByDealer
    @DealerId INT  -- Accept DealerId as a parameter
AS
BEGIN
    SELECT o.OrderID,
           o.CarID,
           o.SalesPersonID,
           o.CustomerID,
           o.SellPrice,
           c.VIN,
           c.ModelID,
           c.Color,
           c.Year,
           c.TrimPackage,
           c.PurchasePrice,
           c.ListPrice,
           s.DealerID,
           d.DealerName
    FROM CarSales.[Order] o
    INNER JOIN Vehicle.Car c ON o.CarID = c.CarID
    INNER JOIN CarSales.SalesPerson s ON o.SalesPersonID = s.SalesPersonID
    INNER JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    WHERE s.DealerID = @DealerId  -- Filter by DealerId passed as a parameter
    AND c.CarID IS NOT NULL;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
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
*/