USE CarDataBase;
GO

-- Stored procedure to retrieve a specific car using CarId
CREATE PROCEDURE Vehicle.RetrieveCarById
    @CarId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CarID, ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage
    FROM Vehicle.Car
    WHERE CarID = @CarId;
END;
GO


-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*

public Car RetrieveCarById(int carId)
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.RetrieveCarById", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@CarId", carId);

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            return reader.Read() ? TranslateCar(reader) : null;
        }
    }
}

*/