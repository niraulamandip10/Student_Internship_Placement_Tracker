using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class StudentController : Controller
{
    private const long MaxPhotoSize = 2 * 1024 * 1024;

    private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly string[] AllowedPhotoContentTypes = { "image/jpeg", "image/png", "image/webp" };

    private readonly IDbConnectionProvider _dbConnectionProvider;
    private readonly UploadSettings _uploadSettings;
    private readonly ILogger<StudentController> _logger;

    public StudentController(
        IDbConnectionProvider dbConnectionProvider,
        UploadSettings uploadSettings,
        ILogger<StudentController> logger)
    {
        _dbConnectionProvider = dbConnectionProvider;
        _uploadSettings = uploadSettings;
        _logger = logger;
    }

    public async Task<IActionResult> Create()
    {
        await PopulateFacultyAndProgrammeAsync();
        return View(new StudentModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudentModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateFacultyAndProgrammeAsync();
            return View(model);
        }

        if (!await TrySavePhotoAsync(model))
        {
            await PopulateFacultyAndProgrammeAsync();
            return View(model);
        }

        const string createstd = @"
            INSERT INTO public.students
                (firstname, middlename, lastname, age, registrationnumber, batch, dateofbirth,
                 phonenumber, email, address, gender, status, recdate, skills, githuburl,
                 linkedinurl, resumepath, guardianname, guardianphone, photopath, academicprogrammeid)
            VALUES
                (@FirstName, @MiddleName, @LastName, @Age, @RegistrationNumber, @Batch, @DateOfBirth,
                 @PhoneNumber, @Email, @Address, @Gender, @Status, @RecDate, @Skills, @GithubUrl,
                 @LinkedinUrl, @ResumePath, @GuardianName, @GuardianPhone, @PhotoPath, @AcademicProgrammeId)";

        try
        {
            await using var connection = _dbConnectionProvider.CreateConnection();
            await connection.OpenAsync();
            await connection.ExecuteAsync(createstd,model);
            TempData["Message"] = "Student created successfully";
            return RedirectToAction("Report");
            
        }
        catch (PostgresException ex)
        {
            _logger.LogError(ex, "Failed to insert student with registration number {RegistrationNumber}.", model.RegistrationNumber);
            TempData["Error"] = "Student could not be saved because of a database error. Please try again.";
            await PopulateFacultyAndProgrammeAsync();
            return View(model);
        }
        
    }

    private async Task PopulateFacultyAndProgrammeAsync()
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        await connection.OpenAsync();

        const string getfaculties = @"
            select id, name, status
            from faculty
            where status = 1
            order by name";

        var faculties = (await connection.QueryAsync<FacultyModel>(getfaculties)).ToList();
        ViewBag.Faculties = faculties
            .Select(x => new SelectListItem { Value = x.id.ToString(), Text = x.name })
            .ToList();

        const string getprogrammes = @"
            select id, name, facultyid, status
            from academicprogramme
            where status = 1
            order by name";

        var programmes = (await connection.QueryAsync<AcademicProgrammeModel>(getprogrammes)).ToList();
        ViewBag.Programmes = programmes;
    }

    public async Task<IActionResult> Report()
    {
        const string getstdreport = @"
            SELECT s.id, s.firstname, s.middlename, s.lastname, s.age, s.registrationnumber, s.batch, s.dateofbirth,
                   s.phonenumber, s.email, s.address, s.gender, s.status, s.recdate, s.skills, s.githuburl,
                   s.linkedinurl, s.resumepath, s.guardianname, s.guardianphone, s.photopath,
                   s.academicprogrammeid, f.name AS Faculty, ap.name AS AcademicProgramme
            FROM public.students s
            LEFT JOIN academicprogramme ap ON ap.id = s.academicprogrammeid
            LEFT JOIN faculty f ON f.id = ap.facultyid
            ORDER BY s.id";

        try
        {
            await using var connection = _dbConnectionProvider.CreateConnection();
            await connection.OpenAsync();

            return View(await connection.QueryAsync<StudentModel>(getstdreport));
        }
        catch (PostgresException ex)
        {
            _logger.LogError(ex, "Failed to load the student report.");
            TempData["Error"] = "Student report could not be loaded because of a database error.";
            return View(Array.Empty<StudentModel>());
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        const string getstudent = @"
            SELECT s.id, s.firstname, s.middlename, s.lastname, s.age, s.registrationnumber, s.batch, s.dateofbirth,
                   s.phonenumber, s.email, s.address, s.gender, s.status, s.recdate, s.skills, s.githuburl,
                   s.linkedinurl, s.resumepath, s.guardianname, s.guardianphone, s.photopath,
                   s.academicprogrammeid, f.name AS Faculty, ap.name AS AcademicProgramme
            FROM public.students s
            LEFT JOIN academicprogramme ap ON ap.id = s.academicprogrammeid
            LEFT JOIN faculty f ON f.id = ap.facultyid
            WHERE s.id = @id";

        await using var connection = _dbConnectionProvider.CreateConnection();
        await connection.OpenAsync();

        var student = await connection.QueryFirstOrDefaultAsync<StudentModel>(getstudent, new { id });
        if (student is null)
        {
            return NotFound();
        }

        return PartialView("_StudentCard", student);
    }

    private async Task<bool> TrySavePhotoAsync(StudentModel model)
    {
        if (model.ResumeFile is null || model.ResumeFile.Length == 0)
        {
            return true;
        }

        var extension = Path.GetExtension(model.ResumeFile.FileName);
        if (!AllowedPhotoExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase) ||
            !AllowedPhotoContentTypes.Contains(model.ResumeFile.ContentType, StringComparer.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("ResumeFile", "Please upload a JPG, PNG, or WebP image.");
            return false;
        }

        if (model.ResumeFile.Length > MaxPhotoSize)
        {
            ModelState.AddModelError("ResumeFile", "Photo must be 2 MB or smaller.");
            return false;
        }

        var fileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        var fullPath = Path.Combine(_uploadSettings.PhotoRoot, fileName);

        await using var stream = System.IO.File.Create(fullPath);
        await model.ResumeFile.CopyToAsync(stream);

        model.ResumePath = $"{UploadSettings.RequestPath}/{fileName}";
        return true;
    }
}
