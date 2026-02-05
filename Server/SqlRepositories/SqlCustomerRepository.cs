using Server.InterfaceRepositories;
using Server.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server.SqlRepositories
{
    public class SqlCustomerRepository : ICustomerRepository
    {
        private readonly string connectionString;

        public SqlCustomerRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Method to retrieve customer by their ID
        public Customer GetCustomerById(int customerId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetCustomerById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer(
                                reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                reader.GetString(reader.GetOrdinal("Email")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.GetString(reader.GetOrdinal("LastName"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to retrieve customer by their Email
        public Customer GetCustomerByEmail(string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.GetCustomerByEmail", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Email", email);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Customer(
                                reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                reader.GetString(reader.GetOrdinal("Email")),
                                reader.GetString(reader.GetOrdinal("Username")),
                                reader.GetString(reader.GetOrdinal("FirstName")),
                                reader.GetString(reader.GetOrdinal("LastName"))
                            );
                        }
                    }
                }
            }
            return null;
        }

        // Method to create a new customer
        public void CreateCustomer(string email, string username, string firstName, string lastName, out int customerId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("CarSales.CreateCustomer", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@FirstName", firstName);
                    command.Parameters.AddWithValue("@LastName", lastName);

                    var customerIdParam = new SqlParameter("@CustomerId", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(customerIdParam);

                    connection.Open();

                    command.ExecuteNonQuery();

                    customerId = (int)customerIdParam.Value;
                }
            }
        }

        public IReadOnlyList<Customer> RetrieveAllCustomers()
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("CarSales.RetrieveAllCustomers", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    var customers = new List<Customer>();
                    while (reader.Read())
                    {
                        var customer = new Customer(
                            reader.GetInt32(reader.GetOrdinal("CustomerID")),
                            reader.GetString(reader.GetOrdinal("Email")),
                            reader.GetString(reader.GetOrdinal("Username")),
                            reader.GetString(reader.GetOrdinal("FirstName")),
                            reader.GetString(reader.GetOrdinal("LastName"))
                        );
                        customers.Add(customer);
                    }
                    return customers;
                }
            }
        }

    }
}
