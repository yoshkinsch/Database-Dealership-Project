USE CarDataBase;
GO

-- Stored procedure to get a dealer by using their dealer id
CREATE OR ALTER PROCEDURE CarSales.GetDealerById
    @DealerId INT
AS
BEGIN
    SELECT DealerId, DealerName, Address, PhoneNumber
    FROM CarSales.Dealer
    WHERE DealerId = @DealerId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dealer GetDealerById(int dealerId)
{
    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.GetDealerById", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@DealerId", dealerId);

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new Dealer(
                        reader.GetInt32(reader.GetOrdinal("DealerId")),
                        reader.GetString(reader.GetOrdinal("DealerName")),
                        reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                        reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
                    );
                }
            }
        }
    }
    return null;
}
*/