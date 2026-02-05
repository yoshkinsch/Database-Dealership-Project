USE CarDataBase;
GO

-- Stored procedure to get the total count of cars by dealership
-- This procedure is used to display total cars by dealership for both dealers and customers
CREATE PROCEDURE TotalCarsByDealership
AS
BEGIN
    SELECT d.DealerName, COUNT(c.CarID) AS TotalCars
    FROM CarSales.Dealer d
        JOIN CarSales.SalesPerson sp ON d.DealerID = sp.DealerID
        JOIN CarSales.[Order] o ON sp.SalesPersonID = o.SalesPersonID
        JOIN Vehicle.Car c ON o.CarID = c.CarID
    GROUP BY d.DealerName;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dictionary<string, int> GetTotalCarsByDealership()
{
    // Initialize the dictionary to hold dealer names and the total car count
    Dictionary<string, int> dealerCarCounts = new Dictionary<string, int>();

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        try
        {
            conn.Open();

            // Prepare the SQL command to execute the stored procedure
            using (SqlCommand cmd = new SqlCommand("TotalCarsByDealership", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Execute the query and retrieve the result
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string dealerName = reader.GetString(reader.GetOrdinal("DealerName"));
                        int totalCars = reader.GetInt32(reader.GetOrdinal("TotalCars"));

                        // Add the result to the dictionary
                        // If the dealer already exists, it will update the value (though it shouldn't happen in this context)
                        if (!dealerCarCounts.ContainsKey(dealerName))
                        {
                            dealerCarCounts.Add(dealerName, totalCars);
                        }
                        else
                        {
                            dealerCarCounts[dealerName] = totalCars;
                        }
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

    return dealerCarCounts;
}
*/