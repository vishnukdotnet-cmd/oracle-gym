using Oracle.ManagedDataAccess.Client;

namespace OracleGym;

// Oracle connection తెరవడం మాత్రమే. అన్ని challenges ఇదే వాడతాయి.
public class OracleDb(IConfiguration config)
{
    private readonly string _connectionString = config.GetConnectionString("Oracle")
        ?? throw new InvalidOperationException("ConnectionStrings:Oracle లేదు");

    public async Task<OracleConnection> OpenAsync()
    {
        var connection = new OracleConnection(_connectionString);
        await connection.OpenAsync();
        return connection;
    }
}
