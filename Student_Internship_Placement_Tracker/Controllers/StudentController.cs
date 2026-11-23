using Student_Internship_Placement_Tracker.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class StudentController : Controller
{
    private readonly IDbConnectionProvider _dbConnectionProvider;
  public StudentController(IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = dbConnectionProvider;
    }
  public IActionResult Create()
    {
        return View();
    }
 
    
}