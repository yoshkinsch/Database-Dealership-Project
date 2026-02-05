using Library;
using Server.InterfaceRepositories;
using Server.Models;
using Server.SqlRepositories;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;


namespace Server
{
    /// <summary> 
    /// MainServer controller that communicates 
    /// </summary> 
    public class MainServerController
    {
        // Delegates 
        private UpdateLists ListUpdate;
        private UpdateListsCar ListUpdateCars;
        private UpdateClientList ClientList;
        private UpdateClientListCar ClientListCar;
        private RealDatabase Database;
        private CloseForm closeFormDel;
        private OpenForm openFormDel;
        private Server.InterfaceRepositories.ICarRepository CarRepository;

        //Repositories
        private readonly SqlCarRepository _carRepository;
        private readonly SqlDealerRepository _dealerRepository;
        private readonly SqlSalesPersonRepository _salesPersonRepository;
        private readonly SqlCustomerRepository _customerRepository;
        private readonly SqlOrderRepository _orderRepository;

        //private readonly string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=CarDataBase;Integrated Security=True;";
        

        /// <summary> 
        /// List of accounts 
        /// </summary> 
        public List<IAccount> Accounts = new List<IAccount>();

        /// <summary> 
        /// List of accounts logged in 
        /// </summary> 
        public List<string> AccountsLoggedin = new List<string>();

        /// <summary> 
        ///// MainServerController constructor 
        /// </summary> 
        /// <param name="dataBase"></param> 
        public MainServerController(RealDatabase dataBase, UpdateListsCar listUpdate, Server.InterfaceRepositories.ICarRepository carRepository)
        {
            Database = dataBase;
            ListUpdateCars = listUpdate;
            CarRepository = carRepository;
            
            LoadAccounts();
            UpdateListsCar(dataBase.Dealerships, AccountsLoggedin);

            PopulateDatabaseWithCars();
        }



        /// <summary> 
        /// MainServerController constructor 
        /// </summary> 
        /// <param name="dataBase"></param> 
        public MainServerController(RealDatabase dataBase, UpdateListsCar listUpdate,
            SqlCarRepository sqlCar, SqlDealerRepository dealer, SqlCustomerRepository cust,
            SqlSalesPersonRepository sp, SqlOrderRepository order)
        {
            Database = dataBase;
            _carRepository = sqlCar;
            _dealerRepository = dealer;
            _customerRepository = cust;
            _salesPersonRepository = sp;
            _orderRepository = order;

            ListUpdateCars = listUpdate;
            LoadAccounts();
            UpdateListsCar(dataBase.Dealerships, AccountsLoggedin);
            //PopulateDatabaseWithCars(); //Database is populated when initialized
        }


        private void PopulateDatabaseWithCars() 
        {
            try
            {
                var cars = _carRepository.RetrieveAllCars();
                
                foreach (var car in cars)
                {
                    Database.Info.Add(car);
                }
                ClientListCar(Database.Info);
                UpdateListsCar(Database.Dealerships, AccountsLoggedin);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error populating database with cars: {ex.Message}");
            }
        }

        /// <summary> 
        /// Sets delegate values 
        /// </summary> 
        /// <param name="listUpdate"></param> 
        /// <param name="clientList"></param> 
        public void SetUpdateClientList(UpdateClientList clientList) { ClientList = clientList; }

        public void RemoveUser(string username)
        {
            AccountsLoggedin.Remove(username);
            UpdateLists(null, AccountsLoggedin);
        }

        /// <summary> 
        /// Handles client login logic and checks 
        /// </summary> 
        /// <param name="username"></param> 
        /// <param name="password"></param> 
        /// <returns></returns> 
        public bool ClientLogin(string username, string password)
        {
            bool isNewUser = true;
            foreach (Account a in Accounts)
            {
                if (a.Username == username)
                {
                    isNewUser = false;
                    // User entered correct password, proceed to login 
                    if (a.Password == password)
                    {
                        if (a.admin)
                        {
                            return false;
                        }
                        AccountsLoggedin.Add(username);
                        UpdateLists(null, AccountsLoggedin);
                        return true;
                    }
                    // User entered wrong password 
                    else
                    {
                        return false;
                    }
                }
            }
            // New user: Create new account 
            if (isNewUser)
            {
                bool isAdmin = false;
                Account newAccount = new Account(username, password, isAdmin);
                Accounts.Add(newAccount);
                SaveAccountToFile(newAccount);
            }
            return false;
        }

