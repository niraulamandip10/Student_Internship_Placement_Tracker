using Npgsql;

namespace Student_Internship_Placement_Tracker.Data;

public class IDbConnectionProvider
{
    private readonly IConfiguration _configuration;

    public IDbConnectionProvider(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public NpgsqlConnection CreateConnection()
    {
        var connectionString = _configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("ConnectionStrings:DefaultConnection is not configured.");
        }

        return new NpgsqlConnection(connectionString);
    }
}
