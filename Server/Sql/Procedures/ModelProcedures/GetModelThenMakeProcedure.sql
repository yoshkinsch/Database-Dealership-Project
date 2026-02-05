USE CarDataBase;
GO

-- Procedure to retrieve the model then make names with a specified modelID
CREATE PROCEDURE Vehicle.GetModelName
    @ModelID INT
AS
BEGIN
    SELECT 
        Make.Name AS MakeName,
        Model.Name AS ModelName
    FROM Vehicle.Model
    INNER JOIN Vehicle.Make
        ON Model.MakeID = Make.MakeID
    WHERE Model.ModelID = @ModelID;
END;

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
// This method takes a modelID and returns the make name and model name
// From the database
public (string MakeName, string ModelName) GetModelName(int modelId)
{
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.GetModelName", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@ModelID", modelId);

        connection.Open();

        using (var reader = command.ExecuteReader())
        {
            if (reader.Read())
            {
                var makeName = reader.GetString(reader.GetOrdinal("MakeName"));
                var modelName = reader.GetString(reader.GetOrdinal("ModelName"));
                return (makeName, modelName);
            }
            else
            {
                return (null, null); // Return null if no results are found
            }
        }
    }
}
*/