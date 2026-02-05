USE CarDataBase;
GO
-- CarSales.Dealer Table
CREATE TABLE CarSales.Dealer (
    DealerID INT PRIMARY KEY IDENTITY(1,1),
    DealerName NVARCHAR(100) NOT NULL UNIQUE,
    Address NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(15) UNIQUE
);
GO
