USE CarDataBase;
GO

-- Stored procedure to create a new dealer
CREATE OR ALTER PROCEDURE CarSales.CreateDealer
    @DealerName NVARCHAR(100),
    @Address NVARCHAR(255),
    @PhoneNumber NVARCHAR(15),
    @DealerId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.Dealer (DealerName, Address, PhoneNumber)
    VALUES (@DealerName, @Address, @PhoneNumber);

    SET @DealerId = SCOPE_IDENTITY();
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public void CreateDealer(string dealerName, string address, string phoneNumber, out int dealerId)
{
    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.CreateDealer", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@DealerName", dealerName);
            command.Parameters.AddWithValue("@Address", address);
            command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);

            var dealerIdParam = new SqlParameter("@DealerId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(dealerIdParam);

            connection.Open();

            command.ExecuteNonQuery();

            dealerId = (int)dealerIdParam.Value;
        }
    }
}
*/