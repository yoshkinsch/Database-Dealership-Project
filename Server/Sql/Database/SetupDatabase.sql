--This SQL script will create the database, schemas, and tables necessary for the application
-- Step 1: Create Database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CarDataBase')
BEGIN
    CREATE DATABASE CarDataBase;
END;
GO

-- Use the Database
USE CarDataBase;
GO

-- Step 2: Create Schemas
IF NOT EXISTS (SELECT schema_name FROM information_schema.schemata WHERE schema_name = 'Vehicle')
    EXEC ('CREATE SCHEMA Vehicle');
GO

IF NOT EXISTS (SELECT schema_name FROM information_schema.schemata WHERE schema_name = 'CarSales')
    EXEC ('CREATE SCHEMA CarSales');
GO

-- Step 3: Create Tables

USE CarDataBase;
GO

-- Check and create Vehicle.Make table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.Make') AND type = 'U')
BEGIN
    CREATE TABLE Vehicle.Make (
        MakeID INT PRIMARY KEY IDENTITY(1,1),
        Name NVARCHAR(100) NOT NULL UNIQUE
    );
END;
GO

-- Check and create Vehicle.Model table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.Model') AND type = 'U')
BEGIN
    CREATE TABLE Vehicle.Model (
        ModelID INT PRIMARY KEY IDENTITY(1,1),
        MakeID INT NOT NULL FOREIGN KEY REFERENCES Vehicle.Make(MakeID) ON DELETE CASCADE,
        Name NVARCHAR(100) NOT NULL
    );
END;
GO

-- Check and create Vehicle.Car table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.Car') AND type = 'U')
BEGIN
    CREATE TABLE Vehicle.Car (
        CarID INT PRIMARY KEY IDENTITY(1,1),
        ModelID INT NOT NULL FOREIGN KEY REFERENCES Vehicle.Model(ModelID) ON DELETE CASCADE,
        VIN NVARCHAR(17) NOT NULL UNIQUE,
        Color NVARCHAR(50) NOT NULL,
        [Year] INT CHECK ([Year] >= 1886) NOT NULL,
        TrimPackage NVARCHAR(100) NOT NULL,
        PurchasePrice DECIMAL(18, 2) CHECK (PurchasePrice >= 0),
        ListPrice DECIMAL(18, 2) CHECK (ListPrice >= 0),
        Mileage INT CHECK (Mileage >= 0)
    );
END;
GO

-- Check and create CarSales.Dealer table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.Dealer') AND type = 'U')
BEGIN
    CREATE TABLE CarSales.Dealer (
        DealerID INT PRIMARY KEY IDENTITY(1,1),
        DealerName NVARCHAR(100) NOT NULL UNIQUE,
        Address NVARCHAR(255) NOT NULL,
        PhoneNumber NVARCHAR(15) UNIQUE
    );
END;
GO

-- Check and create CarSales.SalesPerson table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.SalesPerson') AND type = 'U')
BEGIN
    CREATE TABLE CarSales.SalesPerson (
        SalesPersonID INT PRIMARY KEY IDENTITY(1,1),
        DealerID INT NOT NULL FOREIGN KEY REFERENCES CarSales.Dealer(DealerID) ON DELETE CASCADE,
        Username NVARCHAR(50) NOT NULL UNIQUE
    );
END;
GO

-- Check and create CarSales.Customer table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.Customer') AND type = 'U')
BEGIN
    CREATE TABLE CarSales.Customer (
        CustomerID INT PRIMARY KEY IDENTITY(1,1),
        Email NVARCHAR(100) NOT NULL UNIQUE,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        FirstName NVARCHAR(50) NOT NULL,
        LastName NVARCHAR(50) NOT NULL
    );
END;
GO

