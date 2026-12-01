using System.Data;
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
    public  IActionResult Create()
    { 
        var connectin = _dbConnectionProvider.CreateConnection();
        var getfaculty = ("select id as FacultyId , name as FacultyName  from faculty where status = 1");
        var faculty = connectin.QueryAsync<AcademicProgrammeModel>(getfaculty);
        ViewBag.Faculties = faculty;
        return View(new AcademicProgrammeModel());
    }

    [HttpPost]
    public async Task<IActionResult> Create(AcademicProgrammeModel model)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        
        var postProgramme = @"Insert into academicprogramme (name, facultyid) values (@name,@facultyid)";
        await connection.ExecuteAsync(postProgramme, model);
        TempData["Success"] = "Academic Programme Created Successfully";
        return RedirectToAction("Report");
    }

    [HttpGet]
    public async Task<IActionResult> Report()
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var getreport = await connection.QueryAsync<AcademicProgrammeModel>("select * from academicprogramme");
        return View(getreport);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        await using var connection = _dbConnectionProvider.CreateConnection();

        const string getprogramme = @"
            select ap.id, ap.name, ap.facultyid, ap.status, f.name as FacultyName
            from academicprogramme ap
            join faculty f on f.id = ap.facultyid
            where ap.id = @id";

        var programme = await connection.QueryFirstOrDefaultAsync<AcademicProgrammeModel>(getprogramme, new { id });
        if (programme is null)
        {
            return NotFound();
        }

        const string getfaculty = @"
            select f.id as facultyid, f.name as FacultyName
            from faculty f right join  academicprogramme ap on  ap.facultyid = f.id where ap is null";

        ViewBag.Faculties = await connection.QueryAsync<AcademicProgrammeModel>(getfaculty);
        return View(programme);
        
    }

    [HttpPost]
    public async Task<IActionResult> Edit(AcademicProgrammeModel model)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var updedit = "Update academicprogramme set name =@name , facultyid = @facultyid  where id =@id";
        await connection.ExecuteAsync(updedit, model);
        TempData["Success"] = "Academic Programme Updated";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var dltacademic = "delete from academicprogramme where id = @id ";
        connection.ExecuteAsync(dltacademic, new {id});
        TempData["Success"] = "Academic Programme Deleted";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public IActionResult Activate(int id)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var activate = "update academicprogramme set status = 1 where id = @id";
        connection.ExecuteAsync(activate, id);
        TempData["Success"] = "Academic Programme Activated";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public IActionResult Deactivate(int id)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var deactivate = "update academicprogramme set status = 2 where id = @id";
        connection.ExecuteAsync(deactivate, id);
        TempData["Success"] = "Academic Programme Deactivated";
        return RedirectToAction("Report");
    }
}