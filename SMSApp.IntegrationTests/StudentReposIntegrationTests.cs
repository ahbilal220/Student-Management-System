using Microsoft.Extensions.Configuration;
using SMSApp.Models.Repositories;

public class StudentRepositoryIntegrationTests
{
    private readonly StudentRepository _repo;

    public StudentRepositoryIntegrationTests()
    {
        TestDatabaseHelper.ResetDatabase();

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["ConnectionStrings:DefaultConnection"] =
                    "Server=AHMAD-PC\\SQLEXPRESS;Database=SMSDB_Test;Trusted_Connection=True;TrustServerCertificate=True;"
            })
            .Build();

        _repo = new StudentRepository(config);
    }

    [Fact]
    public void GetStudentByEmail_ValidEmail_ReturnsStudent()
    {
        var student = _repo.GetStudentByEmail("ali@test.com");

        Assert.NotNull(student);
        Assert.Equal("Ali", student.Name);
    }
}
