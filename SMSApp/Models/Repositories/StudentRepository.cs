using SMSApp.Models.Interfaces;
using Microsoft.Data.SqlClient;
using Dapper;

namespace SMSApp.Models.Repositories;

public class StudentRepository : IStudentRepo
{
    private readonly string _connectionString;

    public StudentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    private SqlConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public List<CourseInfo> GetEnrolledCourses(string studentRollNumber)
    {
        using var conn = CreateConnection();

        string query = @"
            SELECT c.CourseName, c.TeacherName
            FROM StudentCourse sc
            INNER JOIN CourseInfo c ON sc.CourseID = c.Id
            WHERE sc.StudentRollNumber = @studentRollNumber
            AND sc.Status = 'Enrolled';
        ";

        return conn.Query<CourseInfo>(query, new { studentRollNumber }).ToList();
    }

    public List<StudentCourse> GetCompletedCourses(string studentRollNumber)
    {
        using var conn = CreateConnection();

        string query = @"
            SELECT c.CourseName, sc.Marks, sc.Grade
            FROM StudentCourse sc
            INNER JOIN CourseInfo c ON sc.CourseID = c.Id
            WHERE sc.StudentRollNumber = @studentRollNumber
            AND sc.Status = 'Completed';
        ";

        return conn.Query<StudentCourse>(query, new { studentRollNumber }).ToList();
    }

    public Student GetStudentByEmail(string email)
    {
        using var conn = CreateConnection();
        string query = @"SELECT * FROM Students WHERE Email = @email";
        return conn.QueryFirstOrDefault<Student>(query, new { email });
    }
}
