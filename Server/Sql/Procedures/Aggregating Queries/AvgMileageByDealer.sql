USE CarDataBase;
GO

-- Stored procedure to calculate average mileage for all cars at a specific dealership
CREATE PROCEDURE AvgMileageByDealer
    @DealerID INT -- Input DealerID to filter by specific dealership
AS
BEGIN
    SELECT 
        SUM(c.Mileage) AS TotalMileage, 
        COUNT(c.CarID) AS CarCount
    FROM Vehicle.Car c
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    WHERE d.DealerID = @DealerID
    GROUP BY d.DealerID;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public double GetAverageMileageByDealer(int dealerId)
{
    double averageMileage = 0;

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        try
        {
            conn.Open();

            // Prepare the SQL command to execute the stored procedure
            using (SqlCommand cmd = new SqlCommand("AvgMileageByDealer", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DealerID", dealerId);

                // Execute the query and retrieve the result
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int totalMileage = reader.GetInt32(reader.GetOrdinal("TotalMileage"));
                        int carCount = reader.GetInt32(reader.GetOrdinal("CarCount"));

                        // Calculate the overall average mileage for all cars at the dealer
                        if (carCount > 0)
                        {
                            averageMileage = totalMileage / carCount;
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

    return averageMileage;
}
*/