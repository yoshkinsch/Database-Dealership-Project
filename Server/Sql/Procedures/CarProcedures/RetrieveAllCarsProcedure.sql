USE CarDataBase;
GO

-- Stored procedure to retrieve all cars using CarId
CREATE PROCEDURE Vehicle.RetrieveAllCars
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CarID, ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage
    FROM Vehicle.Car;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public IReadOnlyList<Car> RetrieveAllCars()
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.RetrieveAllCars", connection))
    {
        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            var cars = new List<Car>();
            while (reader.Read())
            {
                var carId = reader.GetInt32(reader.GetOrdinal("CarID"));
                var vin = reader.GetString(reader.GetOrdinal("VIN"));
                var modelId = reader.GetInt32(reader.GetOrdinal("ModelID"));
                var color = reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color"));
                var year = reader.GetInt32(reader.GetOrdinal("Year"));
                var trimPackage = reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage"));
                var purchasePrice = reader.GetDecimal(reader.GetOrdinal("PurchasePrice"));
                var listPrice = reader.GetDecimal(reader.GetOrdinal("ListPrice"));
                var mileage = reader.GetInt32(reader.GetOrdinal("Mileage"));

                // Now use the GetModelName method to get Make and Model names
                var (makeName, modelName) = GetModelName(modelId);

                // Add the car to the list with translated Make and Model names
                var car = new Car(
                    carId,
                    vin,
                    makeName, // Use the retrieved MakeName
                    modelName, // Use the retrieved ModelName
                    color,
                    year,
                    trimPackage,
                    purchasePrice,
                    listPrice,
                    mileage
                );
                cars.Add(car);
            }

            return cars;
        }
    }
}
*/