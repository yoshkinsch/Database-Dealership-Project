using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    /// <summary>
    /// Product interface
    /// </summary>
    public interface IProduct
    {
        /// <summary>
        /// Client's username
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// The current bid on a product
        /// </summary>
        double CurrentBid { get; set; }

        /// <summary>
        /// If the product is open or closed to be bid on
        /// </summary>
        bool Status { get; set; }

        /// <summary>
        /// The number of bids on a product
        /// </summary>
        int NumBids { get; set; }

        /// <summary>
        /// All the bidders on a product
        /// </summary>
        string[] AllBidders { get; set; } 

        /// <summary>
        /// Date the bidding expires
        /// </summary>
        string Date { get; set; }

        /// <summary>
        /// The top bidder on a product
        /// </summary>
        string topBider { get; set; }
    }
}
