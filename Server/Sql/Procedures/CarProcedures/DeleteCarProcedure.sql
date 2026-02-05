USE CarDataBase;
GO

-- Stored procedure to delete a car using CarId
CREATE PROCEDURE Vehicle.DeleteCar
    @CarId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Vehicle.Car
    WHERE CarID = @CarId;
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlCarRepository.Cs --
/*
public void DeleteCar(int carId)
{
    using (var transaction = new TransactionScope())
    using (var connection = new SqlConnection(connectionString))
    using (var command = new SqlCommand("Vehicle.DeleteCar", connection))
    {
        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.AddWithValue("@CarId", carId);

        connection.Open();
        command.ExecuteNonQuery();
        transaction.Complete();
    }
}
*/



