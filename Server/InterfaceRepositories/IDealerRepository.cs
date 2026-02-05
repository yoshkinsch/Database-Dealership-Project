using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.InterfaceRepositories
{
    public interface IDealerRepository
    {
        Dealer GetDealerById(int dealerId);
        Dealer GetDealerByName(string dealerName);
        void CreateDealer(string dealerName, string address, string phoneNumber, out int dealerId);
        IReadOnlyList<Dealer> RetrieveAllDealers();
        IReadOnlyList<Order> GetOrdersByDealer(int dealerId);
    }
}
