using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SMSApp.Models;
using SMSApp.Models.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace SMSApp.Controllers;

[Authorize(Policy = "ViewDashboard")]
public class StudentController : Controller
{
    private IStudentRepo sr;

    private readonly UserManager<IdentityUser> _userManager;

    public StudentController(UserManager<IdentityUser> userManager, IStudentRepo sr)
    {
        _userManager = userManager;
        this.sr = sr;
    }
    public async Task<IActionResult> Dashboard()
    {
        var identityUser = await _userManager.GetUserAsync(User);

        if (identityUser == null)
            return RedirectToAction("Login", "Account");

        Student student = sr.GetStudentByEmail(identityUser.Email);
        if (student == null)
            return Content("Student not found in database.");
        ViewBag.CompletedCourses = sr.GetCompletedCourses(student.RollNumber);

        return View(student);
    }
    [Authorize(Policy = "ViewDashboard")]
    public IActionResult GetEnrolledCourses(string rollNumber)
    {
        var courses = sr.GetEnrolledCourses(rollNumber);
        return PartialView("_EnrolledCoursesRows", courses);
    }



}