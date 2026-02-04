using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SMSApp.Models;

namespace SMSApp.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<CourseInfo> CourseInfo { get; set; }
    public DbSet<StudentCourse> StudentCourse { get; set; }
    public DbSet<Student> Students { get; set; }
}
