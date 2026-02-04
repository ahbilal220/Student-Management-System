using Moq;
using SMSApp.Models.Interfaces;
using SMSApp.Models;
using Xunit;

public class StudentServiceTests
{
    private readonly Mock<IStudentRepo> _repoMock;
    private readonly StudentService _service;

    public StudentServiceTests()
    {
        _repoMock = new Mock<IStudentRepo>();
        _service = new StudentService(_repoMock.Object);
    }

    [Fact]
    public void IsStudentEligibleForGraduation_StudentGraduated_ReturnsTrue()
    {
        _repoMock
            .Setup(r => r.GetStudentByEmail("ali@test.com"))
            .Returns(new Student
            {
                Email = "ali@test.com",
                BatchYear = 2020
            });

        var result = _service.IsStudentEligibleForGraduation("ali@test.com");

        Assert.True(result);
    }

    [Fact]
    public void IsStudentEligibleForGraduation_StudentNotFound_ReturnsFalse()
    {
        _repoMock
            .Setup(r => r.GetStudentByEmail(It.IsAny<string>()))
            .Returns((Student)null);

        var result = _service.IsStudentEligibleForGraduation("missing@test.com");

        Assert.False(result);
    }

    [Fact]
    public void IsStudentEligibleForGraduation_RecentBatch_ReturnsFalse()
    {
        _repoMock
            .Setup(r => r.GetStudentByEmail("new@test.com"))
            .Returns(new Student
            {
                Email = "new@test.com",
                BatchYear = 2023
            });

        var result = _service.IsStudentEligibleForGraduation("new@test.com");

        Assert.False(result);
    }
}
