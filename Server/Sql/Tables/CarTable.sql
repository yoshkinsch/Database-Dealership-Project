USE CarDataBase;
GO
-- Vehicle.Car Table
CREATE TABLE Vehicle.Car (
    CarID INT PRIMARY KEY IDENTITY(1,1),
    ModelID INT NOT NULL FOREIGN KEY REFERENCES Vehicle.Model(ModelID) ON DELETE CASCADE,
    VIN NVARCHAR(17) NOT NULL UNIQUE,
    Color NVARCHAR(50) NOT NULL,
    Year INT CHECK (Year >= 1886) NOT NULL,
    TrimPackage NVARCHAR(100) NOT NULL,
    PurchasePrice DECIMAL(18, 2) CHECK (PurchasePrice >= 0),
    ListPrice DECIMAL(18, 2) CHECK (ListPrice >= 0),
    Mileage INT CHECK (Mileage >= 0)
);
GO
