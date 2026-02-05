USE CarDataBase;
GO

-- Stored procedure to update a car
CREATE PROCEDURE Vehicle.UpdateCar
    @CarId INT,
    @MakeName NVARCHAR(100), -- Input Make Name
    @ModelName NVARCHAR(100), -- Input Model Name
    @VIN NVARCHAR(17),
    @Color NVARCHAR(50) = NULL,
    @Year INT,
    @TrimPackage NVARCHAR(100) = NULL,
    @PurchasePrice DECIMAL(18, 2),
    @ListPrice DECIMAL(18, 2),
    @Mileage INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MakeID INT;
    DECLARE @ModelID INT;

    -- Check if Make exists
    SELECT @MakeID = MakeID
    FROM Vehicle.Make
    WHERE Name = @MakeName;

    -- If Make doesn't exist, insert it
    IF @MakeID IS NULL
    BEGIN
        INSERT INTO Vehicle.Make (Name)
        VALUES (@MakeName);

        -- Get the newly inserted MakeID
        SET @MakeID = SCOPE_IDENTITY();
    END

    -- Check if Model exists for the given MakeID
    SELECT @ModelID = ModelID
    FROM Vehicle.Model
    WHERE MakeID = @MakeID AND Name = @ModelName;

    -- If Model doesn't exist, insert it
    IF @ModelID IS NULL
    BEGIN
        INSERT INTO Vehicle.Model (MakeID, Name)
        VALUES (@MakeID, @ModelName);

        -- Get the newly inserted ModelID
        SET @ModelID = SCOPE_IDENTITY();
    END

    -- Update the car details
    UPDATE Vehicle.Car
    SET ModelID = @ModelID,
        VIN = @VIN,
        Color = @Color,
        Year = @Year,
        TrimPackage = @TrimPackage,
        PurchasePrice = @PurchasePrice,
        ListPrice = @ListPrice,
        Mileage = @Mileage
    WHERE CarID = @CarId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public void UpdateCar(Car car)
{
            
    using (var transaction = new TransactionScope())
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.UpdateCar", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@CarId", car.CarID);
        command.Parameters.AddWithValue("@VIN", car.VIN);
        command.Parameters.AddWithValue("@MakeName", car.Make);
        command.Parameters.AddWithValue("@ModelName", car.Model);
        command.Parameters.AddWithValue("@Color", car.Color);
        command.Parameters.AddWithValue("@Year", car.Year);
        command.Parameters.AddWithValue("@TrimPackage", car.TrimPackage);
        command.Parameters.AddWithValue("@PurchasePrice", car.PurchasePrice);
        command.Parameters.AddWithValue("@ListPrice", car.ListPrice);
        command.Parameters.AddWithValue("@Mileage", car.Mileage);

        connection.Open();
        command.ExecuteNonQuery();
        transaction.Complete();
    }
}
*/