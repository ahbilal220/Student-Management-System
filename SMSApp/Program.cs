using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SMSApp.Data;
using SMSApp.Models.Interfaces;
using SMSApp.Models.Repositories;
using SMSApp.Models.Services;
using Serilog;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Security.Claims;
using SMSApp.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IAdminRepo, AdminRepository>();
builder.Services.AddScoped<IStudentRepo, StudentRepository>();
builder.Services.AddTransient<IEmailSender, NullEmailSender>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => 
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageStudents", policy =>
        policy.RequireClaim("Permission", "ManageStudents"));

    options.AddPolicy("AssignCourses", policy =>
        policy.RequireClaim("Permission", "AssignCourses"));

    options.AddPolicy("UploadMarks", policy =>
        policy.RequireClaim("Permission", "UploadMarks"));

    options.AddPolicy("ViewStudentDashboard", policy =>
        policy.RequireClaim("Permission", "ViewStudentDashboard"));
    options.AddPolicy("ViewDashboard", policy =>
        policy.RequireClaim("StudentType", "Student"));
});

builder.Services.AddSignalR();


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Error()                  
    .WriteTo.File(
        path: "Logs/errors-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 14,     
        shared: true)
    .CreateLogger();

builder.Host.UseSerilog();

var app = builder.Build();

app.MapHub<EnrolledCoursesHub>("/courseHub");

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Student", "Admin" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
    string adminEmail = "admin@sms.com";
    string adminPassword = "Admin@123";

    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(admin, adminPassword);
        if (!result.Succeeded)
        {
            throw new Exception("Failed to create admin user: " +
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }
    var adminClaims = new List<Claim>
    {
        new Claim("Permission", "ManageStudents"),
        new Claim("Permission", "AssignCourses"),
        new Claim("Permission", "UploadMarks"),
        new Claim("Permission", "FullAccess")
    };

    foreach (var claim in adminClaims)
    {
        if (!(await userManager.GetClaimsAsync(admin)).Any(c => c.Type == claim.Type && c.Value == claim.Value))
        {
            await userManager.AddClaimAsync(admin, claim);
        }
    }

}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseMiddleware<ExceptionMiddleware>();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
