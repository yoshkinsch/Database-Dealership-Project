USE CarDataBase;
GO

-- Stored procedure to calculate total sales by salesperson
-- This procedure is used to display total sales for each salesperson, useful for performance tracking
CREATE PROCEDURE TotalSalesBySalesperson
AS
BEGIN
    SELECT sp.Username AS SalesPersonName, SUM(o.SellPrice) AS TotalSales
    FROM CarSales.SalesPerson sp
    JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
    GROUP BY sp.Username;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlSalesPersonRepository.Cs --
/*
public Dictionary<string,decimal> GetTotalSalesBySalesperson()
{
    var totalSalesList = new Dictionary<string, decimal>();

    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.TotalSalesBySalesperson", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string spUsername = reader.GetString(reader.GetOrdinal("SalesPersonName"));
                    decimal totalSales = reader.GetDecimal(reader.GetOrdinal("TotalSales"));

                    totalSalesList.Add(spUsername, totalSales);
                }
            }
        }
    }

    return totalSalesList;
}
*/
