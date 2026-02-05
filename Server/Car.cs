using Library;

namespace Server
{
    public class Car : ICarInfo
    {
        public int CarID { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string VIN { get; set; }
        public int Year { get; set; }
        public string Color { get; set; }
        public string TrimPackage { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ListPrice { get; set; }
        public int Mileage { get; set; }

        // Constructor for creating a car object with all fields
        public Car(int carID, string vin, string make, string model, string color, int year, string trimPackage, decimal purchasePrice, decimal listPrice, int mileage)
        {
            CarID = carID;
            VIN = vin;
            Make = make;
            Model = model;
            Color = color;
            Year = year;
            TrimPackage = trimPackage;
            PurchasePrice = purchasePrice;
            ListPrice = listPrice;
            Mileage = mileage;
        }

        // Constructor for creating a car object without CarID (e.g., when inserting a new car)
        public Car(string vin, string make, string model, string color, int year, string trimPackage, decimal purchasePrice, decimal listPrice, int mileage)
        {
            VIN = vin;
            Make = make;
            Model = model;
            Color = color;
            Year = year;
            TrimPackage = trimPackage;
            PurchasePrice = purchasePrice;
            ListPrice = listPrice;
            Mileage = mileage;
        }

        // Parameterless constructor
        public Car() { }

        public override string ToString()
        {
            return $"{Make} {Model} ({Year})";
        }
    }
}
