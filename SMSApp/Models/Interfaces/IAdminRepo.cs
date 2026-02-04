namespace SMSApp.Models.Interfaces;
public interface IAdminRepo
{
    List<CourseInfo> GetAllCourses();
    Task<bool> AssignCourse(CourseInfo course,int BatchYear, string Department);
    bool UploadMarks(StudentCourse studentCourse);
    Task<bool> AddStudent(Student student);
    Student? GetStudentByRoll(string rollNumber);
    bool UpdateStudent(Student student);
    bool DeleteStudent(string rollNumber);
    CourseInfo GetCourseByName(string name);
    string CalculateGrade(int marks);
    Task<List<Student>> GetStudentsByBatchAndDepartment(int batchYear, string department);
    Dictionary<string, int> GetStudentCountByDepartment();

    
}