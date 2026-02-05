USE CarDataBase;
GO
-- Vehicle.Make Table
CREATE TABLE Vehicle.Make (
    MakeID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL UNIQUE
);
GO
