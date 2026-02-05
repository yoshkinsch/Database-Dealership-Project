using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class SalesPerson
    {
        public int SalesPersonId { get; set; }
        public int DealerId { get; set; }
        public string Username { get; set; }

        public SalesPerson(int salesPersonId, int dealerId, string username)
        {
            SalesPersonId = salesPersonId;
            DealerId = dealerId;
            Username = username;
        }
    }
}
