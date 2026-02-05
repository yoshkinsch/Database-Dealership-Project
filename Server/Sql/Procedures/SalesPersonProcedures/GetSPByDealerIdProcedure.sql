USE CarDataBase;
GO

-- Stored procedure to get a SalesPerson by a Dealer Id
CREATE OR ALTER PROCEDURE CarSales.GetSalesPersonsByDealerId
    @DealerId INT
AS
BEGIN
    SELECT SalesPersonId, Username
    FROM CarSales.SalesPerson
    WHERE DealerId = @DealerId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlSalesPersonRepository.Cs --
/*
public List<SalesPerson> GetSalesPersonsByDealerId(int dealerId)
{
    var salesPersons = new List<SalesPerson>();

    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.GetSalesPersonsByDealerId", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@DealerId", dealerId);

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    salesPersons.Add(new SalesPerson(
                        reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                        dealerId,  // We already have the DealerId
                        reader.GetString(reader.GetOrdinal("Username"))
                    ));
                }
            }
        }
    }

    return salesPersons;
}
*/