using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string Email { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        internal Customer(int customerId, string email, string username, string firstName, string lastName)
        {
            CustomerId = customerId;
            Email = email;
            Username = username;
            FirstName = firstName;
            LastName = lastName;
        }
    }
}
