namespace Student_Internship_Placement_Tracker.Models;
using Student_Internship_Placement_Tracker.Enums;

public class FacultyModel
{
    public int id { get; set; }
    public string name { get; set; }
    public Status status { get; set; } = Status.Active;

}