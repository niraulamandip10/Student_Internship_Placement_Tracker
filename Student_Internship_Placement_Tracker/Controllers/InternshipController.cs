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

        var getcompany = connection.QueryAsync <InternshipModel>("select id as CompanyId , companyname as CompanyName from company c where status = 1 and verificationstatus = 1 ");
        var getacademicprogramme = connection.QueryAsync<InternshipModel>("select id as AcademicProgrammeId , name as AcademicProgrammeName from academicprogramme");
        
        ViewBag.Companies = await getcompany;
        ViewBag.AcademicProgramme = await getacademicprogramme;
        return View();
    }

}