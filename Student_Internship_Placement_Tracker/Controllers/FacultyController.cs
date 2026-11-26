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
    public async Task<IActionResult> Report(FacultyModel model)
    {
        if (ModelState.IsValid)
        {
            using var connection = _dbConnectionProvider.CreateConnection();
            
            var createfaculty = @"Insert into faculty (name) values (@name) ";
            await connection.ExecuteAsync(createfaculty);
            TempData["Success"] = "Faculty created Successfully !";
            return RedirectToAction("Report");

        }
        return View(model);
    }
    
}