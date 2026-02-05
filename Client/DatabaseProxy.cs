using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client
{
    /// <summary>
    /// Database proxy that implements the IDB interface
    /// </summary>
    public class DatabaseProxy : IDB
    {
        /// <summary>
        /// List of products to bid on
        /// </summary>
        public List<IProduct> _Product;

        //Interface Regulations
        public List<IProduct> Product
        {
            get
            {
                return _Product;
            } 
            set
            {
                _Product = value;
                UpdateList(Product);
            }
        }

        //Interface Regulations
        public string Username => throw new NotImplementedException();

        /// <summary>
        /// Update product list delegate
        /// </summary>
        private UpdateProductList UpdateList;

        /// <summary>
        /// DatabaseProxy constructor
        /// </summary>
        /// <param name="updateList"></param>
        public DatabaseProxy(UpdateProductList updateList)
        {
            _Product = new List<IProduct>();
            UpdateList = updateList;
        }

        //Interface Regulations
        public bool PlaceBid(IProduct product, double bid){ return default; }
    }
}
