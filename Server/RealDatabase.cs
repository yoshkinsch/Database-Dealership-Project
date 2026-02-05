using System;

using System.Collections.Generic;

using System.Data.SqlClient;

using System.IO;

using System.Linq;

using System.Security.Claims;

using System.Text;

using System.Threading.Tasks;
using System.Windows.Forms;
using Library;
using Server.SqlRepositories;
using Server.Models;



namespace Server

{
    /// <summary> 
    /// Actual database for list of products 
    /// </summary>
    public class RealDatabase
    {
        /// <summary> 
        /// Information about a car 
        /// </summary> 
        public List<ICarInfo> Info { get; private set; } = new List<ICarInfo>();
        public List<IDealership> Dealerships { get; private set; } = new List<IDealership>();

        private readonly SqlCarRepository _carRepository;
        private readonly SqlDealerRepository _dealerRepository;

        /// <summary> 
        /// RealDatabase constructor - HardCoded for testing purposes
        /// </summary> 
        public RealDatabase()
        {
            string[] accList = new string[] { };
            List<ICarInfo> temp1 = new List<ICarInfo>
            {
                /*new Car("1", "1", "Toyota", "Red", 2020, "SE", 25000.00m, 27000.00m, 10000),
                new Car("2", "2", "Toyota", "Blue", 2021, "LE", 22000.00m, 24000.00m, 5000),
                new Car("3", "3", "Ford", "Black", 2020, "GT", 35000.00m, 38000.00m, 15000),
                new Car("4", "4", "Chevrolet", "White", 2022, "LT", 40000.00m, 42000.00m, 2000),*/
                new Car(1, "1FTFW1EF5EKE12345", "Ford", "F-150", "Blue", 2020, "Lariat", 35000.00m, 37000.00m, 15000),
                new Car(2, "2G1FK3DJ1E9191234", "Chevrolet", "Camaro", "Red", 2021, "SS", 42000.00m, 45000.00m, 5000),
                new Car(3, "3N1CN7AP0KL810567", "Nissan", "Sentra", "White", 2019, "SV", 18000.00m, 20000.00m, 25000),
                new Car(11, "1FTFW1EF7EKD12345", "Ford", "F-150", "Black", 2018, "XLT", 30000.00m, 32000.00m, 25000),
                new Car(12, "5NPD84LF5KH123456", "Hyundai", "Elantra", "Blue", 2020, "SE", 19000.00m, 21000.00m, 15000),
                new Car(13, "WAUZZZF46JA123456", "Audi", "A4", "Gray", 2019, "Premium", 33000.00m, 35000.00m, 18000),
                new Car(14, "1C4HJXDNXJW123456", "Jeep", "Wrangler", "Green", 2021, "Sahara", 45000.00m, 47000.00m, 8000),
                new Car(15, "JN1CV6APXDM123456", "Nissan", "Altima", "White", 2018, "SV", 18000.00m, 20000.00m, 30000),
                new Car(16, "3GCUKRECXEG123456", "Chevrolet", "Silverado", "Silver", 2020, "LT", 40000.00m, 42000.00m, 12000),
                new Car(17, "5J6RW1H50JA123456", "Honda", "CR-V", "Red", 2019, "EX", 25000.00m, 27000.00m, 20000),
            };

            List<ICarInfo> temp2 = new List<ICarInfo>

            {
                /*new Car("5", "5", "Jeep", "Silver", 2021, "Trailhawk", 36000.00m, 38000.00m, 8000),
                new Car("6", "6", "Audi", "Gray", 2021, "Prestige", 55000.00m, 60000.00m, 3000),
                new Car("7", "7", "Tesla", "White", 2022, "Long Range", 65000.00m, 70000.00m, 1000),*/
                new Car(4, "4T1BF1FK6HU123456", "Toyota", "Camry", "Silver", 2022, "XSE", 30000.00m, 33000.00m, 5000),
                new Car(5, "5J8TB4H79GL003456", "Acura", "RDX", "Black", 2018, "Tech Package", 25000.00m, 27000.00m, 35000),
                new Car(6, "1C4RJFBG6LC123456", "Jeep", "Grand Cherokee", "Green", 2021, "Trailhawk", 40000.00m, 43000.00m, 10000),
            };

            List<ICarInfo> temp3 = new List<ICarInfo>
            {
                /*new Car("8", "8", "Nissan", "Green", 2021, "SV", 27000.00m, 29000.00m, 7000),
                new Car("9", "9", "Hyundai", "Yellow", 2020, "SEL", 23000.00m, 25000.00m, 12000),
                new Car("10", "10", "Mazda", "Purple", 2020, "Grand Touring", 28000.00m, 31000.00m, 6000)*/
                new Car(7, "1G1ZD5ST8LF123456", "Chevrolet", "Malibu", "Gray", 2020, "Premier", 27000.00m, 30000.00m, 15000),
                new Car(8, "WA1B4AFY5J2134567", "Audi", "Q5", "Blue", 2022, "Prestige", 55000.00m, 60000.00m, 8000),
                new Car(9, "5YJ3E1EA9MF123456", "Tesla", "Model 3", "White", 2023, "Performance", 65000.00m, 70000.00m, 1000),
                new Car(10, "KM8K3CA5XLU123456", "Hyundai", "Kona", "Yellow", 2021, "SEL", 22000.00m, 24000.00m, 12000),
            };

            List<ICarInfo> temp4 = new List<ICarInfo>
            {
                /*new Car("8", "8", "Nissan", "Green", 2021, "SV", 27000.00m, 29000.00m, 7000),
                new Car("9", "9", "Hyundai", "Yellow", 2020, "SEL", 23000.00m, 25000.00m, 12000),
                new Car("10", "10", "Mazda", "Purple", 2020, "Grand Touring", 28000.00m, 31000.00m, 6000)*/
                new Car(25, "JTMDFREV1HJ123456", "Toyota", "Highlander", "Red", 2021, "XSE", 40000.00m, 42000.00m, 7000),
                new Car(26, "1HGCV2F51MA123456", "Honda", "Accord", "Blue", 2022, "Touring", 32000.00m, 34000.00m, 3000),
                new Car(27, "4S3BNAF67G1234567", "Subaru", "Legacy", "Silver", 2020, "Limited", 28000.00m, 30000.00m, 10000),
                new Car(28, "1G1ZD5STXJF123456", "Chevrolet", "Malibu", "White", 2019, "LT", 25000.00m, 27000.00m, 20000),
                new Car(29, "5YFBURHE8MP123456", "Toyota", "Corolla", "Gray", 2021, "Hybrid", 24000.00m, 26000.00m, 5000),
                new Car(30, "KMHDU4AH4AU123456", "Hyundai", "Sonata", "Blue", 2018, "Sport", 20000.00m, 22000.00m, 30000)
            };

            List<ICarInfo> temp5 = new List<ICarInfo>
            {
                new Car(18, "1GNSKCKC9GR123456", "Chevrolet", "Tahoe", "Black", 2016, "LTZ", 55000.00m, 57000.00m, 35000),
                new Car(19, "2T3W1RFV8KW123456", "Toyota", "RAV4", "Blue", 2021, "XLE", 28000.00m, 30000.00m, 9000),
                new Car(20, "WDDGF8BB4AR123456", "Mercedes-Benz", "C300", "White", 2017, "4MATIC", 35000.00m, 37000.00m, 22000),
                new Car(21, "4T1BF1FK6FU123456", "Toyota", "Avalon", "Beige", 2018, "Touring", 32000.00m, 34000.00m, 25000),
                new Car(22, "1G1FB1RX0J1234567", "Chevrolet", "Camaro", "Yellow", 2021, "RS", 37000.00m, 39000.00m, 5000),
                new Car(23, "3VW567AU3LM123456", "Volkswagen", "Jetta", "Black", 2020, "SEL", 23000.00m, 25000.00m, 12000),
                new Car(24, "2HNYD28688H123456", "Acura", "MDX", "Gray", 2019, "Advance", 46000.00m, 48000.00m, 15000),
            };

            Info.Add(new Car("2", "1", "Toyota", "Red", 2020, "SE", 25000.00M, 27000.00M, 10000));
            Info.Add(new Car("4", "2", "F-150", "Red", 2020, "SE", 25000.00M, 27000.00M, 10000));
            Info.Add(new Car("3", "3", "4T1BF1FK0HU290123", "Red", 2020, "SE", 25000.00M, 27000.00M, 10000));

            Dealerships.Add(new Dealership("SuperCars Motors", temp1));
            Dealerships.Add(new Dealership("Luxury Auto Group", temp2));
            Dealerships.Add(new Dealership("Affordable Cars", temp3));
            Dealerships.Add(new Dealership("Prestige Auto Haven", temp4));
            Dealerships.Add(new Dealership("Budget Rides Emporium", temp5));

        }

        /// <summary>
        /// RealDatabase Constructor - used with actual SQL database
        /// </summary>
        public RealDatabase(SqlCarRepository carRepository, SqlDealerRepository dealerRepository)
        {
            _carRepository = carRepository;
            _dealerRepository = dealerRepository;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                var allCars = _carRepository.RetrieveAllCars();
                var allDealers = _dealerRepository.RetrieveAllDealers();


                foreach (Dealer dealer in allDealers)
                {
                    List<Order> order = (List<Order>)_dealerRepository.GetOrdersByDealer(dealer.DealerId);
                    List<ICarInfo> dealerCars = new List<ICarInfo>();

                    foreach(Order orderItem in order)
                    {
                        foreach(Car car in allCars)
                        {
                            if (car.CarID == orderItem.CarId)
                            {
                                dealerCars.Add(car);
                            }
                        }
                    }
                    Dealerships.Add(new Dealership(dealer.DealerName, dealerCars));
                }

                Info.AddRange(allCars);
                MessageBox.Show("It worked!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing database: {ex.Message}");
            }
        }
    }

}