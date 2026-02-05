/*using System;

using System.Collections.Generic;

using System.Data.SqlClient;

using System.Data;

using System.Transactions;

namespace Server

{

    public class SqlCarRepository : ICarRepository

    {

        private readonly string connectionString;



        public SqlCarRepository(string connectionString)

        {

            this.connectionString = connectionString;

        }



        /// <summary> 

        /// Adds a car to the SQL Database 

        /// </summary> 

        /// <param name="modelId"></param> 

        /// <param name="vin"></param> 

        /// <param name="color"></param> 

        /// <param name="year"></param> 

        /// <param name="trimPackage"></param> 

        /// <param name="purchasePrice"></param> 

        /// <param name="listPrice"></param> 

        /// <param name="mileage"></param> 

        /// <returns></returns> 

        /// <exception cref="ArgumentException"></exception> 

        /// <exception cref="ArgumentOutOfRangeException"></exception> 

        public Car CreateCar(int modelId, string vin, string color, int year, string trimPackage,

                             decimal purchasePrice, decimal listPrice, int mileage)

        {

            // Validate parameters 

            if (string.IsNullOrWhiteSpace(vin))

                throw new ArgumentException("VIN cannot be null or empty.", nameof(vin));

            if (year < 1886)

                throw new ArgumentOutOfRangeException(nameof(year), "Year must be 1886 or later.");

            if (purchasePrice < 0 || listPrice < 0 || mileage < 0)

                throw new ArgumentOutOfRangeException("Price and mileage must be non-negative.");



            using (var transaction = new TransactionScope())

            {

                using (var connection = new SqlConnection(connectionString))

                {

                    using (var command = new SqlCommand("Vehicle.CreateCar", connection))

                    {

                        command.CommandType = CommandType.StoredProcedure;



                        command.Parameters.AddWithValue("ModelID", modelId);

                        command.Parameters.AddWithValue("VIN", vin);

                        command.Parameters.AddWithValue("Color", color);

                        command.Parameters.AddWithValue("Year", year);

                        command.Parameters.AddWithValue("TrimPackage", trimPackage);

                        command.Parameters.AddWithValue("PurchasePrice", purchasePrice);

                        command.Parameters.AddWithValue("ListPrice", listPrice);

                        command.Parameters.AddWithValue("Mileage", mileage);



                        var p = command.Parameters.Add("CarID", SqlDbType.Int);

                        p.Direction = ParameterDirection.Output;



                        connection.Open();



                        command.ExecuteNonQuery();



                        transaction.Complete();



                        var carId = (int)command.Parameters["CarID"].Value;



                        return new Car(carId, "1", vin, color, year, trimPackage, purchasePrice, listPrice, mileage);

                    }

                }

            }

        }



        public Car FetchCar(int carId)

        {

            using (var connection = new SqlConnection(connectionString))

            {

                using (var command = new SqlCommand("Vehicle.FetchCar", connection))

                {

                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("CarID", carId);



                    connection.Open();



                    using (var reader = command.ExecuteReader())

                    {

                        var car = TranslateCar(reader);



                        if (car == null)

                            throw new RecordNotFoundException($"Car with ID {carId} not found.");



                        return car;

                    }

                }

            }

        }



        public Car GetCarByVIN(string vin)

        {

            using (var connection = new SqlConnection(connectionString))

            {

                using (var command = new SqlCommand("Vehicle.GetCarByVIN", connection))

                {

                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("VIN", vin);



                    connection.Open();



                    using (var reader = command.ExecuteReader())

                        return TranslateCar(reader);

                }

            }

        }



        public IReadOnlyList<Car> RetrieveCars()

        {

            using (var connection = new SqlConnection(connectionString))

            {

                using (var command = new SqlCommand("Vehicle.RetrieveCars", connection))

                {

                    command.CommandType = CommandType.StoredProcedure;



                    connection.Open();



                    using (var reader = command.ExecuteReader())

                        return TranslateCars(reader);

                }

            }

        }



        private Car TranslateCar(SqlDataReader reader)

        {

            var carIdOrdinal = reader.GetOrdinal("CarID");

            var modelIdOrdinal = reader.GetOrdinal("ModelID");

            var vinOrdinal = reader.GetOrdinal("VIN");

            var colorOrdinal = reader.GetOrdinal("Color");

            var yearOrdinal = reader.GetOrdinal("Year");

            var trimPackageOrdinal = reader.GetOrdinal("TrimPackage");

            var purchasePriceOrdinal = reader.GetOrdinal("PurchasePrice");

            var listPriceOrdinal = reader.GetOrdinal("ListPrice");

            var mileageOrdinal = reader.GetOrdinal("Mileage");



            if (!reader.Read())

                return null;



            return new Car(

                reader.GetInt32(carIdOrdinal),

                //reader.GetInt32(modelIdOrdinal), 

                "3",

                reader.GetString(vinOrdinal),

                reader.GetString(colorOrdinal),

                reader.GetInt32(yearOrdinal),

                reader.GetString(trimPackageOrdinal),

                reader.GetDecimal(purchasePriceOrdinal),

                reader.GetDecimal(listPriceOrdinal),

                reader.GetInt32(mileageOrdinal)

            );

        }



        private IReadOnlyList<Car> TranslateCars(SqlDataReader reader)

        {

            var cars = new List<Car>();



            var carIdOrdinal = reader.GetOrdinal("CarID");

            var modelIdOrdinal = reader.GetOrdinal("ModelID");

            var vinOrdinal = reader.GetOrdinal("VIN");

            var colorOrdinal = reader.GetOrdinal("Color");

            var yearOrdinal = reader.GetOrdinal("Year");

            var trimPackageOrdinal = reader.GetOrdinal("TrimPackage");

            var purchasePriceOrdinal = reader.GetOrdinal("PurchasePrice");

            var listPriceOrdinal = reader.GetOrdinal("ListPrice");

            var mileageOrdinal = reader.GetOrdinal("Mileage");



            while (reader.Read())

            {

                cars.Add(new Car(

                    reader.GetInt32(carIdOrdinal),

                    //reader.GetInt32(modelIdOrdinal), 

                    "4",

                    reader.GetString(vinOrdinal),

                    reader.GetString(colorOrdinal),

                    reader.GetInt32(yearOrdinal),

                    reader.GetString(trimPackageOrdinal),

                    reader.GetDecimal(purchasePriceOrdinal),

                    reader.GetDecimal(listPriceOrdinal),

                    reader.GetInt32(mileageOrdinal)

                ));

            }



            return cars;

        }

    }

}*/