using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SMSApp.Models;
using SMSApp.Models.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using SMSApp.Hubs;

namespace SMSApp.Controllers;

[Authorize(Policy = "ManageStudents")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> userManager;
    private readonly IAdminRepo ar;
    private readonly IHubContext<EnrolledCoursesHub> hubContext;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IAdminRepo _ar, UserManager<IdentityUser> _userManager, IHubContext<EnrolledCoursesHub> _hubContext, ILogger<AdminController> logger)
    {
        ar = _ar;
        userManager = _userManager;
        hubContext = _hubContext;
        _logger = logger;
    }

    public IActionResult Dashboard()
    {
        _logger.LogInformation("Accessed Dashboard");
        return View();
    }

    [Authorize(Policy = "AssignCourses")]
    public IActionResult AssignCourse()
    {
        _logger.LogInformation("Accessed AssignCourse GET");
        return View();
    }

    [Authorize(Policy = "AssignCourses")]
    [HttpPost]
    public async Task<IActionResult> AssignCourse(int BatchYear, string Department, string CourseName)
    {
        _logger.LogInformation("AssignCourse POST called for Course: {CourseName}, Batch: {BatchYear}, Department: {Department}", CourseName, BatchYear, Department);

        CourseInfo course = ar.GetCourseByName(CourseName);
        if (course == null)
        {
            _logger.LogError("AssignCourse failed. Course not found: {CourseName}", CourseName);
            TempData["Error"] = "Course not found.";
            return RedirectToAction("AssignCourse");
        }

        bool assigned = await ar.AssignCourse(course, BatchYear, Department);

        if (assigned)
        {
            _logger.LogInformation("Course assigned successfully: {CourseName}", CourseName);
            TempData["Success"] = "Course assigned successfully!";
            var students = await ar.GetStudentsByBatchAndDepartment(BatchYear, Department);
            foreach (var student in students)
            {
                await hubContext.Clients.Group(student.RollNumber).SendAsync("CourseAssigned", course.CourseName);
            }
        }
        else
        {
            _logger.LogWarning("Course assignment failed or no students found: {CourseName}", CourseName);
            TempData["Error"] = "Course assignment failed or no students found.";
        }

        return RedirectToAction("Dashboard");
    }

    [Authorize(Policy = "AssignCourses")]
    public IActionResult AllCourses()
    {
        _logger.LogInformation("Fetching all courses");
        var courses = ar.GetAllCourses();
        return Json(courses);
    }

    [Authorize(Policy = "UploadMarks")]
    public IActionResult UploadMarks()
    {
        _logger.LogInformation("Accessed UploadMarks GET");
        return View();
    }

    [Authorize(Policy = "UploadMarks")]
    [HttpPost]
    public async Task<IActionResult> UploadMarks(string Department, int BatchYear, string CourseName, IFormFile MarksFile)
    {
        _logger.LogInformation("UploadMarks POST called for Course: {CourseName}, Batch: {BatchYear}, Department: {Department}", CourseName, BatchYear, Department);

        if (MarksFile == null || MarksFile.Length == 0)
        {
            _logger.LogWarning("UploadMarks failed. No file selected.");
            TempData["Error"] = "Please select a valid CSV file.";
            return View();
        }
        if (!MarksFile.FileName.EndsWith(".csv"))
        {
            _logger.LogWarning("UploadMarks failed. Invalid file type: {FileName}", MarksFile.FileName);
            TempData["Error"] = "Only CSV files are allowed.";
            return View();
        }

        try
        {
            using (var stream = MarksFile.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                string? line;
                int successCount = 0;
                int failCount = 0;
                bool isFirstLine = true;

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (isFirstLine)
                    {
                        isFirstLine = false;
                        if (line.Contains("RollNumber") || line.Contains("Marks"))
                            continue; 
                    }

                    var parts = line.Split(',');

                    if (parts.Length < 2)
                    {
                        failCount++;
                        continue;
                    }

                    string rollNumber = parts[0].Trim();
                    bool marksParsed = int.TryParse(parts[1].Trim(), out int marks);

                    if (!marksParsed)
                    {
                        failCount++;
                        continue;
                    }

                    string grade = ar.CalculateGrade(marks);
                    CourseInfo course = ar.GetCourseByName(CourseName);

                    var studentCourse = new StudentCourse
                    {
                        StudentRollNumber = rollNumber,
                        CourseID = course.Id,
                        CourseName = course.CourseName,
                        Status = "Completed",
                        Marks = marks,
                        Grade = grade
                    };

                    bool updated = ar.UploadMarks(studentCourse);

                    if (updated)
                        successCount++;
                    else
                        failCount++;
                }

                _logger.LogInformation("UploadMarks completed. Success: {Success}, Failed: {Fail}", successCount, failCount);
                TempData["Success"] = $"Marks uploaded successfully. Success: {successCount}, Failed: {failCount}";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing marks file");
            TempData["Error"] = "Error processing file: " + ex.Message;
        }

        return RedirectToAction("Dashboard");
    }

    [Authorize(Policy = "ManageStudents")]
    public IActionResult AddStudent()
    {
        _logger.LogInformation("Accessed AddStudent GET");
        return View();
    }

    [Authorize(Policy = "ManageStudents")]
    [HttpPost]
    public async Task<IActionResult> AddStudent(string Name, string RollNumber , int BatchYear, string Department)
    {
        string defaultPassword = "Student@123";
        string email = RollNumber.ToLower() + "@pucit.edu.pk";

        _logger.LogInformation("Adding student: {RollNumber}, {Name}, {Department}", RollNumber, Name, Department);

        Student s = new Student
        {
            Name = Name,
            RollNumber = RollNumber,
            Email = email,
            BatchYear = BatchYear,
            Department = Department
        };
        await ar.AddStudent(s);

        var identityUser = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(identityUser, defaultPassword);
        if (!result.Succeeded)
        {
            _logger.LogError("Failed to create login for student {RollNumber}. Errors: {Errors}", RollNumber, string.Join(", ", result.Errors.Select(e => e.Description)));
            ModelState.AddModelError("", "Failed to create login for student: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
            return View(s);
        }

        await userManager.AddClaimAsync(identityUser, new Claim("StudentType", "Student"));

        _logger.LogInformation("Student added successfully: {RollNumber}", RollNumber);
        TempData["Success"] = $"Student added successfully! Default password: {defaultPassword}";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Policy = "ManageStudents")]
    public IActionResult UpdateStudent()
    {
        _logger.LogInformation("Accessed UpdateStudent GET");
        return View();
    }

    [Authorize(Policy = "ManageStudents")]
    [HttpPost]
    public IActionResult UpdateStudent(string RollNumber, string? NewName, string? NewEmail)
    {
        _logger.LogInformation("UpdateStudent POST called for RollNumber: {RollNumber}", RollNumber);

        if (string.IsNullOrWhiteSpace(RollNumber))
        {
            _logger.LogWarning("UpdateStudent failed. RollNumber empty.");
            TempData["Error"] = "Roll number is required.";
            return View();
        }

        var student = ar.GetStudentByRoll(RollNumber);
        if (student == null)
        {
            _logger.LogError("UpdateStudent failed. Student not found. RollNumber: {RollNumber}", RollNumber);
            TempData["Error"] = "Student not found.";
            return RedirectToAction("Dashboard");
        }

        if (!string.IsNullOrWhiteSpace(NewName))
            student.Name = NewName;

        if (!string.IsNullOrWhiteSpace(NewEmail))
        {
            var identityUser = userManager.FindByEmailAsync(student.Email).Result;
            if (identityUser != null)
            {
                identityUser.Email = NewEmail;
                identityUser.UserName = NewEmail;
                identityUser.NormalizedEmail = NewEmail.ToUpper();
                identityUser.NormalizedUserName = NewEmail.ToUpper();
                var result = userManager.UpdateAsync(identityUser).Result;
                if (!result.Succeeded)
                    _logger.LogError("Failed to update IdentityUser email for RollNumber: {RollNumber}", RollNumber);
            }
            student.Email = NewEmail;
        }

        bool updated = ar.UpdateStudent(student);
        if (updated)
            _logger.LogInformation("Student updated successfully. RollNumber: {RollNumber}", RollNumber);
        else
            _logger.LogError("Failed to update student record. RollNumber: {RollNumber}", RollNumber);

        TempData["Success"] = updated ? "Student updated successfully!" : "Failed to update student record.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Policy = "ManageStudents")]
    public IActionResult DeleteStudent()
    {
        _logger.LogInformation("Accessed DeleteStudent GET");
        return View();
    }

    [Authorize(Policy = "ManageStudents")]
    [HttpPost]
    public async Task<IActionResult> DeleteStudent(string RollNumber)
    {
        _logger.LogInformation("DeleteStudent POST called. RollNumber: {RollNumber}", RollNumber);

        if (string.IsNullOrWhiteSpace(RollNumber))
        {
            _logger.LogWarning("DeleteStudent failed. RollNumber empty.");
            TempData["Error"] = "Roll number is required.";
            return RedirectToAction("Dashboard");
        }

        var student = ar.GetStudentByRoll(RollNumber);
        if (student == null)
        {
            _logger.LogError("DeleteStudent failed. Student not found. RollNumber: {RollNumber}", RollNumber);
            TempData["Error"] = "Student not found.";
            return RedirectToAction("Dashboard");
        }

        var identityUser = await userManager.FindByEmailAsync(student.Email);
        if (identityUser != null)
        {
            var identityResult = await userManager.DeleteAsync(identityUser);
            if (!identityResult.Succeeded)
                _logger.LogError("Failed to delete IdentityUser for RollNumber: {RollNumber}", RollNumber);
        }

        bool deleted = ar.DeleteStudent(RollNumber);
        if (deleted)
            _logger.LogInformation("Student deleted successfully. RollNumber: {RollNumber}", RollNumber);
        else
            _logger.LogError("Failed to delete student record. RollNumber: {RollNumber}", RollNumber);

        TempData["Success"] = deleted ? "Student deleted successfully!" : "Failed to delete student.";
        return RedirectToAction("Dashboard");
    }

    [Authorize(Policy = "ManageStudents")]
    [HttpGet]
    public IActionResult StudentsByDepartment()
    {
        _logger.LogInformation("Fetching student count by department");
        var data = ar.GetStudentCountByDepartment();
        return Json(data);
    }
}
