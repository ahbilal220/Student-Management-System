using SMSApp.Models.Interfaces;
public class StudentService
{
    private readonly IStudentRepo _repo;

    public StudentService(IStudentRepo repo)
    {
        _repo = repo;
    }

    public bool IsStudentEligibleForGraduation(string email)
    {
        var student = _repo.GetStudentByEmail(email);

        if (student == null)
            return false;

        return student.BatchYear <= 2021;
    }
}
