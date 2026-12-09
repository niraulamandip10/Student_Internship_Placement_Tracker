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
            await connection.ExecuteAsync(CreateFacultyTable);
            await connection.ExecuteAsync(CreateAcademicProgrammeTable);
            await connection.ExecuteAsync(CreateStudentTable);
            await  connection.ExecuteAsync(createCompanyTable);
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
    photopath varchar(500),
    academicprogrammeid int not null,
    
    constraint fk_Academicprogramme_id
    foreign key (academicprogrammeid)
    references academicprogramme(id)   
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

    public const string createCompanyTable = @"create table if not exists company (
                                         id int generated always as identity primary key,

                                         companyname varchar(150) not null,
                                         industry varchar(100) not null,
                                         companytype varchar(100) not null,
                                         description text,
                                         establishmentdate date,

                                         email varchar(255) not null,
                                         phone varchar(20) not null,

                                         address text not null,
                                         country varchar(100),
                                         state varchar(100),
                                         district varchar(100),
                                         city varchar(100),

                                         officialwebsite varchar(500) not null,
                                         linkedin varchar(500),

                                         status int not null default 1,
                                         verificationstatus int not null default 2,

                                         recdate timestamp without time zone not null default now(),

                                         contactperson varchar(150) not null,
                                         contactpersonemail varchar(300) not null,
                                         contactpersonphone varchar(20) not null,
                                         contactpersondesignation varchar(100)
)";

    public const string CreateInternshipVacancyTable = @"create TABLE if not exists internshipvacancy
(
    id                 int generated always as identity primary key,
    companyid          INT            NOT NULL,
    academicprogramid  INT            NOT NULL,
    title              VARCHAR(150)   NOT NULL,
    description        TEXT           NOT NULL,
    requirements       TEXT           NOT NULL,
    responsibilities   TEXT           NOT NULL,
    address            VARCHAR(200)   NOT NULL,
    numberofpositions  INT            NOT NULL,
    amount             NUMERIC(18, 2) NULL,
    recdate            TIMESTAMP      NOT NULL DEFAULT now(),
    startdate          DATE           NOT NULL,
    deadline           DATE           NOT NULL,
    status             INT            NOT NULL DEFAULT 1,
    verificationstatus INT            NOT NULL DEFAULT 2,
    vacancystatus      int            NOT NULL DEFAULT 1,

    constraint fk_company_id
        foreign key (companyid)
            references company (id),
    constraint fk_academicprogramid
        foreign key (academicprogramid)
            references academicprogramme (id)
)";
}