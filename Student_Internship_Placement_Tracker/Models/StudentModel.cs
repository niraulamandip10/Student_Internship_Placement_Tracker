using System.ComponentModel.DataAnnotations;

namespace Student_Internship_Placement_Tracker.Models;

using Student_Internship_Placement_Tracker.Enums;

public class StudentModel
{
    public int Id { get; set; }
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; }
    [StringLength(50)]
    public string? MiddleName { get; set; }
    [Required]
    [StringLength(50)]
    public string LastName { get; set; }
    [Required]
    public int Age { get; set; }
    [Required]
    public int RegistrationNumber { get; set; }
    [Required]
    public int Batch { get; set; }
    [Required]
    public DateOnly DateOfBirth { get; set; }
    [Phone]
    public int PhoneNumber { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Address { get; set; }
    [Required]
    public Gender Gender { get; set; }
    public Status Status { get; set; } = Status.Active;
    public DateTime RecDate { get; set; } = DateTime.Now;
    public string Skills { get; set; }
    [Url] 
    public string GithubUrl { get; set; }
    [Url]
    public string LinkedinUrl { get; set; }
    public string? ResumePath { get; set; }
    public string GuardianName { get; set; }
    [Phone]
    public int GuardianPhone { get; set; }
    public string PhotoPath { get; set; }
}