using System.Runtime.CompilerServices;
using SMSApp.Models.Interfaces;
using Microsoft.Data.SqlClient;
using Dapper;

namespace SMSApp.Models.Repositories;

public class AdminRepository : IAdminRepo
{
    private readonly static string connectionString = "Server=AHMAD-PC\\SQLEXPRESS;Database=SMSDB;Trusted_Connection=True;TrustServerCertificate=True;";
    private SqlConnection conn = new (connectionString);
    public List<CourseInfo> GetAllCourses()
    {
        string query = "SELECT CourseName, TeacherName FROM CourseInfo";
        return conn.Query<CourseInfo>(query).ToList();
    }

    async public Task<bool> AddStudent(Student student)
    {
        string query = @"INSERT INTO Students (Name, RollNumber, Email, Department, BatchYear) VALUES (@Name, @RollNumber, @Email, @Department, @BatchYear)";
        int rows = await conn.ExecuteAsync(query, new{student.Name,student.RollNumber,student.Email,student.Department,student.BatchYear});
        return rows > 0;
    }

    public CourseInfo GetCourseByName(string name)
    {
        string query = @"SELECT * FROM CourseInfo WHERE CourseName = @name";
        return conn.QueryFirstOrDefault<CourseInfo>(query, new { name });
    }

    async public Task<bool> AssignCourse(CourseInfo course, int BatchYear, string Department)
    {

        string getStudentsQuery = @"SELECT RollNumber FROM Students WHERE BatchYear = @BatchYear AND Department = @Department";

        var students = (await conn.QueryAsync<string>(getStudentsQuery, new { BatchYear, Department })).ToList();

        if (students.Count == 0)
            return false;    

        string insertQuery = @"INSERT INTO StudentCourse (CourseID, StudentRollNumber, CourseName, Status, Marks, Grade) VALUES (@CourseID, @StudentRollNumber, @CourseName, 'Enrolled', 0, null)";

        foreach (var roll in students)
        {
            await conn.ExecuteAsync(insertQuery, new
            {
                CourseID = course.Id,
                StudentRollNumber = roll,
                CourseName = course.CourseName,
            });
        }

        return true;
    }

    public string CalculateGrade(int marks)
    {
        if(marks<50) return "F";
        else if(marks>= 50 && marks <=54) return "D";
        else if(marks >=55 && marks <=57) return "C-";
        else if(marks >=58 && marks <=60) return "C";
        else if(marks >=61 && marks <=64) return "C+";
        else if(marks >=65 && marks <=69) return "B-";
        else if(marks >=70 && marks <=74) return "B";
        else if(marks >=75 && marks <=79) return "B+";
        else if(marks >=80 && marks <=84) return "A-";
        return "A";

    }

    public bool UploadMarks(StudentCourse studentCourse)
    {
        string query = @"SELECT COUNT(*) FROM StudentCourse WHERE StudentRollNumber = @StudentRollNumber AND CourseName = @CourseName";
        int count = conn.ExecuteScalar<int>(query, new { studentCourse.StudentRollNumber, studentCourse.CourseName });
        if (count > 0)
        {
            string query2 = @"UPDATE StudentCourse SET Marks = @Marks, Status = @Status, Grade=@Grade WHERE StudentRollNumber = @StudentRollNumber AND CourseName = @CourseName";
            int rows = conn.Execute(query2, studentCourse);
            return rows > 0;
        }
        else
        {
            string query3 = @"
                INSERT INTO StudentCourse (CourseID,StudentRollNumber, CourseName, Status, Marks,Grade)
                VALUES (@CourseID, @StudentRollNumber, @CourseName, @Status, @Marks, @Grade)";
            int rows = conn.Execute(query3, new {studentCourse.CourseID,studentCourse.StudentRollNumber,studentCourse.CourseName,studentCourse.Status,studentCourse.Marks,studentCourse.Grade});
            return rows > 0;
        }
    }

    public Student? GetStudentByRoll(string rollNumber)
    {
        string query = "SELECT * FROM Students WHERE RollNumber = @rollNumber";
        return conn.QueryFirstOrDefault<Student>(query, new { rollNumber });
    }

    public bool UpdateStudent(Student student)
    {
        string query = @"UPDATE Students SET Name = @Name,Email = @Email WHERE RollNumber = @RollNumber";
        int rows = conn.Execute(query, new {student.Name,student.Email,student.RollNumber});
        return rows > 0;
    }

    public bool DeleteStudent(string rollNumber)
    {
        string query = "DELETE FROM StudentCourse WHERE StudentRollNumber = @rollNumber";
        conn.Execute(query, new { rollNumber });
        string query2 = "DELETE FROM Students WHERE RollNumber = @rollNumber";
        int rows = conn.Execute(query2, new { rollNumber });
        return rows > 0;
    }

    public async Task<List<Student>> GetStudentsByBatchAndDepartment(int batchYear, string department)
    {
        var students = await conn.QueryAsync<Student>(
            "SELECT * FROM Students WHERE BatchYear = @BatchYear AND Department = @Department",
            new { BatchYear = batchYear, Department = department }
        );
        return students.ToList();
    }

    public Dictionary<string, int> GetStudentCountByDepartment()
    {

        string query = @"SELECT Department, COUNT(*) AS Total FROM Students GROUP BY Department";
        return conn.Query(query)
            .ToDictionary(
                x => (string)x.Department,
                x => (int)x.Total
            );
    }
}