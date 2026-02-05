using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Client
{
    /// <summary>
    /// Main client form for placing bids on products
    /// </summary>
    public partial class ClientForm : Form
    {
        /// <summary>
        /// Backing field for a username
        /// </summary>
        private string Username;

        /// <summary>
        /// Delegate for handling placing bids
        /// </summary>
        private HandlePlaceBid PlaceBidHandle;

        /// <summary>
        /// Binding source
        /// </summary>
        private BindingSource source;

        /// <summary>
        /// ClientForm constructor
        /// </summary>
        public ClientForm()
        {
            InitializeComponent();

            source = new BindingSource();

            uxProducts.DataSource = source;
            uxProducts.DisplayMember = "Name";
            uxBid.Enabled = false;
            source.ResetBindings(false);
        }

        /// <summary>
        /// OnClosed form Event
        /// </summary>
        /// <param name="e"></param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Application.Exit();
        }

        /// <summary>
        /// Set values for the bid delegate
        /// </summary>
        /// <param name="placeBidHandler"></param>
        public void SetDelegates(HandlePlaceBid placeBidHandler) { PlaceBidHandle = placeBidHandler; }

        /// <summary>
        /// Handles opening the form
        /// </summary>
        public void OpenForm()
        {
            Invoke(new Action(() => { Show(); }));
        }

        /// <summary>
        /// Updates the product list on the client side and notifies of changes
        /// </summary>
        /// <param name="product"></param>
        public void UpdateProductList(List<IProduct> product)
        {
            Invoke(new Action(() =>
            {
                List<IProduct> oldList = (List<IProduct>)(source.DataSource);

                source.DataSource = product;
                uxProducts.DisplayMember = "Name";

                source.ResetBindings(false);
                UpdateEveryUxExceptthingList();

                if (oldList == null) return;

                foreach (IProduct old in oldList)
                {
                    foreach (IProduct newi in product)
                    {
                        if (old.Status == true && newi.Status == false && Equals(old.Name, newi.Name))
                        {
                            NotifyUser(newi.Name + " has ended!");
                        }
                    }
                }
            }));
        }

        /// <summary>
        /// Handles notfiying user 
        /// </summary>
        /// <param name="msg"></param>
        private void NotifyUser(String msg) { Invoke(new Action(() => MessageBox.Show(msg))); }

        /// <summary>
        /// Sets a client's username
        /// </summary>
        /// <param name="username"></param>
        public void SetUsername(string username) { Username = username; }

        /// <summary>
        /// Place bid delegate
        /// </summary>
        /// <param name="handleBid"></param>
        public void SetHandlePlaceBid(HandlePlaceBid handleBid) { PlaceBidHandle = handleBid; }

        /// <summary>
        /// Handles changing the ClientForm components based on products bid on
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uxProducts_SelectedIndexChanged(object sender, EventArgs e) { UpdateEveryUxExceptthingList(); }

        private void UpdateEveryUxExceptthingList()
        {
            if (uxProducts.SelectedIndex < 0) return;
            IProduct info = (IProduct)uxProducts.Items[uxProducts.SelectedIndex];
            if (info != null)
            {
                if (Username == info.topBider)
                {
                    UxTopBidder.Text = "Top Bidder: true";
                }
                else
                {
                    UxTopBidder.Text = "Top Bidder: false";
                }
                uxProduceName.Text = info.Name;
                uxDate.Text = info.Date;
                uxNumBids.Text = "(" + info.NumBids.ToString() + ")";
                if (info.Status == false)
                {
                    uxStatusBox.BackColor = Color.Red;
                    uxBid.Enabled = false;
                }
                else
                {
                    uxStatusBox.BackColor = Color.Lime;
                    uxBid.Enabled = true;
                }
                uxMinBids.Text = "$" + info.CurrentBid.ToString();
            }
        }

        /// <summary>
        /// Bid button event handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void uxBid_Click(object sender, EventArgs e)
        {
            //Client should recieve the server side database and needs to enter info into order form
            
            //OrderForm o = new OrderForm();
            //o.Show();




            /*if (double.TryParse(UxUserBid.Text, out double bid))
            {
                IProduct info = (IProduct)uxProducts.Items[uxProducts.SelectedIndex];
                if (bid <= info.CurrentBid)
                {
                    MessageBox.Show("Input valid bid");
                }
                else
                {
                    PlaceBidHandle(info, bid);
                    UxUserBid.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Input valid bid");
            }*/
        }
    }
}
