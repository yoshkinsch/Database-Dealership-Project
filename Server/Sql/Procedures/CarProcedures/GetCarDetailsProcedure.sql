USE CarDataBase;
GO

-- Stored procedure to get car details by CarID
CREATE PROCEDURE Vehicle.GetCarDetails
    @CarID INT
AS
BEGIN
    SELECT c.CarID, m.Name AS Model, c.VIN, ma.Name AS Make, c.Color, c.Year, c.TrimPackage,
           c.PurchasePrice, c.ListPrice, c.Mileage
    FROM Vehicle.Car c
    JOIN Vehicle.Model m ON c.ModelID = m.ModelID
    JOIN Vehicle.Make ma ON m.MakeID = ma.MakeID
    WHERE c.CarID = @CarID;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public Car RetrieveCarDetails(int carId)
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.GetCarDetails", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@CarID", carId);

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                return new Car(
                    reader.GetInt32(reader.GetOrdinal("CarID")),
                    reader.GetString(reader.GetOrdinal("VIN")),
                    reader.GetString(reader.GetOrdinal("Make")),
                    reader.GetString(reader.GetOrdinal("Model")),
                    reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                    reader.GetInt32(reader.GetOrdinal("Year")),
                    reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage")),
                    reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                    reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                    reader.GetInt32(reader.GetOrdinal("Mileage"))
                );
            }
            else
            {
                return null;
            }
        }
    }
}
*/