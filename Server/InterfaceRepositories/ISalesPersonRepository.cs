using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.InterfaceRepositories
{
    public interface ISalesPersonRepository
    {
        SalesPerson GetSalesPersonById(int salesPersonId);
        List<SalesPerson> GetSalesPersonsByDealerId(int dealerId);
        void CreateSalesPerson(int dealerId, string username, out int salesPersonId);

        IReadOnlyList<SalesPerson> RetrieveAllSalesPeople();
    }
}
