-- Reverse SQL script to remove the database setup

-- Step 1: Drop Procedures
IF OBJECT_ID('CreateCustomer', 'P') IS NOT NULL
    DROP PROCEDURE CreateCustomer;
GO

IF OBJECT_ID('CreateDealer', 'P') IS NOT NULL
    DROP PROCEDURE CreateDealer;
GO

IF OBJECT_ID('CreateOrder', 'P') IS NOT NULL
    DROP PROCEDURE CreateOrder;
GO

IF OBJECT_ID('CreateSalesPerson', 'P') IS NOT NULL
    DROP PROCEDURE CreateSalesPerson;
GO

IF OBJECT_ID('GetCustomerByEmail', 'P') IS NOT NULL
    DROP PROCEDURE GetCustomerByEmail;
GO

IF OBJECT_ID('GetCustomerById', 'P') IS NOT NULL
    DROP PROCEDURE GetCustomerById;
GO

IF OBJECT_ID('GetDealerById', 'P') IS NOT NULL
    DROP PROCEDURE GetDealerById;
GO

IF OBJECT_ID('GetDealerByName', 'P') IS NOT NULL
    DROP PROCEDURE GetDealerByName;
GO

IF OBJECT_ID('GetOrderById', 'P') IS NOT NULL
    DROP PROCEDURE GetOrderById;
GO

IF OBJECT_ID('GetOrdersByCustomerId', 'P') IS NOT NULL
    DROP PROCEDURE GetOrdersByCustomerId;
GO

IF OBJECT_ID('GetOrdersByDealer', 'P') IS NOT NULL
    DROP PROCEDURE GetOrdersByDealer;
GO

IF OBJECT_ID('GetSalesPersonById', 'P') IS NOT NULL
    DROP PROCEDURE GetSalesPersonById;
GO

IF OBJECT_ID('GetSalesPersonByDealerId', 'P') IS NOT NULL
    DROP PROCEDURE GetSalesPersonByDealerId;
GO

IF OBJECT_ID('RetrieveAllCustomers', 'P') IS NOT NULL
    DROP PROCEDURE RetrieveAllCustomers;
GO

IF OBJECT_ID('RetrieveAllDealers', 'P') IS NOT NULL
    DROP PROCEDURE RetrieveAllDealers;
GO

IF OBJECT_ID('RetrieveAllOrders', 'P') IS NOT NULL
    DROP PROCEDURE RetrieveAllOrders;
GO

IF OBJECT_ID('RetrieveAllSalesPeople', 'P') IS NOT NULL
    DROP PROCEDURE RetrieveAllSalesPeople;
GO

IF OBJECT_ID('AvgMileageByModelAndDealer', 'P') IS NOT NULL
    DROP PROCEDURE AvgMileageByModelAndDealer;
GO

IF OBJECT_ID('CarsWithinPriceRange', 'P') IS NOT NULL
    DROP PROCEDURE CarsWithinPriceRange;
GO

IF OBJECT_ID('CountCarsByAttributes', 'P') IS NOT NULL
    DROP PROCEDURE CountCarsByAttributes;
GO

IF OBJECT_ID('TotalCarsByDealership', 'P') IS NOT NULL
    DROP PROCEDURE TotalCarsByDealership;
GO

IF OBJECT_ID('TotalSalesBySalesperson', 'P') IS NOT NULL
    DROP PROCEDURE TotalSalesBySalesperson;
GO

IF OBJECT_ID('DeleteCar', 'P') IS NOT NULL
    DROP PROCEDURE DeleteCar;
GO

IF OBJECT_ID('GetCarDetails', 'P') IS NOT NULL
    DROP PROCEDURE GetCarDetails;
GO

IF OBJECT_ID('GetModelName', 'P') IS NOT NULL
    DROP PROCEDURE GetModelName;
GO

IF OBJECT_ID('GetOrdersByDealer', 'P') IS NOT NULL
    DROP PROCEDURE GetOrdersByDealer;
GO

IF OBJECT_ID('RetrieveAllCars', 'P') IS NOT NULL
    DROP PROCEDURE RetrieveAllCars;
GO

IF OBJECT_ID('SaveCar', 'P') IS NOT NULL
    DROP PROCEDURE SaveCar;
GO

IF OBJECT_ID('UpdateCar', 'P') IS NOT NULL
    DROP PROCEDURE UpdateCar;
GO

IF OBJECT_ID('GetAllModels', 'P') IS NOT NULL
    DROP PROCEDURE GetAllModels;
GO

IF OBJECT_ID('GetAllMakes', 'P') IS NOT NULL
    DROP PROCEDURE GetAllMakes;
GO

IF OBJECT_ID('AvgMileageByDealer', 'P') IS NOT NULL
    DROP PROCEDURE AvgMileageByDealer;
GO

IF OBJECT_ID('TotalSalesByDealer', 'P') IS NOT NULL
    DROP PROCEDURE TotalSalesByDealer
GO

IF OBJECT_ID('AvgPriceByDealer', 'P') IS NOT NULL
    DROP PROCEDURE AvgPriceByDealer
GO

-- Step 2: Drop Tables
IF OBJECT_ID('CarSales.[Order]', 'U') IS NOT NULL
    DROP TABLE CarSales.[Order];
GO

IF OBJECT_ID('CarSales.Customer', 'U') IS NOT NULL
    DROP TABLE CarSales.Customer;
GO

IF OBJECT_ID('CarSales.SalesPerson', 'U') IS NOT NULL
    DROP TABLE CarSales.SalesPerson;
GO

IF OBJECT_ID('CarSales.Dealer', 'U') IS NOT NULL
    DROP TABLE CarSales.Dealer;
GO

IF OBJECT_ID('Vehicle.Car', 'U') IS NOT NULL
    DROP TABLE Vehicle.Car;
GO

IF OBJECT_ID('Vehicle.Model', 'U') IS NOT NULL
    DROP TABLE Vehicle.Model;
GO

IF OBJECT_ID('Vehicle.Make', 'U') IS NOT NULL
    DROP TABLE Vehicle.Make;
GO

-- Step 3: Drop Schemas
IF EXISTS (SELECT schema_name FROM information_schema.schemata WHERE schema_name = 'CarSales')
    EXEC ('DROP SCHEMA CarSales');
GO

IF EXISTS (SELECT schema_name FROM information_schema.schemata WHERE schema_name = 'Vehicle')
    EXEC ('DROP SCHEMA Vehicle');
GO

USE MASTER;
GO

-- Step 4: Drop Database
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'CarDataBase')
    ALTER DATABASE CarDataBase SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CarDataBase;
GO
