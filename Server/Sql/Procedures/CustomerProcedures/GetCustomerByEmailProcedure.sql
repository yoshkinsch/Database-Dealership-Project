USE CarDataBase;
GO

-- Stored procedure to get a customer by using their email
CREATE OR ALTER PROCEDURE CarSales.GetCustomerByEmail
    @Email NVARCHAR(100)
AS
BEGIN
    SELECT CustomerId, Email, Username, FirstName, LastName
    FROM CarSales.Customer
    WHERE Email = @Email;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCustomerRepository.Cs --
/*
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
*/