namespace SMSApp.Models;
public class StudentCourse
{
    public int Id { get; set; }
    public int CourseID { get; set; }
    public string? StudentRollNumber { get; set;}
    public string? CourseName { get; set; }
    public string? Status { get; set;}   
    public int Marks { get; set; }
    public string? Grade { get; set; }
}