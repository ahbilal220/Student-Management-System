namespace SMSApp.Models.Interfaces;
public interface IStudentRepo
{
    Student GetStudentByEmail(string email);
    List<CourseInfo> GetEnrolledCourses(string studentID);
    List<StudentCourse> GetCompletedCourses(string studentID);
}