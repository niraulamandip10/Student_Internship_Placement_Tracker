using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Npgsql;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class StudentController : Controller
{
    private const long MaxResumeSize = 5 * 1024 * 1024;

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

    public async Task< IActionResult> Create()
    {
        var connection = _dbConnectionProvider.CreateConnection();
        
        var getfacultydetails = "select f.id as FacultyId , f.name as FacultyName , a.id as AcademicProgrammeId,a.name as AcademicProgramme from faculty f left join public.academicprogramme a on f.id = a.facultyid";
         
      var result= await connection.QueryAsync<StudentModel>(getfacultydetails);
      
      var faculty = result.GroupBy(x => x.FacultyId).Select(x =>  new SelectListItem
      {
          Value = x.Key.ToString(),
          Text = x.First().Faculty.ToString()
      }).ToList();
      ViewBag.faculty = faculty;

      var programme = result.Where(x => x.AcademicProgrammeId.HasValue).Select(x => new SelectListItem
      {
          Value = x.AcademicProgrammeId.ToString(),
          Text = x.AcademicProgramme.ToString()
      }).ToList();
    ViewBag.programme = programme;
       
        
        return View(new StudentModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(StudentModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (!await TrySaveResumeAsync(model))
        {
            return View(model);
        }

        const string createstd = @"
            INSERT INTO public.students
                (firstname, middlename, lastname, age, registrationnumber, batch, dateofbirth,
                 phonenumber, email, address, gender, status, recdate, skills, githuburl,
                 linkedinurl, resumepath, guardianname, guardianphone, photopath)
            VALUES
                (@FirstName, @MiddleName, @LastName, @Age, @RegistrationNumber, @Batch, @DateOfBirth,
                 @PhoneNumber, @Email, @Address, @Gender, @Status, @RecDate, @Skills, @GithubUrl,
                 @LinkedinUrl, @ResumePath, @GuardianName, @GuardianPhone, @PhotoPath)";

        try
        {
            await using var connection = _dbConnectionProvider.CreateConnection();
            await connection.OpenAsync();

            var rowsAffected = await connection.ExecuteAsync(createstd, model);
            if (rowsAffected != 1)
            {
                TempData["Error"] = "Student could not be saved. Please try again.";
                return View(model);
            }
        }
        catch (PostgresException ex)
        {
            _logger.LogError(ex, "Failed to insert student with registration number {RegistrationNumber}.", model.RegistrationNumber);
            TempData["Error"] = "Student could not be saved because of a database error. Please try again.";
            return View(model);
        }

        TempData["Message"] = "Student created successfully";
        return RedirectToAction("Report");
    }

    public async Task<IActionResult> Report()
    {
        const string getstdreport = @"
            SELECT id, firstname, middlename, lastname, age, registrationnumber, batch, dateofbirth,
                   phonenumber, email, address, gender, status, recdate, skills, githuburl,
                   linkedinurl, resumepath, guardianname, guardianphone, photopath
            FROM public.students
            ORDER BY id";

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

    private async Task<bool> TrySaveResumeAsync(StudentModel model)
    {
        if (model.ResumeFile is null || model.ResumeFile.Length == 0)
        {
            return true;
        }

        var extension = Path.GetExtension(model.ResumeFile.FileName);
        if (!string.Equals(extension, ".pdf", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(model.ResumeFile.ContentType, "application/pdf", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("ResumeFile", "Please upload a PDF file.");
            return false;
        }

        if (model.ResumeFile.Length > MaxResumeSize)
        {
            ModelState.AddModelError("ResumeFile", "Resume must be 5 MB or smaller.");
            return false;
        }

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(_uploadSettings.ResumeRoot, fileName);

        await using var stream = System.IO.File.Create(fullPath);
        await model.ResumeFile.CopyToAsync(stream);

        model.ResumePath = $"{UploadSettings.RequestPath}/{fileName}";
        return true;
    }
}
