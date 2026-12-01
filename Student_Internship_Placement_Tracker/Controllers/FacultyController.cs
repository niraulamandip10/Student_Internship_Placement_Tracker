using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class FacultyController : Controller
{
    private readonly IDbConnectionProvider _dbConnectionProvider;

    public FacultyController(IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = dbConnectionProvider;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(FacultyModel model)
    {
        if (ModelState.IsValid)
        {
            using var connection = _dbConnectionProvider.CreateConnection();
            
            var createfaculty = @"Insert into faculty (name) values (@name) ";
            await connection.ExecuteAsync(createfaculty,model);
            TempData["Success"] = "Faculty created Successfully !";
            return RedirectToAction("Create");

        }
        return View(model);
    }

    public async Task<IActionResult> Report()
    {
        using var connection = _dbConnectionProvider.CreateConnection();

        var getFacRep = await connection.QueryAsync<FacultyModel>("Select * from faculty");
        
        return View(getFacRep);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        
        var getrep = await connection.QueryFirstOrDefaultAsync<FacultyModel>("select * from faculty where id = @id", new { id });
        return View(getrep);

    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, FacultyModel model)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        var postfaculty = "Update faculty set name = @name";
        model.id = id;
        await connection.ExecuteAsync(postfaculty, model);
        TempData["Success"] = "Faculty updated successfully !";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public async Task<IActionResult> Deactivate(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();

        var checkstatus = connection.QuerySingleAsync<int>(
            "select count(ap.id) from faculty f  join academicprogramme ap on f.id = ap.facultyid where ap.status = 1 and  facultyid = @id");

        if (checkstatus is not null)
        {
            await connection.ExecuteAsync("update faculty set status = 2 where id = @id", new { id });
            TempData["Success"] = "Faculty deactivated successfully !";
            return RedirectToAction("Report");
        }
        {
            TempData["Error"]= " All Academic Programme not deactivated of this Faculty ! ";
            return RedirectToAction("Report");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Activate(int id)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        
        var activate = "update faculty set status = 1 where id = @id";
        await connection.ExecuteAsync(activate, new { id });
        TempData["Success"] = "Faculty activated successfully !";
        return RedirectToAction("Report");
        
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var connection = _dbConnectionProvider.CreateConnection();

        var checkfaculty =
            await connection.ExecuteAsync("select count(id) from academicprogramme where facultyid = @id");

        if (checkfaculty == 0)
        {
            await connection.ExecuteAsync("Delete from faculty where id = @id", new { id });
            TempData["Success"] = "Faculty deleted successfully !";
            return RedirectToAction("Report");
        }

        {
            TempData["Error"] = "First delete all academicprogramme to delete faculty!";
            return RedirectToAction("Report");
        }
    }
}