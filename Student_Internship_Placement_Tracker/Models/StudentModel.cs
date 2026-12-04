using System.ComponentModel.DataAnnotations;

namespace Student_Internship_Placement_Tracker.Models;

using Student_Internship_Placement_Tracker.Enums;

public class StudentModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [Range(1, 120)]
    public int Age { get; set; }

    [Required]
    public int RegistrationNumber { get; set; }

    [Required]
    [Range(1900, 2100)]
    public int Batch { get; set; }

    [Required]
    public DateOnly DateOfBirth { get; set; }

    [Phone]
    [StringLength(15)]
    public string? PhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    public Gender Gender { get; set; }

    public Status Status { get; set; } = Status.Active;

    public DateTime RecDate { get; set; } = DateTime.Now;

    public string? Skills { get; set; }

    [Url]
    [StringLength(500)]
    public string? GithubUrl { get; set; }

    [Url]
    [StringLength(500)]
    public string? LinkedinUrl { get; set; }

    [StringLength(500)]
    public string? ResumePath { get; set; }

    public IFormFile? ResumeFile { get; set; }

    [StringLength(150)]
    public string? GuardianName { get; set; }

    [Phone]
    [StringLength(15)]
    public string? GuardianPhone { get; set; }

    [StringLength(500)]
    public string? PhotoPath { get; set; }
    
    public string? Faculty  { get; set; } 
    public int? FacultyId { get; set; }
    public string? AcademicProgramme { get; set; }
    public int?  AcademicProgrammeId { get; set; }
}
