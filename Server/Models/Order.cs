using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public int SalesPersonId { get; set; }
        public decimal SellPrice { get; set; }

        public Order(int orderId, int carId, int customerId, int salesPersonId, decimal sellPrice)
        {
            OrderId = orderId;
            CarId = carId;
            CustomerId = customerId;
            SalesPersonId = salesPersonId;
            SellPrice = sellPrice;
        }
    }
}
