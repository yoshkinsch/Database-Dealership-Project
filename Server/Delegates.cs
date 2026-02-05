using Library;

using System;

using System.Collections.Generic;

using System.Linq;

using System.Text;

using System.Threading.Tasks;



namespace Server

{

    // Delegates 

    public delegate void BidEnded(IProduct p);

    public delegate bool ClientLogin(string username, string password);

    public delegate void PlaceBid(IProduct product, double bid, string username);

    public delegate void AddProductDel(List<IProduct> products);

    public delegate void UpdateClientList(List<IProduct> products, string username = null);

    public delegate void UpdateClientListCar(List<ICarInfo> cars);

    public delegate void UpdateLists(List<IProduct> p = null, List<string> a = null);

    public delegate void UpdateListsCar(List<IDealership> p = null, List<string> a = null);

    public delegate void CloseForm();

    public delegate void OpenForm();

    public delegate void HandleUserRequestDel(string username, WSSRequestType type);

    public delegate void RemoveUserDel(string username);

    public delegate void DeleteCar(Car car);

    public delegate void AddCar(Dealership dealership, Car car);

    public delegate List<ICarInfo> FilterBy(Dealership dealership, string make, string year);

}
