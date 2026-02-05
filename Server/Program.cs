using Library;
using Server.SqlRepositories;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;



namespace Server
{
    public static class Program
    {
        /// <summary> 
        /// The main entry point for the application. 
        /// </summary> 
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();

            Application.SetCompatibleTextRenderingDefault(false);

            // Setting up Sql Database and inserting data
            
            string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=CarDataBase;Integrated Security=True;";
            

            ServerForm sf = new ServerForm();
            

            sf.Show(); sf.Hide(); // I don't know... this fixes stuff 

            // Sql Repos initalized
            SqlDealerRepository sqlDealer = new SqlDealerRepository(connectionString);
            SqlCarRepository sqlCar = new SqlCarRepository(connectionString);
            SqlCustomerRepository sqlCust = new SqlCustomerRepository(connectionString);
            SqlSalesPersonRepository sqlSP = new SqlSalesPersonRepository(connectionString);
            SqlOrderRepository sqlOrder = new SqlOrderRepository(connectionString);

            RealDatabase rd = new RealDatabase(sqlCar, sqlDealer);

            MainServerController msc = new MainServerController(rd, sf.updateListDelCar, sqlCar, sqlDealer, sqlCust, sqlSP, sqlOrder);
            LoginForm lf = new LoginForm(msc.AdminLogin);
            #region SQLConnectionEx
            /*
            SqlConnection conn = new SqlConnection(
            new SqlConnectionStringBuilder()
            {
                DataSource = "(localdb)\\MSSQLLocalDb",
                InitialCatalog = "CarDataBase",
                IntegratedSecurity = true
                //UserID = "MSI\\carso",
                //Password = ""
            }.ConnectionString
            );
            */
            //string connection = conn.ConnectionString;

            //var carRepository = new SqlCarRepository(connection);
            /*
            try
            {
                carRepository.DeleteCar(7);
                MessageBox.Show("Car deleted!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Car was not deleted" + ex.Message);
            }
            */

            // Define the car details
            /*
            var newCar = new Car(
                vin: "1HGBH41JXMN109187",   // Example VIN (ensure it's 17 characters long)
                make : "Toyota",
                model: "Corolla",             // Existing model name
                color: "Blue",                // Optional, can be null
                year: 2022,
                trimPackage: "Sport",         // Optional, can be null
                purchasePrice: 22000.00m,
                listPrice: 25000.00m,
                mileage: 15000                // Mileage
            );

            try
            {
                // Insert the car into the database
                carRepository.SaveCar(newCar);
                MessageBox.Show("Car inserted successfully!");
            }
            catch (Exception ex)
            {
                // Handle any errors that occur during the insert operation
                MessageBox.Show($"Error: {ex.Message}");
            }
            */
            //SqlCarRepository sqlCar = new SqlCarRepository(conn.ConnectionString);
            #endregion

            

            msc.SetCloseFormDel(lf.CloseLoginForm);

            msc.SetOpenFormDel(sf.OpenServerForm);

            //sf.SetOpenAddProductForm(msc.AddCar);
            sf.AddCarRepo(sqlCar);
            sf.AddDealerRepo(sqlDealer);
            sf.SetAddDel(msc.AddCar);
            sf.SetDeleteCarDel(msc.DeleteCar);
            sf.SetFilterByMakeDel(msc.FilterBy);
            //sf.SetAdd


            lf.Show();

            Application.Run();

        }

    }

}