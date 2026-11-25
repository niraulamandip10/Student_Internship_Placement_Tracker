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
        await connection.ExecuteAsync(CreateStudentTable);

    }

    public const string CreateStudentTable = @"create table if not exists students  (
    id int generated always as identity primary key,
    firstname varchar(50) not null,
    middlename varchar(50),
    lastname varchar(50) not null,
    age int not null,
    registrationnumber int not null,
    batch int not null,
    dateofbirth date not null,
    phonenumber varchar(15),
    email varchar(255),
    address text not null,
    gender integer not null,
    status int not null default 1,
    recdate timestamp without time zone not null default now(),
    skills text,
    githuburl varchar(500),
    linkedinurl varchar(500),
    resumepath varchar(500),
    guardianname varchar(150),
    guardianphone varchar(15),
    photopath varchar(500)
)";
}