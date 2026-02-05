using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Car
    {
        public int CarId { get; set; }
        public int ModelId { get; set; }
        public string VIN { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }
        public string TrimPackage { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal ListPrice { get; set; }
        public int Mileage { get; set; }

        internal Car(int carId, int modelId, string vIN, string color, int year, string trimPackage, decimal purchasePrice, decimal listPrice, int mileage)
        {
            CarId = carId;
            ModelId = modelId;
            VIN = vIN;
            Color = color;
            Year = year;
            TrimPackage = trimPackage;
            PurchasePrice = purchasePrice;
            ListPrice = listPrice;
            Mileage = mileage;
        }
    }
}
