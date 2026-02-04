using Microsoft.AspNetCore.Mvc;
using SMSApp.Models.Interfaces;

public class EnrolledCoursesViewComponent : ViewComponent
{
    private readonly IStudentRepo _repo;

    public EnrolledCoursesViewComponent(IStudentRepo repo)
    {
        _repo = repo;
    }

    public IViewComponentResult Invoke(string rollNumber)
    {
        var courses = _repo.GetEnrolledCourses(rollNumber);
        return View(courses);
    }
}
