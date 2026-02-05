USE CarDataBase;
GO

-- Stored procedure to create a new salesperson
CREATE OR ALTER PROCEDURE CarSales.CreateSalesPerson
    @DealerId INT,
    @Username NVARCHAR(50),
    @SalesPersonId INT OUTPUT
AS
BEGIN
    INSERT INTO CarSales.SalesPerson (DealerId, Username)
    VALUES (@DealerId, @Username);

    SET @SalesPersonId = SCOPE_IDENTITY();
END;
GO

-- APPLICATION CODE COMPLETE INVOKED STATEMENTS SqlSalesPersonRepository.Cs --
/*
public void CreateSalesPerson(int dealerId, string username, out int salesPersonId)
{
    using (var connection = new SqlConnection(connectionString))
    {
        using (var command = new SqlCommand("CarSales.CreateSalesPerson", connection))
        {
            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@DealerId", dealerId);
            command.Parameters.AddWithValue("@Username", username);

            var salesPersonIdParam = new SqlParameter("@SalesPersonId", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            command.Parameters.Add(salesPersonIdParam);

            connection.Open();

            command.ExecuteNonQuery();

            salesPersonId = (int)salesPersonIdParam.Value;
        }
    }
}
*/