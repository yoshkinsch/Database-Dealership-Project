using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Library;
using Server.InterfaceRepositories;
using Server.SqlRepositories;
using Server.Models;


namespace Server
{
    /// <summary> 
    /// Server form for admin access 
    /// </summary> 
    public partial class ServerForm : Form
    {
        // Delegates 
        private BidEnded BidEndedDel;
        private OpenForm openAddProductForm;
        private OpenForm openAddCar;

        private OpenForm openDetails;

        private BindingSource productSource;

        private BindingSource clientSource;

        private Dealership currentDealership;

        private DeleteCar deleteCar;

        private AddCar _addCar;

        private FilterBy _filterBy;

        private SqlCarRepository _carRepository;

        private IReadOnlyList<Car> _cars;

        private SqlDealerRepository _dealerRepository;

        List<Dealer> _dealers;

        private int sqlSetup = 0;

        /// <summary> 

        /// ServerForm constructor 

        /// </summary> 

        public ServerForm()

        {

            InitializeComponent();

            productSource = new BindingSource();

            productSource.DataSource = null;

            uxServerProductList.DataSource = productSource;

            uxServerProductList.DisplayMember = "Name";



            clientSource = new BindingSource();

            clientSource.DataSource = null;

            uxClientList.DataSource = clientSource;

            


            // Load inital products from the RealDatabase 

            //LoadInitialProducts(); 

            //LoadUsers(); 

            productSource.ResetBindings(false);

            clientSource.ResetBindings(false);

            /*
            comboBox1.Items.Add("Toyota");
            comboBox1.Items.Add("Honda");
            comboBox1.Items.Add("Chevrolet");
            comboBox1.Items.Add("Ford");
            comboBox1.Items.Add("BMW");

            uxByYear.Items.Add("2019");
            uxByYear.Items.Add("2020");
            uxByYear.Items.Add("2021");
            uxByYear.Items.Add("2022");
            uxByYear.Items.Add("2023");
            */
        }

        public void AddCarRepo(SqlCarRepository carRepository)
        {
            _carRepository = carRepository;
            _cars = _carRepository.RetrieveAllCars();
            FillComboBoxes();
        }

        public void AddDealerRepo(SqlDealerRepository dealerRepository)
        {
            _dealerRepository = dealerRepository;
            Dealer dealer = _dealerRepository.GetDealerByName(currentDealership.Name);

            GetAverageMiles(dealer);
            GetCarCountByDealer();
            GetTotalSalesFromDealer();
            GetAveragePrices();
        }

        private void GetAverageMiles(Dealer dealer)
        {
            double averageMilesOfCars = _dealerRepository.GetAverageMileageByDealer(dealer.DealerId);

            avgCarLabel.Text = "Avg Miles: " + averageMilesOfCars;
            sqlSetup++;
        }

        private void GetCarCountByDealer()
        {
            Dictionary<string, int> dealerAndCarCount = _dealerRepository.GetTotalCarsByDealership();
            int totalCars = dealerAndCarCount[currentDealership.Name];
            label2.Text = "Cars (" + totalCars + ")";
        }

        private void GetTotalSalesFromDealer()
        {
            Dictionary<string, decimal> dealersAndSalesAmount = _dealerRepository.GetTotalSalesByDealer();
            decimal totalSales = dealersAndSalesAmount[currentDealership.Name];
            dealerSalesLabel.Text = "Total Sales from " + currentDealership.Name + ": " + totalSales.ToString("C");
        }

        private void GetAveragePrices()
        {
            Dictionary<string, decimal> dealerAndAvgPriceCars = _dealerRepository.GetAveragePriceByDealer();
            decimal avgPriceOfCars = dealerAndAvgPriceCars[currentDealership.Name];
            avgPriceLabel.Text = "Average Price of Cars: " + avgPriceOfCars.ToString("C");
        }


        private void FillComboBoxes()
        {
            List<Make> makes = _carRepository.GetAllMakes();

            foreach(Make make in makes)
            {
                comboBox1.Items.Add(make.Name);
            }

            IReadOnlyList<Car> sortedCars = _cars.OrderBy(car => car.Year).ToList();
            foreach (Car car in sortedCars)
            {
                if (!uxByYear.Items.Contains(car.Year))
                {
                    uxByYear.Items.Add(car.Year);
                }
            }

        }

        protected override void OnClosed(EventArgs e)

        {

            base.OnClosed(e);

            Application.Exit();

        }



        /// <summary> 

        /// Implements updatelist delegate 

        /// </summary> 

        /// <param name="NewProducts"></param> 

        /// <param name="acc"></param> 

