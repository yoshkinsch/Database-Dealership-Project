USE CarDataBase;
GO

-- Stored procedure to filter cars by specific price ranges
-- This procedure is used by the customer to filter in or out specific prices of cars
CREATE PROCEDURE CarsWithinPriceRange(
    @MinPrice DECIMAL(18, 2),
    @MaxPrice DECIMAL(18, 2)
) AS
BEGIN
    SELECT 
        c.CarID,
        c.VIN,
        ma.Name AS Make,
        mo.Name AS Model,
        c.Color,
        c.Year,
        c.TrimPackage,
        c.PurchasePrice,
        c.ListPrice,
        c.Mileage
    FROM 
        Vehicle.Car c
    JOIN 
        Vehicle.Model mo ON c.ModelID = mo.ModelID
    JOIN 
        Vehicle.Make ma ON mo.MakeID = ma.MakeID
    WHERE 
        c.ListPrice BETWEEN @MinPrice AND @MaxPrice;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public IReadOnlyList<Car> RetrieveCarsWithinPriceRange(decimal minPrice, decimal maxPrice)
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("CarsWithinPriceRange", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@MinPrice", minPrice);
        command.Parameters.AddWithValue("@MaxPrice", maxPrice);

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            var cars = new List<Car>();
            while (reader.Read())
            {
                cars.Add(new Car(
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
                ));
            }

            return cars;
        }
    }
}
*/