using System.Collections.Generic;

namespace Server.InterfaceRepositories
{
    public interface ICarRepository
    {
        /// <summary>
        /// Retrieve a car by its ID.
        /// </summary>
        /// <param name="carId">The ID of the car to retrieve.</param>
        /// <returns>The car object if found, or null if not found.</returns>
        Car RetrieveCarById(int carId);

        /// <summary>
        /// Retrieve all cars in the repository.
        /// </summary>
        /// <returns>A read-only list of all cars.</returns>
        IReadOnlyList<Car> RetrieveAllCars();

        /// <summary>
        /// Save a new car to the repository.
        /// </summary>
        /// <param name="car">The car object to save.</param>
        int SaveCar(Car car);

        /// <summary>
        /// Update an existing car in the repository.
        /// </summary>
        /// <param name="car">The car object with updated data.</param>
        void UpdateCar(Car car);

        /// <summary>
        /// Delete a car by its ID.
        /// </summary>
        /// <param name="carId">The ID of the car to delete.</param>
        void DeleteCar(int carId);

        //Filters a car by attributes and returns a list of cars with those attributes
        IReadOnlyList<Car> GetCarsByAttributes(string color = null, int? year = null, string trimPackage = null);
    }
}
