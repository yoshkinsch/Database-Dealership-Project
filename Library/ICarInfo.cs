using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;



namespace Library

{

    public interface ICarInfo

    {

        /// <summary> 

        /// Car's username 

        /// </summary> 

        int CarID { get; set; }



        string Make { get; set; }



        /// <summary> 

        /// Car's Model ID 

        /// </summary> 

        //int ModelID { get; set; } 



        string Model { get; set; }



        /// <summary> 

        /// Car's VIN 

        /// </summary> 

        string VIN { get; set; }



        /// <summary> 

        /// Car's color 

        /// </summary> 

        string Color { get; set; }



        /// <summary> 

        /// Car's TrimPackage 

        /// </summary> 

        string TrimPackage { get; set; }



        /// <summary> 

        /// Car's Purchase Price 

        /// </summary> 

        decimal PurchasePrice { get; set; }



        /// <summary> 

        /// The price of the car 

        /// </summary> 

        decimal ListPrice { get; set; }



        /// <summary> 

        /// The year of the car 

        /// </summary> 

        int Year { get; set; }



        /// <summary> 

        /// Car's mileage 

        /// </summary> 

        int Mileage { get; set; }



        /// <summary> 

        /// The Dealership the car belongs to 

        /// </summary> 

        //int DealershipID { get; set; } 









    }

}