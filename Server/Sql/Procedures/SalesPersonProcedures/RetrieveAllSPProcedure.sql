USE CarDataBase;
GO

CREATE PROCEDURE CarSales.RetrieveAllSalesPeople
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        SalesPersonID,
        DealerID,
        Username
    FROM CarSales.SalesPerson;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlSalesPersonRepository.Cs --
/*
public IReadOnlyList<SalesPerson> RetrieveAllSalesPeople()
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("CarSales.RetrieveAllSalesPeople", connection))
    {
        command.CommandType = CommandType.StoredProcedure;

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            var salesPeople = new List<SalesPerson>();
            while (reader.Read())
            {
                var salesPerson = new SalesPerson(
                    reader.GetInt32(reader.GetOrdinal("SalesPersonID")),
                    reader.GetInt32(reader.GetOrdinal("DealerID")),
                    reader.GetString(reader.GetOrdinal("Username"))
                );
                salesPeople.Add(salesPerson);
            }
            return salesPeople;
        }
    }
}
*/