using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class InternshipController : Controller
{
    private readonly IDbConnectionProvider _dbConnectionProvider;
    
    public InternshipController(IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = dbConnectionProvider;
    }

    [HttpGet]
    public async Task<IActionResult> CreateInternship()
    {
        var connection = _dbConnectionProvider.CreateConnection();

        var getcompany = await connection.QueryAsync <InternshipModel>("select id as CompanyId , companyname as CompanyName from company c where status = 1 and verificationstatus = 1 ");
        var getacademicprogram = await connection.QueryAsync<InternshipModel>("select id as AcademicProgramId , name as AcademicProgramName from academicprogramme");
        
        ViewBag.Companies =  getcompany;
        ViewBag.AcademicProgram =  getacademicprogram;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> CreateInternship(InternshipModel model)
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var postInternship =
            "Insert into internshipvacancy (companyid,academicprogramid,title , description,requirements,responsiblities,address,noofpositions,amount,recdate,startdate,deadline) values (@CompanyId,@AcademicProgramId,@Title,@Description,@Requirements,@Responsibilities,@Address,@NumberOfPositions,@Amount,@RecDate,@StartDate,@DeadLine)";
        await  connection.ExecuteAsync(postInternship, model);
        TempData["Success"] = "Internship Vacancy created successfully";
        return RedirectToAction("CreateInternship");
    }
    
}