        /// <summary> 
        ///  Handles admin login logic and checks 
        /// </summary> 
        /// <param name="username"></param> 
        /// <param name="password"></param> 
        /// <returns></returns> 
        public bool AdminLogin(string username, string password)
        {
            bool isNewUser = true;
            foreach (Account a in Accounts)
            {
                if (a.Username == username)
                {
                    isNewUser = false;
                    // User entered correct password, proceed to login 
                    if (a.Password == password)
                    {
                        if (a.admin)
                        {
                            openFormDel();
                            closeFormDel();
                        }
                        return true;
                    }
                    // User entered wrong password 
                    else
                    {
                        MessageBox.Show("Invalid password. Please enter the correct password.");
                        return false;
                    }
                }
            }
            // New user: Create new account 
            if (isNewUser)
            {
                bool isAdmin = false;
                Account newAccount = new Account(username, password, isAdmin);
                Accounts.Add(newAccount);
                SaveAccountToFile(newAccount);
                // Show a message for successful login  
                MessageBox.Show("Account Created");
            }
            else
            {
                // Show error message 
                MessageBox.Show("Invalid credentials. Try again.");
            }
            return false;
        }

        /// <summary> 
        /// Saves new accounts to the "Accounts.txt" text-file 
        /// </summary> 
        /// <param name="account"></param> 
        private void SaveAccountToFile(Account account)
        {
            string filePath = Path.GetFullPath("Accounts.txt");
            try
            {
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    string accountInfo = $"\n{account.Username} {account.Password} {(account.admin ? 1 : 0)}";
                    sw.WriteLine(accountInfo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving account to file: {ex.Message}");
            }
        }

        /// <summary> 
        /// Update the product list 
        /// </summary> 
        /// <param name="p"></param> 
        /// <param name="a"></param> 
        public void UpdateLists(List<IProduct> p = null, List<string> a = null) { ListUpdate(p, a); }

        public void UpdateListsCar(List<IDealership> p = null, List<string> a = null) { ListUpdateCars(p, a); }

        /// <summary> 
        /// Sends a list of products to the client 
        /// </summary> 
        /// <param name="products"></param> 
        public void AddProduct(List<IProduct> products)
        {
            UpdateListsCar(Database.Dealerships);
        }

        /// <summary> 
        /// Handles user requests 
        /// </summary> 
        /// <param name="username"></param> 
        /// <param name="type"></param> 
        /// <summary> 
        /// Loads the accounts from the "Accounts.txt" text file into a list 
        /// </summary> 
        public void LoadAccounts()
        {

            string filePath = Path.GetFullPath("Ac");

            if (File.Exists(filePath))
            {
                StreamReader sr = new StreamReader(filePath);
                while (!sr.EndOfStream)
                {
                    string[] AccountData = sr.ReadLine().Split(' ');
                    bool admin = false;
                    if (AccountData[2] == "1")
                    {
                        admin = true;
                    }
                    Account acc = new Account(AccountData[0], AccountData[1], admin);
                    Accounts.Add(acc);
                }
                sr.Close();
            }
            else
            {
                StreamWriter sw = new StreamWriter("Accounts.txt");
                sw.WriteLine("admin1 1234 1");
                sw.WriteLine("admin3 4321 1");
                Account acc = new Account("admin1", "1234", true);
                Accounts.Add(acc);
                Account acc1 = new Account("admin2", "4321", true);
                Accounts.Add(acc1);
                sw.Close();
            }
        }

        /// <summary> 
        /// Close form delegate 
        /// </summary> 
        /// <param name="closeForm"></param> 
        public void SetCloseFormDel(CloseForm closeForm) { closeFormDel = closeForm; }

        /// <summary> 
        /// Close LoginForm delegate 
        /// </summary> 
        public void CloseLoginForm() { closeFormDel(); }

        /// <summary> 
        /// OpenForm delegate 
        /// </summary> 
        /// <param name="openForm"></param> 
        public void SetOpenFormDel(OpenForm openForm) { openFormDel = openForm; }



        /// <summary> 
        /// Generic OpenForm delegate 
        /// </summary> 
        public void OpenForm() { openFormDel(); }

        /// <summary> 
        /// OpenAddProducts delegate 
        /// </summary> 
        public void OpenAddProductForm()
        {
            AddProductForm newAddProductForm = new AddProductForm(AddProduct);
            newAddProductForm.Show();
        }

        /// <summary>
        /// This method relates to the ICarRepository in the Server Side
        /// </summary>
        public IReadOnlyList<Car> GetFilteredCars(string color = null, int? year = null, string trimPackage = null)
        {
            try
            {
                return CarRepository.GetCarsByAttributes(color, year, trimPackage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching filtered cars: {ex.Message}");
                return new List<Car>(); // Return an empty list if there's an error
            }
        }

        public void OpenCarDetails()
        {
            //CarInfo newCarInfo = new CarInfo(car, false);
            //newCarInfo.Show();
        }

        public void DeleteCar(Car car)
        {
            foreach (Dealership d in Database.Dealerships)
            {
                for (int i = d.Cars.Count - 1; i >= 0; i--)
                {
                    if (car.CarID == d.Cars[i].CarID)
                    {
                        _carRepository.DeleteCar(car.CarID); // Removes car from database
                        d.Cars.RemoveAt(i); // Safely removes the car
                    }
                }
                int count = d.Cars.Count;
            }
            
        }

        public void AddCar(Dealership dealership, Car car)
        {
            try
            {
                Dealer dealer = _dealerRepository.GetDealerByName(dealership.Name); // Grabs dealer info from dealer name
                Customer customer = _customerRepository.GetCustomerById(6); // ID 6 is our "holding_customer" in the customer table
                                                                            // this is used to hold multiple orders until a customer wants to order the car
                List<SalesPerson> salesPerson = _salesPersonRepository.GetSalesPersonsByDealerId(dealer.DealerId);
                // Use a random number to assign a salesperson in the SP table a new order
                Random random = new Random();
                int randomNumber = random.Next(salesPerson.Count);
                SalesPerson person = salesPerson[randomNumber];

                int orderId; //Used to store the OrderId in case
                int carId = _carRepository.SaveCar(car); //Adds car to sql database
                _orderRepository.CreateOrder(carId, customer.CustomerId, person.SalesPersonId, car.ListPrice, out orderId);

                MessageBox.Show("New car made! Order Number: " + orderId);

                dealership.Cars.Add(car);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Trouble creating car: " + ex.Message);
            }
        }

        public List<ICarInfo> FilterBy(Dealership dealership, string make, string year)
        {
            List<ICarInfo> carInfos = new List<ICarInfo>();
            if (year == "")
            {
                foreach (Car c in dealership.Cars)
                {
                    if (c.Make.Equals(make))
                    {
                        carInfos.Add(c);
                    }
                }
                return carInfos;
            } else if (make == "")
            {
                int yearNumber = int.Parse(year);
                foreach (Car c in dealership.Cars)
                {
                    if (c.Year == yearNumber)
                    {
                        carInfos.Add(c);
                    }
                }
                return carInfos;
            }
            else
            {
                int yearNumber = int.Parse(year);
                foreach (Car c in dealership.Cars)
                {
                    if (c.Year == yearNumber && c.Make.Equals(make))
                    {
                        carInfos.Add(c);
                    }
                }
                return carInfos;
            }
            
        }

    }
}