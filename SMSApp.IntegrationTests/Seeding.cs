using Dapper;
using Microsoft.Data.SqlClient;

public static class TestDatabaseHelper
{
    private const string ConnectionString =
        "Server=AHMAD-PC\\SQLEXPRESS;Database=SMSDB_Test;Trusted_Connection=True;TrustServerCertificate=True;";

    public static void ResetDatabase()
    {
        using var conn = new SqlConnection(ConnectionString);

        conn.Execute("DELETE FROM StudentCourse");
        conn.Execute("DELETE FROM CourseInfo");
        conn.Execute("DELETE FROM Students");

        conn.Execute("""
            INSERT INTO Students
            (RollNumber, Name, Email, Department, BatchYear)
            VALUES
            ('STD-1', 'Ali', 'ali@test.com','SE', 2022);
        """);


        conn.Execute("""
            INSERT INTO CourseInfo (CourseName, TeacherName)
            VALUES ('Math', 'Sir Ahmed');
        """);

        conn.Execute("""
            INSERT INTO StudentCourse 
            (StudentRollNumber, CourseID, Status, Marks, Grade)
            VALUES ('STD-1', 1, 'Completed', 85, 'A');
        """);
    }
}
