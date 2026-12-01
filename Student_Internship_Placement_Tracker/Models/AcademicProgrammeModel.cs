namespace Student_Internship_Placement_Tracker.Models;
using Student_Internship_Placement_Tracker.Enums;

public class AcademicProgrammeModel
{
    public int id { get; set; }
    public string name { get; set; }
    public int facultyid { get; set; }
    public string FacultyName { get; set; }
    public Status status { get; set; }
    
    
        
}