-- Check and create CarSales.Order table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.[Order]') AND type = 'U')
BEGIN
    CREATE TABLE CarSales.[Order] (
        OrderID INT PRIMARY KEY IDENTITY(1,1),
        CarID INT NOT NULL FOREIGN KEY REFERENCES Vehicle.Car(CarID) ON DELETE CASCADE,
        CustomerID INT NOT NULL FOREIGN KEY REFERENCES CarSales.Customer(CustomerID) ON DELETE CASCADE,
        SalesPersonID INT NOT NULL FOREIGN KEY REFERENCES CarSales.SalesPerson(SalesPersonID) ON DELETE CASCADE,
        SellPrice DECIMAL(18, 2) CHECK (SellPrice >= 0)
    );
END;
GO

-- Step 4: Create ALL Procedures (Should include ALL procedures in the program)

-- Stored procedure to calculate average mileage for each car model
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('AvgMileageByModelAndDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE AvgMileageByModelAndDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Stored procedure to calculate average mileage for each car model across a specific dealership
-- This procedure is used by customers (or dealers) to observe the average mileage of each car model at a particular dealership
ALTER PROCEDURE AvgMileageByModelAndDealer
    @DealerID INT -- Input DealerID to filter by specific dealership
AS
BEGIN
    SELECT 
        m.Name AS ModelName, 
        AVG(c.Mileage) AS AvgMileage
    FROM Vehicle.Car c
    JOIN Vehicle.Model m ON c.ModelID = m.ModelID
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    WHERE d.DealerID = @DealerID
    GROUP BY 
        m.Name;
END;
GO

-- Stored procedure to count cars based on specific attributes
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CountCarsByAttributes') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CountCarsByAttributes AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CountCarsByAttributes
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

-- Stored procedure to get the total count of cars by dealership
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('TotalCarsByDealership') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE TotalCarsByDealership AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE TotalCarsByDealership
AS
BEGIN
    SELECT d.DealerName, COUNT(c.CarID) AS TotalCars
    FROM CarSales.Dealer d
        JOIN CarSales.SalesPerson sp ON d.DealerID = sp.DealerID
        JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
        JOIN Vehicle.Car c ON o.CarID = c.CarID
    GROUP BY d.DealerName;
END;
GO

-- Stored procedure to calculate total sales by salesperson
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('TotalSalesBySalesperson') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE TotalSalesBySalesperson AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE TotalSalesBySalesperson
AS
BEGIN
    SELECT sp.Username AS SalesPersonName, SUM(o.SellPrice) AS TotalSales
    FROM CarSales.SalesPerson sp
    JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
    GROUP BY sp.Username;
END;
GO

-- Stored procedure to delete a car using CarID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.DeleteCar') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.DeleteCar AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.DeleteCar
    @CarId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Vehicle.Car
    WHERE CarID = @CarId;
END;
GO

-- Stored procedure to retrieve all cars
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.RetrieveAllCars') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.RetrieveAllCars AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.RetrieveAllCars
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CarID, ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage
    FROM Vehicle.Car;
END;
GO

-- Stored procedure to retrieve a specific car using CarID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.RetrieveCarById') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.RetrieveCarById AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.RetrieveCarById
    @CarId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CarID, ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage
    FROM Vehicle.Car
    WHERE CarID = @CarId;
END;
GO

-- Stored procedure to insert a new car
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.SaveCar') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.SaveCar AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.SaveCar
    @MakeName NVARCHAR(100),
    @ModelName NVARCHAR(100),
    @VIN NVARCHAR(17),
    @Color NVARCHAR(50) = NULL,
    @Year INT,
    @TrimPackage NVARCHAR(100) = NULL,
    @PurchasePrice DECIMAL(18, 2),
    @ListPrice DECIMAL(18, 2),
    @Mileage INT,
    @CarID INT OUTPUT -- Used to output the Car ID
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
        SET @ModelID = SCOPE_IDENTITY();
    END

    -- Insert the new car
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (@ModelID, @VIN, @Color, @Year, @TrimPackage, @PurchasePrice, @ListPrice, @Mileage);

    -- Retrieve and output the CarID
    SET @CarID = SCOPE_IDENTITY();
END;
GO

-- Stored procedure to update a car
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.UpdateCar') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.UpdateCar AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.UpdateCar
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

-- Stored procedure to create a new customer
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.CreateCustomer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.CreateCustomer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.CreateCustomer
    @Email NVARCHAR(100),
    @Username NVARCHAR(50),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @CustomerId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES (@Email, @Username, @FirstName, @LastName);

    SET @CustomerId = SCOPE_IDENTITY();
END;
GO

-- Stored procedure to get a customer by their email
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetCustomerByEmail') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetCustomerByEmail AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetCustomerByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SELECT CustomerId, Email, Username, FirstName, LastName
    FROM CarSales.Customer
    WHERE Email = @Email;
END;
GO

-- Stored procedure to get a customer by their ID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetCustomerById') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetCustomerById AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetCustomerById
    @CustomerId INT
AS
BEGIN
    SELECT CustomerId, Email, Username, FirstName, LastName
    FROM CarSales.Customer
    WHERE CustomerId = @CustomerId;
END;
GO

-- Stored procedure to retrieve all customers
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.RetrieveAllCustomers') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.RetrieveAllCustomers AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.RetrieveAllCustomers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CustomerID, Email, Username, FirstName, LastName
    FROM CarSales.Customer;
END;
GO

-- Stored procedure to create a new dealer
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.CreateDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.CreateDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.CreateDealer
    @DealerName NVARCHAR(100),
    @Address NVARCHAR(255),
    @PhoneNumber NVARCHAR(15),
    @DealerId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES (@DealerName, @Address, @PhoneNumber);

    SET @DealerId = SCOPE_IDENTITY();
END;
GO

-- Stored procedure to get a dealer by ID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetDealerById') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetDealerById AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetDealerById
    @DealerId INT
AS
BEGIN
    SELECT DealerId, DealerName, Address, PhoneNumber
    FROM CarSales.Dealer
    WHERE DealerId = @DealerId;
END;
GO

-- Stored procedure to get a dealer by name
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetDealerByName') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetDealerByName AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetDealerByName
    @DealerName NVARCHAR(100)
AS
BEGIN
    SELECT DealerId, DealerName, Address, PhoneNumber
    FROM CarSales.Dealer
    WHERE LOWER(DealerName) = LOWER(@DealerName);
END;
GO

-- Stored procedure to retrieve all dealers
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.RetrieveAllDealers') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.RetrieveAllDealers AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.RetrieveAllDealers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DealerID, DealerName, Address, PhoneNumber
    FROM CarSales.Dealer;
END;
GO

-- Procedure to retrieve the model then make names with a specified modelID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.GetModelName') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.GetModelName AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE Vehicle.GetModelName
    @ModelID INT
AS
BEGIN
    SELECT 
        Make.Name AS MakeName,
        Model.Name AS ModelName
    FROM Vehicle.Model
    INNER JOIN Vehicle.Make
        ON Model.MakeID = Make.MakeID
    WHERE Model.ModelID = @ModelID;
END;
GO

-- Stored procedure to create a new order
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.CreateOrder') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.CreateOrder AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.CreateOrder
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

-- Stored procedure to get an order by customer Id
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetOrdersByCustomerId') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetOrdersByCustomerId AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetOrdersByCustomerId
    @CustomerId INT
AS
BEGIN
    SELECT OrderId, CarId, SalesPersonId, SellPrice
    FROM CarSales.[Order]
    WHERE CustomerId = @CustomerId;
END;
GO

-- Stored procedure to get an order by order Id
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetOrderById') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetOrderById AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetOrderById
    @OrderId INT
AS
BEGIN
    SELECT OrderId, CarId, CustomerId, SalesPersonId, SellPrice
    FROM CarSales.[Order]
    WHERE OrderId = @OrderId;
END;
GO

-- Stored procedure to retrieve all orders
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.RetrieveAllOrders') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.RetrieveAllOrders AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.RetrieveAllOrders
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

-- Stored procedure to create a new sales person
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.CreateSalesPerson') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.CreateSalesPerson AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.CreateSalesPerson
    @DealerId INT,
    @Username NVARCHAR(50),
    @SalesPersonId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.SalesPerson (DealerId, Username)
    VALUES (@DealerId, @Username);

    SET @SalesPersonId = SCOPE_IDENTITY();
END;
GO

-- Stored procedure to get sales persons by their dealer Id
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetSalesPersonsByDealerId') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetSalesPersonsByDealerId AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetSalesPersonsByDealerId
    @DealerId INT
AS
BEGIN
    SELECT SalesPersonId, Username
    FROM CarSales.SalesPerson
    WHERE DealerId = @DealerId;
END;
GO

-- Stored procedure to get a sales person by their sales person Id
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetSalesPersonById') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetSalesPersonById AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetSalesPersonById
    @SalesPersonId INT
AS
BEGIN
    SELECT SalesPersonId, DealerId, Username
    FROM CarSales.SalesPerson
    WHERE SalesPersonId = @SalesPersonId;
END;
GO

-- Stored procedure to retrieve all sales people
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.RetrieveAllSalesPeople') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.RetrieveAllSalesPeople AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.RetrieveAllSalesPeople
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        SalesPersonID,
        DealerID,
        Username
    FROM CarSales.SalesPerson;
END;
GO

-- Stored procedure to filter cars by specific price ranges
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarsWithinPriceRange') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarsWithinPriceRange AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarsWithinPriceRange(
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

-- Stored procedure to get car details by CarID
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.GetCarDetails') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.GetCarDetails AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER  PROCEDURE Vehicle.GetCarDetails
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

-- Procedure to get orders where the CarID and SalesPerson's DealerID are in the same order
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('CarSales.GetOrdersByDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE CarSales.GetOrdersByDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

ALTER PROCEDURE CarSales.GetOrdersByDealer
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
    AND c.CarID IS NOT NULL
END;
GO

--Stored Procedure to create the GetAllModels procedure in Vehicle
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.GetAllModels') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.GetAllModels AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Create the procedure to get all models from the Vehicle.Model table
ALTER PROCEDURE Vehicle.GetAllModels
AS
BEGIN
    SELECT 
        ModelID,
        MakeID,
        Name
    FROM Vehicle.Model;
END;
GO

-- Create the procedure to get all makes from the Vehicle.Make table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('Vehicle.GetAllMakes') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE Vehicle.GetAllMakes AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Stored Procedure to Get All Makes
ALTER PROCEDURE Vehicle.GetAllMakes
AS
BEGIN
    SELECT MakeID, Name
    FROM Vehicle.Make;
END;
GO


-- Create the procedure to get total miles and count of car from a dealership
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('AvgMileageByDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE AvgMileageByDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Stored procedure to calculate average mileage for all cars at a specific dealership
Alter PROCEDURE AvgMileageByDealer
    @DealerID INT -- Input DealerID to filter by specific dealership
AS
BEGIN
    SELECT 
        SUM(c.Mileage) AS TotalMileage, 
        COUNT(c.CarID) AS CarCount
    FROM Vehicle.Car c
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    WHERE d.DealerID = @DealerID;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('TotalSalesByDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE TotalSalesByDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Stored procedure to get the total sales amount by dealership
-- This procedure is used to display the total sales amount for each dealership
Alter PROCEDURE TotalSalesByDealer
AS
BEGIN
    SELECT d.DealerName, SUM(o.SellPrice) AS TotalSalesAmount
    FROM CarSales.Dealer d
        JOIN CarSales.SalesPerson sp ON d.DealerID = sp.DealerID
        JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
    GROUP BY d.DealerName;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('AvgPriceByDealer') AND type = 'P')
BEGIN
    EXEC ('CREATE PROCEDURE AvgPriceByDealer AS BEGIN PRINT ''Placeholder'' END');
END;
GO

-- Stored procedure to calculate average price of cars for each dealership
-- This procedure helps dealers analyze the average price of cars sold by their dealership
Alter PROCEDURE AvgPriceByDealer
AS
BEGIN
    SELECT 
        d.DealerName,
        AVG(c.ListPrice) AS AvgPrice
    FROM Vehicle.Car c
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    GROUP BY 
        d.DealerName;
END;
GO