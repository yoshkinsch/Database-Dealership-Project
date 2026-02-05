using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Dealer
    {
        public int DealerId { get; set; }
        public string DealerName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public Dealer(int dealerId, string dealerName, string address, string phoneNumber)
        {
            DealerId = dealerId;
            DealerName = dealerName;
            Address = address;
            PhoneNumber = phoneNumber;
        }
    }
}
