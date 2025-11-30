using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Data;
using SchoolManagementSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    
    // User settings
    options.User.RequireUniqueEmail = true;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

builder.Services.AddRazorPages();

// Configure authorization policies for roles
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("TeacherOrAdmin", policy => policy.RequireRole("Teacher", "Admin"));
    options.AddPolicy("ParentOnly", policy => policy.RequireRole("Parent"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

// Seed database with roles and initial data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        
        // Apply migrations to ensure database is up to date
        try
        {
            // Check if database exists and has migrations table
            var canConnect = await context.Database.CanConnectAsync();
            if (canConnect)
            {
                // Database exists, try to apply migrations
                await context.Database.MigrateAsync();
            }
            else
            {
                // Database doesn't exist, create it with migrations
                await context.Database.MigrateAsync();
            }
        }
        catch (Exception ex)
        {
            // If migrations fail, delete and recreate
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Migration failed, recreating database...");
            try
            {
                await context.Database.EnsureDeletedAsync();
                await context.Database.MigrateAsync();
            }
            catch (Exception ex2)
            {
                logger.LogError(ex2, "Failed to recreate database with migrations");
                throw;
            }
        }
        
        // Seed roles
        await SeedRolesAsync(roleManager);
        
        // Seed initial data (OffenceTypes, Subjects)
        await SeedInitialDataAsync(context);
        
        // Seed Identity users (Admins, Teachers, Parents)
        await DbSeeder.SeedIdentityUsersAsync(userManager, roleManager, context);
        
        // Seed Students and TeacherClass relationships
        await DbSeeder.SeedStudentsAndRelationshipsAsync(context, userManager);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the database.");
    }
}

app.Run();

// Helper methods for seeding
static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
{
    string[] roles = { "Admin", "Teacher", "Parent" };
    
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

static async Task SeedInitialDataAsync(ApplicationDbContext context)
{
    // Seed OffenceTypes if empty
    if (!context.OffenceTypes.Any())
    {
        var offenceTypes = new List<OffenceType>
        {
            new OffenceType { Id = 1, Name = "Late to class", Points = 5, Severity = "Low", IsActive = true },
            new OffenceType { Id = 2, Name = "Disruptive behavior", Points = 10, Severity = "Medium", IsActive = true },
            new OffenceType { Id = 3, Name = "Incomplete homework", Points = 5, Severity = "Low", IsActive = true },
            new OffenceType { Id = 4, Name = "Bullying", Points = 50, Severity = "Critical", IsActive = true },
            new OffenceType { Id = 5, Name = "Fighting", Points = 30, Severity = "High", IsActive = true },
            new OffenceType { Id = 6, Name = "Disrespect to teacher", Points = 15, Severity = "Medium", IsActive = true },
            new OffenceType { Id = 7, Name = "Vandalism", Points = 25, Severity = "High", IsActive = true },
            new OffenceType { Id = 8, Name = "Cheating", Points = 20, Severity = "High", IsActive = true }
        };
        
        context.OffenceTypes.AddRange(offenceTypes);
    }
    
    // Seed Subjects if empty
    if (!context.Subjects.Any())
    {
        var subjects = new List<Subject>
        {
            new Subject { Id = 1, Name = "Mathematics", Code = "MATH", IsActive = true },
            new Subject { Id = 2, Name = "English", Code = "ENG", IsActive = true },
            new Subject { Id = 3, Name = "Afrikaans", Code = "AFR", IsActive = true },
            new Subject { Id = 4, Name = "Natural Sciences", Code = "NS", IsActive = true },
            new Subject { Id = 5, Name = "Social Sciences", Code = "SS", IsActive = true },
            new Subject { Id = 6, Name = "Life Skills", Code = "LS", IsActive = true },
            new Subject { Id = 7, Name = "Technology", Code = "TECH", IsActive = true },
            new Subject { Id = 8, Name = "Arts and Culture", Code = "AC", IsActive = true }
        };
        
        context.Subjects.AddRange(subjects);
    }
    
    await context.SaveChangesAsync();
}
