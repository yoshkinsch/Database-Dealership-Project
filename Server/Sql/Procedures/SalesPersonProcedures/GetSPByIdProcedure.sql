USE CarDataBase;
GO

-- Stored procedure to get a SalesPerson by their SalesPerson Id
CREATE OR ALTER PROCEDURE CarSales.GetSalesPersonById
    @SalesPersonId INT
AS
BEGIN
    SELECT SalesPersonId, DealerId, Username
    FROM CarSales.SalesPerson
    WHERE SalesPersonId = @SalesPersonId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlSalesPersonRepository.Cs --
/*
public SalesPerson GetSalesPersonById(int salesPersonId)
{
    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.GetSalesPersonById", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@SalesPersonId", salesPersonId);

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                if (reader.Read())
                {
                    return new SalesPerson(
                        reader.GetInt32(reader.GetOrdinal("SalesPersonId")),
                        reader.GetInt32(reader.GetOrdinal("DealerId")),
                        reader.GetString(reader.GetOrdinal("Username"))
                    );
                }
            }
        }
    }
    return null;
}
*/