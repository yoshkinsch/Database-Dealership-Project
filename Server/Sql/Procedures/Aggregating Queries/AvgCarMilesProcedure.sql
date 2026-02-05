USE CarDataBase;
GO

-- Stored procedure to calculate average mileage for each car model across a specific dealership
-- This procedure is used by dealers to observe the average mileage of each car model at a particular dealership
CREATE PROCEDURE AvgMileageByModelAndDealer
    @DealerID INT -- Input DealerID to filter by specific dealership
AS
BEGIN
    SELECT 
        m.Name AS ModelName, 
        AVG(c.Mileage) AS AvgMileage
    FROM Vehicle.Car c
    JOIN Vehicle.Model m ON c.ModelID = m.ModelID
    JOIN CarSales.[Order] o ON o.CarID = c.CarID
    JOIN CarSales.SalesPerson s ON s.SalesPersonID = o.SalesPersonID
    JOIN CarSales.Dealer d ON s.DealerID = d.DealerID
    WHERE d.DealerID = @DealerID
    GROUP BY 
        m.Name;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlDealerRepository.Cs --
/*
public Dictionary<string, decimal> GetAverageMileageByModelAndDealer(int dealerId)
{
    var modelMileageList = new Dictionary<string, decimal>();

    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("AvgMileageByModelAndDealer", connection))
        {
            command.CommandType = CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@DealerID", dealerId);

            connection.Open();

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string modelName = reader.GetString(reader.GetOrdinal("ModelName"));
                    decimal avgMileage = reader["AvgMileage"] != DBNull.Value ? Convert.ToDecimal(reader["AvgMileage"]) : 0;
                    modelMileageList.Add(modelName, avgMileage);
                }
            }
        }
    }

    return modelMileageList;
}
*/