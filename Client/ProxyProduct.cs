using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    /// <summary>
    /// Proxy for a product
    /// </summary>
    public class ProxyProduct : IProduct 
    {
        /// <summary>
        /// Backing field for a product's name
        /// </summary>
        private string _Name;

        /// <summary>
        /// Product name property
        /// </summary>
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {
                _Name = value;
            }
        }
        /// <summary>
        /// The most recent bid
        /// </summary>
        public double CurrentBid { get; set; }

        /// <summary>
        /// The number of bids on a product
        /// </summary>
        public int NumBids { get; set; }

        /// <summary>
        /// If the product is open or closed to bid on
        /// </summary>
        public bool Status { get; set; }

        /// <summary>
        /// List of client bidders
        /// </summary>
        public string[] AllBidders { get; set; } 

        /// <summary>
        /// The date the bid ends on
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// The top bidder
        /// </summary>
        public string topBider { get; set; }
        public ProxyProduct(string n)
        {
            _Name = n;
        }

        /// <summary>
        /// Basic constructor
        /// </summary>
        public ProxyProduct()
        {
            _Name = "";
        }
    }
}
