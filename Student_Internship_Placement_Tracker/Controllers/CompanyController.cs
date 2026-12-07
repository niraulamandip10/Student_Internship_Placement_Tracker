using Dapper;
using Microsoft.AspNetCore.Mvc;
using Student_Internship_Placement_Tracker.Data;
using Student_Internship_Placement_Tracker.Models;

namespace Student_Internship_Placement_Tracker.Controllers;

public class CompanyController : Controller
{
    private readonly IDbConnectionProvider _dbConnectionProvider;

    public CompanyController(IDbConnectionProvider dbConnectionProvider)
    {
        _dbConnectionProvider = dbConnectionProvider;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CompanyModel company)
    {
        if (ModelState.IsValid)
        {
            var connection = _dbConnectionProvider.CreateConnection();
            var createcomp =
                "Insert Into company (companyname , industry,companytype,description,establishmentdate,email,phone,address,country,state,district,city,officialwebsite,linkedin,status,verificationstatus,recdate,contactperson,contactpersonemail,contactpersonphone,contactpersondesignation) values (@CompanyName,@Industry,@CompanyType,@Description,@EstablishmentDate,@Email,@Phone,@Address,@Country,@State,@District,@City,@OfficialWebsite,@LinkedIn,@Status,@VerificationStatus,@RecDate,@ContactPerson,@ContactPersonEmail,@ContactPersonPhone,@ContactPersonDesignation)";
            
            await connection.QueryAsync(createcomp, company);
            TempData["Success"] = "Company Created Successfully";
            return RedirectToAction("Report");
        }
        
        TempData["Error"] = "Please Insert a Valid Data";
        return View();
        
        
    }

    [HttpGet]
    public async Task<IActionResult> Report()
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var getrep =await connection.QueryAsync<CompanyModel>("Select * from company");
        return View(getrep);
    }
  
    
}