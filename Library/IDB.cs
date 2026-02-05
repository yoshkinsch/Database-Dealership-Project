using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    /// <summary>
    /// DB (database) interface
    /// </summary>
    public interface IDB
    {
        /// <summary>
        /// List of products
        /// </summary>
        List<IProduct> Product { get; set; }

        /// <summary>
        /// If the product has a bid placed on it
        /// </summary>
        /// <param name="product"></param>
        /// <param name="bid"></param>
        /// <returns></returns>
        bool PlaceBid(IProduct product, double bid);
    }
}