        /*public void updatelistdel(List<IProduct> NewProducts = null, List<string> acc = null) 

        { 

            Invoke(new Action(() => 

            { 

                if (NewProducts != null) 

                { 

                    productSource.DataSource = NewProducts; 

                    uxServerProductList.DisplayMember = "Name"; 

                    productSource.ResetBindings(false); 

                } 

             

                if (acc != null) 

                { 

                    clientSource.DataSource = acc; 

                    clientSource.ResetBindings(false); 

                } 

            })); 

        }*/



        public void updateListDelCar(List<IDealership> newCars = null, List<string> acc = null)

        {

            Invoke(new Action(() =>

            {

                if (newCars != null)

                {

                    productSource.DataSource = newCars;

                    uxServerProductList.DisplayMember = "Name";

                    productSource.ResetBindings(false);

                }



                if (acc != null)

                {

                    clientSource.DataSource = acc;

                    clientSource.ResetBindings(false);

                }

            }));

        }



        /// <summary> 

        /// Event handler for adding a new list of products to a pre-existing list of products 

        /// </summary> 

        /// <param name="sender"></param> 

        /// <param name="e"></param> 

        private void UxOpenAddProductBtn(object sender, EventArgs e)

        {
            if (uxServerProductList.SelectedItem is Dealership selectedDealership)

            {
                CarInfo carInfo = new CarInfo(selectedDealership, _addCar);
                //carInfo
                carInfo.Show();

            }
            //openAddProductForm();
            

        }



        /// <summary> 

        /// Opens the AddProduct form 

        /// </summary> 

        /// <param name="openForm"></param> 

        public void SetOpenAddProductForm(OpenForm openForm)
        { 
            openAddCar = openForm;
        }

        public void SetOpenCarDetailForm(OpenForm openForm)
        {
            openDetails = openForm;
        }

        public void SetOpenAddCarForm(OpenForm openForm)
        {

        }


        /// <summary> 

        /// Set bid delegate 

        /// </summary> 

        /// <param name="bidEndedDel"></param> 

        public void SetBidEndedDel(BidEnded bidEndedDel)

        {

            BidEndedDel = bidEndedDel;

        }

        public void SetDeleteCarDel(DeleteCar car)
        {
            deleteCar = car;
        }

        public void SetAddDel(AddCar addCar)
        {
            _addCar = addCar;
        }

        public void SetFilterByMakeDel(FilterBy filterByMake)
        {
            _filterBy = filterByMake;
        }

        public void OpenServerForm()

        {

            Show();

        }



        /// <summary> 

        /// Event handler for clicking the end a bid button 

        /// </summary> 

        /// <param name="sender"></param> 

        /// <param name="e"></param> 

        /*private void UxEndBid_Click(object sender, EventArgs e) 

        { 

            if(uxServerProductList.SelectedIndex != -1) 

            { 

                BidEndedDel((IProduct)uxServerProductList.Items[uxServerProductList.SelectedIndex]); 

            } 

        }*/



        private void uxServerProductList_SelectedIndexChanged(object sender, EventArgs e)

        {

            if (uxServerProductList.SelectedItem is Dealership selectedDealership && sqlSetup == 0)

            {
                currentDealership = selectedDealership;
                var filteredCars = selectedDealership.Cars;

                clientSource.DataSource = filteredCars;

                uxClientList.DisplayMember = null;

            }

            if(uxServerProductList.SelectedItem is Dealership selectedDealership2 && sqlSetup > 0)
            {
                currentDealership = selectedDealership2;
                var filteredCars = selectedDealership2.Cars;

                clientSource.DataSource = filteredCars;

                uxClientList.DisplayMember = null;

                Dealer dealer = _dealerRepository.GetDealerByName(currentDealership.Name);

                GetAverageMiles(dealer);
                GetCarCountByDealer();
                GetTotalSalesFromDealer();
                GetAveragePrices();
            }

        }



        private void uxClientList_SelectedIndexChanged(object sender, EventArgs e)

        {

            if (uxClientList.SelectedItem is Car car && uxClientList.Focused)
            {
                CarInfo carInfo = new CarInfo(car, deleteCar); //Should be for editing
                carInfo.AddCarRepo(_carRepository); // Sending the car repository to carInfo
                carInfo.Show();

            }
            clientSource.ResetBindings(true);

        }

        private void uxFilter_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text != "" || comboBox1.SelectedIndex != -1 ||
                uxByYear.Text != ""  || uxByYear.SelectedIndex != -1)
            {
                clientSource.DataSource = null;
                List<ICarInfo> temp = _filterBy(currentDealership, comboBox1.Text, uxByYear.Text);
                clientSource.DataSource = temp;
                uxClientList.Invalidate();
                uxClientList.Update();
            }
            else
            {
                clientSource.DataSource = currentDealership.Cars;
                uxClientList.Invalidate();
                uxClientList.Update();
            }
            
        }

    }

}