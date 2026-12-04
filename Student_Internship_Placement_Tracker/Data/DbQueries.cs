using Dapper;

namespace Student_Internship_Placement_Tracker.Data;

public class DbQueries
{
    private readonly IDbConnectionProvider _dbConnectionProvider;
    private readonly ILogger<DbQueries> _logger;

    public DbQueries(IDbConnectionProvider dbConnectionProvider, ILogger<DbQueries> logger)
    {
        _dbConnectionProvider = dbConnectionProvider;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        try
        {
            await using var connection = _dbConnectionProvider.CreateConnection();
            await connection.OpenAsync();
            await connection.ExecuteAsync(CreateStudentTable);
            await connection.ExecuteAsync(CreateFacultyTable);
            await connection.ExecuteAsync(CreateAcademicProgrammeTable);
            _logger.LogInformation("Student database initialized successfully.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize the student database.");
            throw new InvalidOperationException(
                "Could not initialize the student database. Verify ConnectionStrings:DefaultConnection and that PostgreSQL is reachable.",
                ex);
        }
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

    public const string CreateFacultyTable = @"CREATE TABLE IF NOT EXISTS faculty
(
    id     int generated always as identity primary key,
    name   varchar(50),
    status int not null default 1
)";

    public const string CreateAcademicProgrammeTable = @"create TABLE IF NOT EXISTS academicprogramme
(
    id        int generated always as identity primary key,
    name      varchar(50),
    facultyid int not null,
    status    int not null default 1,

    constraint fk_faculty_id
        foreign key (facultyid)
            references faculty (id)
)";

}