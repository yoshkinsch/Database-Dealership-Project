USE CarDataBase;
GO

-- Stored procedure to insert a new car
CREATE PROCEDURE Vehicle.SaveCar
    @MakeName NVARCHAR(100), -- Input Make Name
    @ModelName NVARCHAR(100), -- Input Model Name
    @VIN NVARCHAR(17),
    @Color NVARCHAR(50) = NULL,
    @Year INT,
    @TrimPackage NVARCHAR(100) = NULL,
    @PurchasePrice DECIMAL(18, 2),
    @ListPrice DECIMAL(18, 2),
    @Mileage INT,
    @CarID INT OUTPUT 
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

    -- Insert the new car into the Car table
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (@ModelID, @VIN, @Color, @Year, @TrimPackage, @PurchasePrice, @ListPrice, @Mileage);

    -- Retrieve and output the CarID
    SET @CarID = SCOPE_IDENTITY();
END;
GO


-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*

public int SaveCar(Car car)
{
    using (var transaction = new TransactionScope())
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.SaveCar", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@VIN", car.VIN);
        command.Parameters.AddWithValue("@ModelName", car.Model);
        command.Parameters.AddWithValue("@MakeName", car.Make);
        command.Parameters.AddWithValue("@Color", car.Color);
        command.Parameters.AddWithValue("@Year", car.Year);
        command.Parameters.AddWithValue("@TrimPackage", car.TrimPackage);
        command.Parameters.AddWithValue("@PurchasePrice", car.PurchasePrice);
        command.Parameters.AddWithValue("@ListPrice", car.ListPrice);
        command.Parameters.AddWithValue("@Mileage", car.Mileage);

        var carIdParam = new SqlParameter("@CarID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        command.Parameters.Add(carIdParam);

        connection.Open();
        command.ExecuteNonQuery();
        int carId = (int)carIdParam.Value;
        transaction.Complete();

        return carId;
    }
}

*/