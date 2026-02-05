USE CarDataBase;
GO

-- Stored procedure to get a customer by their customer id
CREATE OR ALTER PROCEDURE CarSales.GetCustomerById
    @CustomerId INT
AS
BEGIN
    SELECT CustomerId, Email, Username, FirstName, LastName
    FROM CarSales.Customer
    WHERE CustomerId = @CustomerId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCustomerRepository.Cs --
/*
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
*/