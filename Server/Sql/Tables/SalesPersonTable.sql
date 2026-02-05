USE CarDataBase;
GO
-- CarSales.SalesPerson Table
CREATE TABLE CarSales.SalesPerson (
    SalesPersonID INT PRIMARY KEY IDENTITY(1,1),
    DealerID INT NOT NULL FOREIGN KEY REFERENCES CarSales.Dealer(DealerID) ON DELETE CASCADE,
    Username NVARCHAR(50) NOT NULL UNIQUE
);
GO
