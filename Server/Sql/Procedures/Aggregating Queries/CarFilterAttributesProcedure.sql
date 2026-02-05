USE CarDataBase;
GO

-- Updated Stored Procedure to count cars based on specific attributes
-- Accepts parameters to filter by car attributes like Color, Year, and TrimPackage
CREATE PROCEDURE CountCarsByAttributes
    @Color NVARCHAR(50) = NULL,
    @Year INT = NULL,
    @TrimPackage NVARCHAR(50) = NULL
AS
BEGIN
    SELECT Color, Year, TrimPackage, COUNT(*) AS CarCount
    FROM Vehicle.Car
    WHERE (@Color IS NULL OR Color = @Color)
      AND (@Year IS NULL OR Year = @Year)
      AND (@TrimPackage IS NULL OR TrimPackage = @TrimPackage)
    GROUP BY Color, Year, TrimPackage; 
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*

public IReadOnlyList<Car> GetCarsByAttributes(string color = null, int? year = null, string trimPackage = null)
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.GetCarsByAttributes", connection))
    {
        command.CommandType = CommandType.StoredProcedure;

        // Add parameters for filtering, with NULL as the default value
        command.Parameters.AddWithValue("@Color", (object)color ?? DBNull.Value);
        command.Parameters.AddWithValue("@Year", (object)year ?? DBNull.Value);
        command.Parameters.AddWithValue("@TrimPackage", (object)trimPackage ?? DBNull.Value);

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            var cars = new List<Car>();
            while (reader.Read())
            {
                var car = new Car(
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
                cars.Add(car);
            }

            return cars; // Return the list of cars
        }
    }
}

*/