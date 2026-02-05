using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    public partial class OrderForm : Form
    {
        public OrderForm(string vin, string color, string make, string model, int year, decimal purchasePrice, int milage)
        {
            InitializeComponent();

            // Update the labels with the car information
            label1.Text = $"VIN: {vin}";
            label6.Text = $"Color: {color}";
            label7.Text = $"Make: {make}";
            label2.Text = $"Model: {model}";
            label3.Text = $"Year: {year}";
            label5.Text = $"Milage: {milage}";
            label4.Text = $"Dealer Price: {purchasePrice}";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //deletes car from database
            MessageBox.Show("Purchase Succesful!");
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
