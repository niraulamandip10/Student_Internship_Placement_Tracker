using Dapper;   
namespace Student_Internship_Placement_Tracker.Data;

public class DbQueries
{
    
    private readonly IDbConnectionProvider _dbConnectionProvider;

    public DbQueries (IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = _dbConnectionProvider;
    }

    public async Task InitializeAsync()
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        
    }
}