using Server.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.InterfaceRepositories
{
    public interface ICustomerRepository
    {
        Customer GetCustomerById(int customerId);
        Customer GetCustomerByEmail(string email);
        void CreateCustomer(string email, string username, string firstName, string lastName, out int customerId);

        IReadOnlyList<Customer> RetrieveAllCustomers();
    }
}
