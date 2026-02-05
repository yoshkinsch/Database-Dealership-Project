using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Transactions;
using Server.InterfaceRepositories;
using Server.Models;

namespace Server.SqlRepositories
{
    public class SqlCarRepository : ICarRepository
    {
        private readonly string connectionString;

        public SqlCarRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public IReadOnlyList<Car> GetCarsByAttributes(string color = null, int? year = null, string trimPackage = null)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.GetCarsByAttributes", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters for filtering, with NULL as the default value
                command.Parameters.AddWithValue("@Color", (object)color ?? DBNull.Value);
                command.Parameters.AddWithValue("@Year", (object)year ?? DBNull.Value);
                command.Parameters.AddWithValue("@TrimPackage", (object)trimPackage ?? DBNull.Value);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var cars = new List<Car>();
                    while (reader.Read())
                    {
                        var car = new Car(
                            reader.GetInt32(reader.GetOrdinal("CarID")),
                            reader.GetString(reader.GetOrdinal("VIN")),
                            reader.GetString(reader.GetOrdinal("Make")),
                            reader.GetString(reader.GetOrdinal("Model")),
                            reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                            reader.GetInt32(reader.GetOrdinal("Year")),
                            reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage")),
                            reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                            reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                            reader.GetInt32(reader.GetOrdinal("Mileage"))
                        );
                        cars.Add(car);
                    }

