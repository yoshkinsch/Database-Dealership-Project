using Library;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Server
{
    /// <summary>
    /// AddProductForm form
    /// </summary>
    public partial class AddProductForm : Form
    {
        /// <summary>
        /// Adding a product delegate
        /// </summary>
        private AddProductDel AddProduct;

        /// <summary>
        /// List of newProducts to add to the existing list of products
        /// </summary>
        private List<IProduct> newProducts = new List<IProduct>();

        /// <summary>
        /// AddProductForm constructor
        /// </summary>
        /// <param name="addProduct"></param>
        public AddProductForm(AddProductDel addProduct)
        {
            InitializeComponent();
            AddProduct = addProduct;
            CreateProducts();
        }

        /// <summary>
        /// Create a new list of products to add to the pre-exisiting list
        /// </summary>
        private void CreateProducts()
        {
            string[] accList = new string[] { };
            uxProductList.DataSource = newProducts;
            uxProductList.DisplayMember = "Name";
        }

        /// <summary>
        /// Event handler for adding the new products to the pre-existing list
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void UxPRoductBtn_Click(object sender, EventArgs e)
        {
            AddProduct(newProducts);
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //CarInfo carInfoForm = new CarInfo();

            // Subscribe to the event
           // carInfoForm.OnCarInfoSubmitted += (carListing) =>
            //{
                // Use the returned CarListing object
            //    MessageBox.Show($"Car Added: {carListing.Make} {carListing.Model}, {carListing.Year}");
                // Optionally, you could add this carListing to your products list
            //};

            //carInfoForm.ShowDialog();
        }

    }
}
