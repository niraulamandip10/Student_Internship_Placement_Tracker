using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class AcademicProgrammeController : Controller
{
    private readonly IDbConnectionProvider _dbConnectionProvider;
    public AcademicProgrammeController(IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = dbConnectionProvider;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateFacultiesAsync();
        return View(new AcademicProgrammeModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(AcademicProgrammeModel model)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
         var  postProgramme = @"Insert into academicprogramme (name, facultyid) values (@name,@facultyid)";
        await connection.ExecuteAsync(postProgramme, model);
        TempData["Success"] = "Academic Programme Created Successfully";
        return RedirectToAction("Report");
        
        
    }

    [HttpGet]
    public async Task<IActionResult> Report()
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        const string getreport = @"
            select ap.id, ap.name, ap.facultyid, ap.status, f.name as FacultyName
            from academicprogramme ap
            left join faculty f on f.id = ap.facultyid
            order by ap.id";
        var programmes = await connection.QueryAsync<AcademicProgrammeModel>(getreport);
        return View(programmes);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();

        const string getprogramme = @"
            select ap.id, ap.name, ap.facultyid, ap.status, f.name as FacultyName
            from academicprogramme ap
            left join faculty f on f.id = ap.facultyid
            where ap.id = @id";

        var programme = await connection.QueryFirstOrDefaultAsync<AcademicProgrammeModel>(getprogramme, new { id });
        if (programme is null)
        {
            return NotFound();
        }

        await PopulateFacultiesAsync();
        return View(programme);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(AcademicProgrammeModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateFacultiesAsync();
            return View(model);
        }

        await using var connection = _dbConnectionProvider.CreateConnection();
        const string updedit = "Update academicprogramme set name = @name, facultyid = @facultyid where id = @id";
        await connection.ExecuteAsync(updedit, model);
        TempData["Success"] = "Academic Programme Updated";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        const string dltacademic = "delete from academicprogramme where id = @id";
        await connection.ExecuteAsync(dltacademic, new { id });
        TempData["Success"] = "Academic Programme Deleted";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public async Task<IActionResult> Activate(int id)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        const string activate = "update academicprogramme set status = 1 where id = @id";
        await connection.ExecuteAsync(activate, new { id });
        TempData["Success"] = "Academic Programme Activated";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public async Task<IActionResult> Deactivate(int id)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        const string deactivate = "update academicprogramme set status = 2 where id = @id";
        await connection.ExecuteAsync(deactivate, new { id });
        TempData["Success"] = "Academic Programme Deactivated";
        return RedirectToAction("Report");
    }

    private async Task PopulateFacultiesAsync()
    {
        await using var connection = _dbConnectionProvider.CreateConnection();
        const string getfaculty = "select id as facultyid, name as FacultyName from faculty where status = 1 order by name";
        var faculties = await connection.QueryAsync<AcademicProgrammeModel>(getfaculty);
        ViewBag.Faculties = faculties;
    }
}