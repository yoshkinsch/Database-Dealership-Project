USE CarDataBase;
GO

-- Stored procedure to get a dealer by using their name
CREATE OR ALTER PROCEDURE CarSales.GetDealerByName
    @DealerName NVARCHAR(100)
AS
BEGIN
    SELECT DealerId, DealerName, Address, PhoneNumber
    FROM CarSales.Dealer
    WHERE LOWER(DealerName) = LOWER(@DealerName);
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dealer GetDealerByName(string dealerName)
{
    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.GetDealerByName", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@DealerName", dealerName);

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