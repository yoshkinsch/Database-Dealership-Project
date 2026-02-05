USE CarDataBase;
GO

-- Create the procedure to get all models from the Vehicle.Model table
CREATE PROCEDURE Vehicle.GetAllModels
AS
BEGIN
    SELECT 
        ModelID,
        MakeID,
        Name
    FROM Vehicle.Model;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public List<Model> GetAllModels()
{
    List<Model> models = new List<Model>();

    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();

            // Create the command to execute the stored procedure
            using (SqlCommand command = new SqlCommand("Vehicle.GetAllModels", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Execute the command and read the data
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Use the parameterized constructor to create a new Model object
                        Model model = new Model(
                            reader.GetInt32(reader.GetOrdinal("ModelID")), // ModelId
                            reader.GetInt32(reader.GetOrdinal("MakeID")),  // MakeId
                            reader.GetString(reader.GetOrdinal("Name"))    // Name
                        );
                        models.Add(model);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any exceptions that may occur
            Console.WriteLine("Error fetching models: " + ex.Message);
        }
    }

    return models;
}
*/