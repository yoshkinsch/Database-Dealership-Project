USE CarDataBase;
GO
-- **IMPORTANT**
-- This script should be ran once as the inital script for the whole database
-- running this more than once (AFTER USING THE PROGRAM)
-- could inherintely make the whole program malfunctoin

--Inserting Makes and Models => PART 1
-- Step 1: Insert Makes (only if they don't exist)
IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Toyota')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Toyota');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Honda')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Honda');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Ford')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Ford');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Chevrolet')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Chevrolet');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Nissan')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Nissan');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'BMW')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('BMW');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Audi')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Audi');

IF NOT EXISTS (SELECT 1 FROM Vehicle.Make WHERE Name = 'Volkswagen')
    INSERT INTO Vehicle.Make (Name)
    VALUES ('Volkswagen');

--Now inserting Models

-- Insert Models (only if they don't exist for each make)

-- For Toyota
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota') AND Name = 'Corolla') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota'), 'Corolla');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota') AND Name = 'Camry') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota'), 'Camry');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota') AND Name = 'RAV4') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota'), 'RAV4');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota') AND Name = 'Highlander') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota'), 'Highlander');

-- For Honda
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda') AND Name = 'Civic') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda'), 'Civic');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda') AND Name = 'Accord') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda'), 'Accord');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda') AND Name = 'CR-V') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda'), 'CR-V');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda') AND Name = 'Pilot') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda'), 'Pilot');

-- For Ford
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford') AND Name = 'F-150') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford'), 'F-150');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford') AND Name = 'Mustang') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford'), 'Mustang');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford') AND Name = 'Explorer') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford'), 'Explorer');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford') AND Name = 'Escape') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford'), 'Escape');

-- For Chevrolet
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet') AND Name = 'Silverado') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet'), 'Silverado');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet') AND Name = 'Malibu') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet'), 'Malibu');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet') AND Name = 'Equinox') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet'), 'Equinox');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet') AND Name = 'Tahoe') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet'), 'Tahoe');

-- For BMW
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW') AND Name = 'X5') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW'), 'X5');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW') AND Name = '328i') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW'), '328i');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW') AND Name = 'M3') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW'), 'M3');
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW') AND Name = '5 Series') 
    INSERT INTO Vehicle.Model (MakeID, Name) 
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW'), '5 Series');

-- For VolksWagen
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Volkswagen') AND Name = 'Jetta')
    INSERT INTO Vehicle.Model (MakeID, Name)
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Volkswagen'), 'Jetta');

-- For Nissan
IF NOT EXISTS (SELECT 1 FROM Vehicle.Model WHERE MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Nissan') AND Name = 'Versa')
    INSERT INTO Vehicle.Model (MakeID, Name)
    VALUES ((SELECT MakeID FROM Vehicle.Make WHERE Name = 'Nissan'), 'Versa');

--Inserting Dealers and Cars below => PART 2

-- Step 1: Insert Dealers
IF NOT EXISTS (SELECT 1 FROM CarSales.Dealer WHERE DealerName = 'Downtown Toyota')
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES ('Downtown Toyota', '123 Main St, Los Angeles, CA', '310-555-1234');

IF NOT EXISTS (SELECT 1 FROM CarSales.Dealer WHERE DealerName = 'Highland Honda')
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES ('Highland Honda', '456 Market St, Denver, CO', '720-555-5678');

IF NOT EXISTS (SELECT 1 FROM CarSales.Dealer WHERE DealerName = 'Ford of Chicago')
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES ('Ford of Chicago', '789 Lakeside Dr, Chicago, IL', '312-555-9876');

IF NOT EXISTS (SELECT 1 FROM CarSales.Dealer WHERE DealerName = 'Chevrolet Center')
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES ('Chevrolet Center', '101 Orange Ave, Orlando, FL', '407-555-4321');

IF NOT EXISTS (SELECT 1 FROM CarSales.Dealer WHERE DealerName = 'BMW Luxury')
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES ('BMW Luxury', '202 Broadway, New York, NY', '212-555-6789');

-- Step 2: Insert Cars
IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '1HGCM82633A123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Accord' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda')),
        '1HGCM82633A123456', 'Black', 2020, 'EX-L', 20000.00, 23000.00, 15000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '1FTFW1ET1EKD12345')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'F-150' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Ford')),
        '1FTFW1ET1EKD12345', 'Blue', 2022, 'Lariat', 35000.00, 40000.00, 5000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '5UXCR6C50KL123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'X5' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'BMW')),
        '5UXCR6C50KL123456', 'White', 2021, 'M Sport', 60000.00, 65000.00, 10000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '3GCUKREC5JG123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Silverado' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet')),
        '3GCUKREC5JG123456', 'Red', 2019, 'LTZ', 40000.00, 45000.00, 25000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '4T1BE46KX8U123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Camry' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota')),
        '4T1BE46KX8U123456', 'Silver', 2018, 'LE', 18000.00, 20000.00, 30000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = 'JTDKARFP7M3100001')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Corolla' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Toyota')),
        'JTDKARFP7M3100001', 'Gray', 2023, 'XSE', 21000.00, 25000.00, 0
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = 'WVWZZZ3BZWE000001')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Jetta' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Volkswagen')),
        'WVWZZZ3BZWE000001', 'Black', 2020, 'SEL', 22000.00, 27000.00, 12000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '19XFC2F59HE012345')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Civic' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Honda')),
        '19XFC2F59HE012345', 'Blue', 2021, 'Touring', 24000.00, 28000.00, 8000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '3N1CN7AP7GL123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Versa' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Nissan')),
        '3N1CN7AP7GL123456', 'White', 2019, 'S', 15000.00, 18000.00, 40000
    );

