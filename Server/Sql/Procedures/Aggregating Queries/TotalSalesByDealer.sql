USE CarDataBase;
GO

-- Stored procedure to get the total sales amount by dealership
-- This procedure is used to display the total sales amount for each dealership
CREATE PROCEDURE TotalSalesByDealer
AS
BEGIN
    SELECT d.DealerName, SUM(o.SellPrice) AS TotalSalesAmount
    FROM CarSales.Dealer d
        JOIN CarSales.SalesPerson sp ON d.DealerID = sp.DealerID
        JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
    GROUP BY d.DealerName;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dictionary<string, decimal> GetTotalSalesByDealer()
{
    // Create a dictionary to hold the dealer name and total sales amount
    var dealerSales = new Dictionary<string, decimal>();

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        try
        {
            conn.Open();

            // Prepare the SQL command to execute the stored procedure
            using (SqlCommand cmd = new SqlCommand("TotalSalesByDealer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Execute the query and retrieve the result
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string dealerName = reader.GetString(reader.GetOrdinal("DealerName"));
                        decimal totalSales = reader.GetDecimal(reader.GetOrdinal("TotalSalesAmount"));

                        // Add the result to the dictionary
                        dealerSales.Add(dealerName, totalSales);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any exceptions (log or rethrow)
            Console.WriteLine($"Error occurred: {ex.Message}");
        }
    }

    return dealerSales;
}
*/