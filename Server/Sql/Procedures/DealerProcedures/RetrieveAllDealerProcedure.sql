USE CarDataBase;
GO

CREATE PROCEDURE CarSales.RetrieveAllDealers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        DealerID,
        DealerName,
        Address,
        PhoneNumber
    FROM CarSales.Dealer;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public IReadOnlyList<Dealer> RetrieveAllDealers()
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("CarSales.RetrieveAllDealers", connection))
    {
        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            var dealers = new List<Dealer>();
            while (reader.Read())
            {
                var dealer = new Dealer(
                    reader.GetInt32(reader.GetOrdinal("DealerID")),
                    reader.GetString(reader.GetOrdinal("DealerName")),
                    reader.GetString(reader.GetOrdinal("Address")),
                    reader.IsDBNull(reader.GetOrdinal("PhoneNumber")) ? null : reader.GetString(reader.GetOrdinal("PhoneNumber"))
                );
                dealers.Add(dealer);
            }
            return dealers;
        }
    }
}
*/