using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class StudentController : Controller
{
    private const long MaxResumeSize = 5 * 1024 * 1024;

    private readonly IDbConnectionProvider _dbConnectionProvider;
    private readonly UploadSettings _uploadSettings;

    public StudentController(IDbConnectionProvider dbConnectionProvider, UploadSettings uploadSettings)
    {
        _dbConnectionProvider = dbConnectionProvider;
        _uploadSettings = uploadSettings;
    }

    public IActionResult Create()
    {
        return View();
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

        using var connection = _dbConnectionProvider.CreateConnection();

        const string createstd = @"
            INSERT INTO public.students
                (firstname, middlename, lastname, age, registrationnumber, batch, dateofbirth,
                 phonenumber, email, address, gender, status, recdate, skills, githuburl,
                 linkedinurl, resumepath, guardianname, guardianphone, photopath)
            VALUES
                (@FirstName, @MiddleName, @LastName, @Age, @RegistrationNumber, @Batch, @DateOfBirth,
                 @PhoneNumber, @Email, @Address, @Gender, @Status, @RecDate, @Skills, @GithubUrl,
                 @LinkedinUrl, @ResumePath, @GuardianName, @GuardianPhone, @PhotoPath)";

        var rowsAffected = await connection.ExecuteAsync(createstd, model);
        if (rowsAffected != 1)
        {
            TempData["Error"] = "Student could not be saved. Please try again.";
            return View(model);
        }

        TempData["Message"] = "Student created successfully";
        return RedirectToAction("Create");
    }

    public async Task<IActionResult> Report()
    {
        using var connection = _dbConnectionProvider.CreateConnection();

        const string getstdreport = @"
            SELECT id, firstname, middlename, lastname, age, registrationnumber, batch, dateofbirth,
                   phonenumber, email, address, gender, status, recdate, skills, githuburl,
                   linkedinurl, resumepath, guardianname, guardianphone, photopath
            FROM public.students
            ORDER BY id";

        return View(await connection.QueryAsync<StudentModel>(getstdreport));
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