                    return cars; // Return the list of cars
                }
            }
        }

        public Car RetrieveCarById(int carId)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.RetrieveCarById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CarId", carId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    return reader.Read() ? TranslateCar(reader) : null;
                }
            }
        }

        public IReadOnlyList<Car> RetrieveAllCars()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.RetrieveAllCars", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var cars = new List<Car>();
                    while (reader.Read())
                    {
                        var carId = reader.GetInt32(reader.GetOrdinal("CarID"));
                        var vin = reader.GetString(reader.GetOrdinal("VIN"));
                        var modelId = reader.GetInt32(reader.GetOrdinal("ModelID"));
                        var color = reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color"));
                        var year = reader.GetInt32(reader.GetOrdinal("Year"));
                        var trimPackage = reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage"));
                        var purchasePrice = reader.GetDecimal(reader.GetOrdinal("PurchasePrice"));
                        var listPrice = reader.GetDecimal(reader.GetOrdinal("ListPrice"));
                        var mileage = reader.GetInt32(reader.GetOrdinal("Mileage"));

                        // Now use the GetModelName method to get Make and Model names
                        var (makeName, modelName) = GetModelName(modelId);

                        // Add the car to the list with translated Make and Model names
                        var car = new Car(
                            carId,
                            vin,
                            makeName, // Use the retrieved MakeName
                            modelName, // Use the retrieved ModelName
                            color,
                            year,
                            trimPackage,
                            purchasePrice,
                            listPrice,
                            mileage
                        );
                        cars.Add(car);
                    }

                    return cars;
                }
            }
        }

        public int SaveCar(Car car)
        {
            using (var transaction = new TransactionScope())
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.SaveCar", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@VIN", car.VIN);
                command.Parameters.AddWithValue("@ModelName", car.Model);
                command.Parameters.AddWithValue("@MakeName", car.Make);
                command.Parameters.AddWithValue("@Color", car.Color);
                command.Parameters.AddWithValue("@Year", car.Year);
                command.Parameters.AddWithValue("@TrimPackage", car.TrimPackage);
                command.Parameters.AddWithValue("@PurchasePrice", car.PurchasePrice);
                command.Parameters.AddWithValue("@ListPrice", car.ListPrice);
                command.Parameters.AddWithValue("@Mileage", car.Mileage);

                var carIdParam = new SqlParameter("@CarID", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(carIdParam);

                connection.Open();
                command.ExecuteNonQuery();
                int carId = (int)carIdParam.Value;
                transaction.Complete();

                return carId;
            }
        }

        public void UpdateCar(Car car)
        {
            
            using (var transaction = new TransactionScope())
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.UpdateCar", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CarId", car.CarID);
                command.Parameters.AddWithValue("@VIN", car.VIN);
                command.Parameters.AddWithValue("@MakeName", car.Make);
                command.Parameters.AddWithValue("@ModelName", car.Model);
                command.Parameters.AddWithValue("@Color", car.Color);
                command.Parameters.AddWithValue("@Year", car.Year);
                command.Parameters.AddWithValue("@TrimPackage", car.TrimPackage);
                command.Parameters.AddWithValue("@PurchasePrice", car.PurchasePrice);
                command.Parameters.AddWithValue("@ListPrice", car.ListPrice);
                command.Parameters.AddWithValue("@Mileage", car.Mileage);

                connection.Open();
                command.ExecuteNonQuery();
                transaction.Complete();
            }
        }

        public void DeleteCar(int carId)
        {
            using (var transaction = new TransactionScope())
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.DeleteCar", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CarId", carId);

                connection.Open();
                command.ExecuteNonQuery();
                transaction.Complete();
            }
        }

        // This method takes a modelID and returns the make name and model name
        // From the database
        public (string MakeName, string ModelName) GetModelName(int modelId)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.GetModelName", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ModelID", modelId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        var makeName = reader.GetString(reader.GetOrdinal("MakeName"));
                        var modelName = reader.GetString(reader.GetOrdinal("ModelName"));
                        return (makeName, modelName);
                    }
                    else
                    {
                        return (null, null); // Return null if no results are found
                    }
                }
            }
        }

        public List<Model> GetAllModels()
        {
            List<Model> models = new List<Model>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Create the command to execute the stored procedure
                    using (SqlCommand command = new SqlCommand("Vehicle.GetAllModels", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Execute the command and read the data
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Use the parameterized constructor to create a new Model object
                                Model model = new Model(
                                    reader.GetInt32(reader.GetOrdinal("ModelID")), // ModelId
                                    reader.GetInt32(reader.GetOrdinal("MakeID")),  // MakeId
                                    reader.GetString(reader.GetOrdinal("Name"))    // Name
                                );
                                models.Add(model);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that may occur
                    Console.WriteLine("Error fetching models: " + ex.Message);
                }
            }

            return models;
        }

        public List<Make> GetAllMakes()
        {
            List<Make> makes = new List<Make>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Create the command to execute the stored procedure
                    using (SqlCommand command = new SqlCommand("Vehicle.GetAllMakes", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Execute the command and read the data
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Use the parameterized constructor to create a new Make object
                                Make make = new Make(
                                    reader.GetInt32(reader.GetOrdinal("MakeID")), // MakeId
                                    reader.GetString(reader.GetOrdinal("Name"))  // Name
                                );
                                makes.Add(make);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Handle any exceptions that may occur
                    Console.WriteLine("Error fetching makes: " + ex.Message);
                }
            }

            return makes;
        }

        public Car RetrieveCarDetails(int carId)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("Vehicle.GetCarDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CarID", carId);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Car(
                            reader.GetInt32(reader.GetOrdinal("CarID")),
                            reader.GetString(reader.GetOrdinal("VIN")),
                            reader.GetString(reader.GetOrdinal("Make")),
                            reader.GetString(reader.GetOrdinal("Model")),
                            reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                            reader.GetInt32(reader.GetOrdinal("Year")),
                            reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage")),
                            reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                            reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                            reader.GetInt32(reader.GetOrdinal("Mileage"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public IReadOnlyList<Car> RetrieveCarsWithinPriceRange(decimal minPrice, decimal maxPrice)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarsWithinPriceRange", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@MinPrice", minPrice);
                command.Parameters.AddWithValue("@MaxPrice", maxPrice);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var cars = new List<Car>();
                    while (reader.Read())
                    {
                        cars.Add(new Car(
                            reader.GetInt32(reader.GetOrdinal("CarID")),
                            reader.GetString(reader.GetOrdinal("VIN")),
                            reader.GetString(reader.GetOrdinal("Make")),
                            reader.GetString(reader.GetOrdinal("Model")),
                            reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                            reader.GetInt32(reader.GetOrdinal("Year")),
                            reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage")),
                            reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                            reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                            reader.GetInt32(reader.GetOrdinal("Mileage"))
                        ));
                    }

                    return cars;
                }
            }
        }

        private Car TranslateCar(SqlDataReader reader)
        {
            return new Car(
                reader.GetInt32(reader.GetOrdinal("CarID")),
                reader.GetString(reader.GetOrdinal("VIN")),
                reader.GetString(reader.GetOrdinal("Make")),
                reader.GetString(reader.GetOrdinal("Model")),
                reader.IsDBNull(reader.GetOrdinal("Color")) ? null : reader.GetString(reader.GetOrdinal("Color")),
                reader.GetInt32(reader.GetOrdinal("Year")),
                reader.IsDBNull(reader.GetOrdinal("TrimPackage")) ? null : reader.GetString(reader.GetOrdinal("TrimPackage")),
                reader.GetDecimal(reader.GetOrdinal("PurchasePrice")),
                reader.GetDecimal(reader.GetOrdinal("ListPrice")),
                reader.GetInt32(reader.GetOrdinal("Mileage"))
            );
        }

    }
}
