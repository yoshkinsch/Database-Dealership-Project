using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;



namespace Server

{

    public interface ICarRepository1

    {

        Car CreateCar(int modelId, string vin, string color, int year, string trimPackage,

                      decimal purchasePrice, decimal listPrice, int mileage);

        Car FetchCar(int carId);

        Car GetCarByVIN(string vin);

        IReadOnlyList<Car> RetrieveCars();

    }

}