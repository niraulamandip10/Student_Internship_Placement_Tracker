using System.ComponentModel.DataAnnotations;

namespace Student_Internship_Placement_Tracker.Models;
using Student_Internship_Placement_Tracker.Enums;

public class InternshipModel
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string? CompanyName { get; set; }
    public int AcademicProgramId { get; set; }
    public string? AcademicProgramName { get; set; }
    [Required]
    [StringLength(150)]
    public string Title { get; set; }
    [Required]
    public string Description { get; set; }
    [Required]
    public string Requirements { get; set; }
    [Required]
    public string Responsibilities { get; set; }
    [Required]
    [StringLength(200)]
    public string Address { get; set; }
    [Required]
    public int NumberOfPositions { get; set; }
    public Decimal? Amount { get; set; }
    [Required]
    public DateTime RecDate { get; set; } = DateTime.Now;
    [Required]
    public DateOnly StartDate { get; set; }
    [Required]
    public DateOnly DeadLine { get; set; }
    [Required]
    public Status Status { get; set; } =  Status.Active;
    [Required]
    public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.NotVerified;
    [Required]
    public VacancyStatus VacancyStatus { get; set; }
    
    
    
    
  
}