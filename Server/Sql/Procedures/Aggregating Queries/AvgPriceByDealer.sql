USE CarDataBase;
GO

-- Stored procedure to calculate average price of cars for each dealership
-- This procedure helps dealers analyze the average price of cars sold by their dealership
CREATE PROCEDURE AvgPriceByDealer
AS
BEGIN
    SELECT 
        d.DealerName,
        AVG(c.ListPrice) AS AvgPrice
    FROM Vehicle.Car c
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    GROUP BY 
        d.DealerName;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dictionary<string, decimal> GetAveragePriceByDealer()
{
    var avgPricesByDealer = new Dictionary<string, decimal>();

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        using (SqlCommand command = new SqlCommand("AvgPriceByDealer", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            connection.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string dealerName = reader["DealerName"].ToString();
                    decimal avgPrice = reader["AvgPrice"] != DBNull.Value ? Convert.ToDecimal(reader["AvgPrice"]) : 0;

                    avgPricesByDealer.Add(dealerName, avgPrice);
                }
            }
        }
    }

    return avgPricesByDealer;
}
*/