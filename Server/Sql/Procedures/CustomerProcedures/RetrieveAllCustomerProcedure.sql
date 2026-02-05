USE CarDataBase;
GO

CREATE PROCEDURE CarSales.RetrieveAllCustomers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        CustomerID,Email,Username,FirstName,LastName
    FROM CarSales.Customer;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCustomerRepository.Cs --
/*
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
*/