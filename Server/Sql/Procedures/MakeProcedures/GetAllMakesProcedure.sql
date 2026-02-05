USE CarDataBase;
GO

-- Stored Procedure to Get All Makes
CREATE PROCEDURE Vehicle.GetAllMakes
AS
BEGIN
    SELECT MakeID, Name
    FROM Vehicle.Make;
END;
GO


-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public List<Make> GetAllMakes()
{
    List<Make> makes = new List<Make>();

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();

            // Create the command to execute the stored procedure
            using (SqlCommand command = new SqlCommand("Vehicle.GetAllMakes", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Execute the command and read the data
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Use the parameterized constructor to create a new Make object
                        Make make = new Make(
                            reader.GetInt32(reader.GetOrdinal("MakeID")), // MakeId
                            reader.GetString(reader.GetOrdinal("Name"))  // Name
                        );
                        makes.Add(make);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any exceptions that may occur
            Console.WriteLine("Error fetching makes: " + ex.Message);
        }
    }

    return makes;
}
*/