IF NOT EXISTS (SELECT 1 FROM Vehicle.Car WHERE VIN = '1G1ZB5ST7JF123456')
    INSERT INTO Vehicle.Car (ModelID, VIN, Color, Year, TrimPackage, PurchasePrice, ListPrice, Mileage)
    VALUES (
        (SELECT ModelID FROM Vehicle.Model WHERE Name = 'Malibu' AND MakeID = (SELECT MakeID FROM Vehicle.Make WHERE Name = 'Chevrolet')),
        '1G1ZB5ST7JF123456', 'Red', 2022, 'RS', 21000.00, 26000.00, 5000
    );

--Inserting Customers, Dealers, and Orders below => PART 3

-- Step 1: Insert SalesPersons
IF NOT EXISTS (SELECT 1 FROM CarSales.SalesPerson WHERE Username = 'jdoe')
    INSERT INTO CarSales.SalesPerson (DealerID, Username)
    VALUES ((SELECT DealerID FROM CarSales.Dealer WHERE DealerName = 'Downtown Toyota'), 'jdoe');

IF NOT EXISTS (SELECT 1 FROM CarSales.SalesPerson WHERE Username = 'asmith')
    INSERT INTO CarSales.SalesPerson (DealerID, Username)
    VALUES ((SELECT DealerID FROM CarSales.Dealer WHERE DealerName = 'Highland Honda'), 'asmith');

IF NOT EXISTS (SELECT 1 FROM CarSales.SalesPerson WHERE Username = 'bwilliams')
    INSERT INTO CarSales.SalesPerson (DealerID, Username)
    VALUES ((SELECT DealerID FROM CarSales.Dealer WHERE DealerName = 'Ford of Chicago'), 'bwilliams');

IF NOT EXISTS (SELECT 1 FROM CarSales.SalesPerson WHERE Username = 'kroberts')
    INSERT INTO CarSales.SalesPerson (DealerID, Username)
    VALUES ((SELECT DealerID FROM CarSales.Dealer WHERE DealerName = 'Chevrolet Center'), 'kroberts');

IF NOT EXISTS (SELECT 1 FROM CarSales.SalesPerson WHERE Username = 'mjohnson')
    INSERT INTO CarSales.SalesPerson (DealerID, Username)
    VALUES ((SELECT DealerID FROM CarSales.Dealer WHERE DealerName = 'BMW Luxury'), 'mjohnson');

-- Step 2: Insert Customers
IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'alice123')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('alice@example.com', 'alice123', 'Alice', 'Doe');

IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'bob456')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('bob@example.com', 'bob456', 'Bob', 'Smith');

IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'charlie789')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('charlie@example.com', 'charlie789', 'Charlie', 'Brown');

IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'diana321')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('diana@example.com', 'diana321', 'Diana', 'Prince');

IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'eve654')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('eve@example.com', 'eve654', 'Eve', 'Johnson');

IF NOT EXISTS (SELECT 1 FROM CarSales.Customer WHERE Username = 'holding_customer')
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES ('holding@example.com', 'holding_customer', 'Holding', 'Customer');

-- Step 3: Insert Orders
IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 1)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (1, 1, 1, 22000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 2)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (2, 2, 2, 40000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 3)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (3, 3, 3, 62000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 4)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (4, 4, 4, 43000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 5)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (5, 5, 5, 20000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 6)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (6, 1, 2, 24000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 7)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (7, 2, 3, 27000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 8)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (8, 3, 4, 29000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 9)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (9, 4, 5, 18000.00);

IF NOT EXISTS (SELECT 1 FROM CarSales.[Order] WHERE CarID = 10)
    INSERT INTO CarSales.[Order] (CarID, CustomerID, SalesPersonID, SellPrice)
    VALUES (10, 5, 1, 25000.00);