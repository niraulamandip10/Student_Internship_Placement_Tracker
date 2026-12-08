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
        var getrep =await connection.QueryAsync<CompanyModel>("Select * from company where verificationstatus = 1");
        return View(getrep);
    }

    [HttpPost]
    public async Task<IActionResult> Deactivate(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();

        await connection.ExecuteAsync("Update company set status = 2 where id =@id", new { id });
        TempData["Success"] = "Company deactivated successfully";
        return RedirectToAction("Report");

    }

    [HttpPost]
    public async Task<IActionResult> Activate(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        await connection.ExecuteAsync("update company set status = 1 where id =@id", new { id });
        TempData["Success"] = "Company activated successfully";
        return RedirectToAction("Report");
    }

    [HttpPost]
    public async Task<IActionResult> Verify(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        
        await connection.ExecuteAsync("update company set verificationstatus = 1 where id =@id",new { id });
        TempData["Success"] = "Company verified successfully";
        return RedirectToAction("VerificationReport");
    }

    [HttpPost]
    public async Task<IActionResult> Reject(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        
        await connection.ExecuteAsync("update company set verificationstatus = 3 where id =@id", new { id });
        TempData["Success"] = "Company rejected successfully";
        return RedirectToAction("VerificationReport");
        
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        var edit = await connection.QueryFirstOrDefaultAsync<CompanyModel>("Select * from company where id =@id", new { id });
        if (edit is null)
        {
            return NotFound();
        }
        return View(edit);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id ,CompanyModel company)
    {
        using var connection = _dbConnectionProvider.CreateConnection();
        var edit = "Update company set companyname= @CompanyName, industry = @Industry,companytype = @CompanyType,description=@Description,establishmentdate = @EstablishmentDate,email = @Email,phone=@Phone,address=@Address,country = @Country,state=@State,district=@District,city=@City,officialwebsite = @OfficialWebsite,linkedin=@LinkedIn,contactperson=@ContactPerson,contactpersonemail=@ContactPersonEmail,contactpersonphone =@ContactPersonPhone,contactpersondesignation=@ContactPersonDesignation where id = @Id";
        company.Id = id;
        await connection.ExecuteAsync(edit, company);
        TempData["Success"] = "Company Edited Successfully";
        return RedirectToAction("Report");
    }

    [HttpGet]
    public async Task<IActionResult> VerificationReport()
    {
        var connection = _dbConnectionProvider.CreateConnection();
        var getrep = await connection.QueryAsync<CompanyModel>("Select * from company where verificationstatus in (2,3)");
        return View(getrep);
    }
    
    
    
}