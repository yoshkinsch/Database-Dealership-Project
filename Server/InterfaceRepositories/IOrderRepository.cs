using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.InterfaceRepositories
{
    public interface IOrderRepository
    {
        Order GetOrderById(int orderId);
        List<Order> GetOrdersByCustomerId(int customerId);
        void CreateOrder(int carId, int customerId, int salesPersonId, decimal sellPrice, out int orderId);

        IReadOnlyList<Order> RetrieveAllOrders();
    }
}
