USE CarDataBase;
GO

-- Stored procedure to create a new order
CREATE OR ALTER PROCEDURE CarSales.CreateOrder
    @CarId INT,
    @CustomerId INT,
    @SalesPersonId INT,
    @SellPrice DECIMAL(18, 2),
    @OrderId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.[Order] (CarId, CustomerId, SalesPersonId, SellPrice)
    VALUES (@CarId, @CustomerId, @SalesPersonId, @SellPrice);

    SET @OrderId = SCOPE_IDENTITY();
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlOrderRepository.Cs --
/*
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
*/