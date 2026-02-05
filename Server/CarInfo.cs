using Server.InterfaceRepositories;
using Server.Models;
using Server.SqlRepositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server
{
    public partial class CarInfo : Form
    {
        // Delegate for returning CarListing object
        public delegate void CarInfoSubmittedHandler(Car carListing);

        // Event for submitting the CarListing
        public event CarInfoSubmittedHandler OnCarInfoSubmitted;

        Car currentCar;

        Dealership currentDealership;

        DeleteCar deleteDel;

        AddCar addDel;

        private SqlCarRepository _carRepository;

        public CarInfo(Dealership dealership, AddCar add)
        {
            currentDealership = dealership;
            addDel = add;
            InitializeComponent();
        }

        public CarInfo(Car car, DeleteCar delete)
        {
            currentCar = car;
            deleteDel = delete;
            InitializeComponent();
            vinTextBox.Text = car.VIN;
            yearTextBox.Text = car.Year.ToString();
            colorTextBox.Text = car.Color;
            purchasePriceTextBox.Text = car.PurchasePrice.ToString("C");
            listPriceTextBox.Text = car.ListPrice.ToString("C");
            milageTextBox.Text = car.Mileage.ToString();
            trimPackageTextBox.Text = car.TrimPackage.ToString();
            makeTextBox.Text = car.Make;
            modelTextBox.Text = car.Model;
        }

        public void AddCarRepo(SqlCarRepository carRepository)
        {
            _carRepository = carRepository;
        }

        private void submitButton_Click(object sender, EventArgs e)
        {
            if (currentCar == null)
            {
                var carListing = new Car
                {
                    Color = colorTextBox.Text,
                    VIN = vinTextBox.Text,
                    Make = makeTextBox.Text,
                    Mileage = Convert.ToInt32(milageTextBox.Text),
                    ListPrice = Convert.ToDecimal(listPriceTextBox.Text),
                    Model = modelTextBox.Text,
                    TrimPackage = trimPackageTextBox.Text,
                    PurchasePrice = Convert.ToDecimal(purchasePriceTextBox.Text),
                    Year = Convert.ToInt32(yearTextBox.Text)
                };

                // Invoke the event to pass data back
                //OnCarInfoSubmitted?.Invoke(carListing);
                addDel(currentDealership, carListing);
                Close();
            }
            else
            {
                string listPriceText = listPriceTextBox.Text;
                string purchasePriceText = purchasePriceTextBox.Text;
                // Remove the currency symbol and commas
                listPriceText = listPriceText.Replace("$", "").Replace(",", "");
                purchasePriceText = purchasePriceText.Replace("$", "").Replace(",", "");
                // Now try converting the cleaned-up string to decimal
                decimal.TryParse(listPriceText, out decimal listPrice);
                decimal.TryParse(purchasePriceText, out decimal purchasePrice);
                currentCar.Color = colorTextBox.Text;
                currentCar.VIN = vinTextBox.Text;
                currentCar.Make = makeTextBox.Text;
                currentCar.Mileage = Convert.ToInt32(milageTextBox.Text);
                currentCar.ListPrice = listPrice;
                currentCar.Model = modelTextBox.Text;
                currentCar.TrimPackage = trimPackageTextBox.Text;
                currentCar.PurchasePrice = purchasePrice;
                currentCar.Year = Convert.ToInt32(yearTextBox.Text);
                _carRepository.UpdateCar(currentCar);
                Close();
            }
            
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
        
        private void Delete_Click(object sender, EventArgs e)
        {
            deleteDel(currentCar);
            Close();
        }
        
        /*
        private void Delete_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete this car?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (confirmResult == DialogResult.Yes)
            {
                // Invoke the delete delegate
                deleteDel?.Invoke(currentCar);

                // Optionally display a success message
                MessageBox.Show("Car deleted successfully.", "Success");

                // Close the CarInfo form
                Close();
            }
        }
        */

    }

}
