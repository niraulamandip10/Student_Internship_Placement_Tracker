using System.ComponentModel.DataAnnotations;

namespace Student_Internship_Placement_Tracker.Models;
using Student_Internship_Placement_Tracker.Enums;

public class CompanyModel
{
    public int Id { get; set; }
    [Required]
    [StringLength(150)]
    public string CompanyName { get; set; }
    [Required]
    [StringLength(100)]
    public string Industry { get; set; }
    [Required]
    [StringLength(100)]
    public string CompanyType { get; set; }
    public string? Description { get; set; }
    public DateOnly? EstablishmentDate { get; set; }
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    [Phone]
    [StringLength(20)]
    public string Phone { get; set; }
    [Required]
    public string Address { get; set; }
    public string? Country { get; set; }
    public string? State { get; set; }
    public string? District { get; set; }
    public string? City { get; set; }
    [Required]
    [Url]
    [StringLength(500)]
    public string OfficialWebsite { get; set; }
    [Url]
    [StringLength(500)]
    public string? LinkedIn { get; set; }
    public Status Status { get; set; } = Status.Active;
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.NotVerified;
    public DateTime RecDate {get; set;} = DateTime.Now;
    
    [Required]
    [StringLength(150)]
    public string ContactPerson {get; set;}
    [EmailAddress]
    [Required]
    [StringLength(300)]
    public string ContactPersonEmail {get; set;}
    [Phone]
    [Required]
    [StringLength(20)]
    public string ContactPersonPhone {get; set;}
    public string? ContactPersonDesignation {get; set;}
   
    

    
}