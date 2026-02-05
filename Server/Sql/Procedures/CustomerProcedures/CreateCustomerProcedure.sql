USE CarDataBase;
GO

-- Stored procedure to create a new customer
CREATE OR ALTER PROCEDURE CarSales.CreateCustomer
    @Email NVARCHAR(100),
    @Username NVARCHAR(50),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @CustomerId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.Customer (Email, Username, FirstName, LastName)
    VALUES (@Email, @Username, @FirstName, @LastName);

    SET @CustomerId = SCOPE_IDENTITY();
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCustomerRepository.Cs --
/*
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
*/