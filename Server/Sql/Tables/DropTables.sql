/* Order (has the most FK references) */
DROP TABLE IF EXISTS CarSales.[Order];

/* Order -> SalesPerson -> Dealer */
DROP TABLE IF EXISTS CarSales.SalesPerson;
DROP TABLE IF EXISTS CarSales.Dealer;

/* Order -> Customer */
DROP TABLE IF EXISTS CarSales.Customer;
 
/* Order -> Car -> Model -> Make */
DROP TABLE IF EXISTS Vehicle.Car;
DROP TABLE IF EXISTS Vehicle.Model;
DROP TABLE IF EXISTS Vehicle.Make;