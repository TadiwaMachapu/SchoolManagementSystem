# Quick Setup Guide

## First Time Setup

### 1. Build and Run
```bash
cd SchoolManagementSystem
dotnet restore
dotnet build
dotnet run
```

### 2. Create Admin User

The database will be created automatically on first run. To create your first admin user, you have two options:

#### Option A: Using .NET CLI (Recommended)
Create a simple console app or use the Package Manager Console:

```csharp
// In Package Manager Console or a temporary script
var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

// Create admin user
var adminUser = new ApplicationUser
{
    UserName = "admin@school.com",
    Email = "admin@school.com",
    FirstName = "Admin",
    LastName = "User",
    EmailConfirmed = true
};

var result = await userManager.CreateAsync(adminUser, "Admin@123");
if (result.Succeeded)
{
    await userManager.AddToRoleAsync(adminUser, "Admin");
}
```

#### Option B: Direct Database (SQLite)
1. Install a SQLite browser (e.g., DB Browser for SQLite)
2. Open `SchoolManagement.db`
3. Manually insert a user into `AspNetUsers` table
4. Add role assignment in `AspNetUserRoles` table

### 3. Initial Data

The system automatically seeds:
- **Roles**: Admin, Teacher, Parent
- **Offence Types**: Pre-configured discipline offences
- **Subjects**: Common primary school subjects

### 4. Next Steps

1. **Login** as admin
2. **Create Classes** (Admin → Classes → Create Class)
3. **Create Users** (Admin → Users)
   - Create Teacher accounts
   - Create Parent accounts
4. **Add Students** (Students → Add Student)
   - Link students to parents
   - Assign students to classes
5. **Assign Teachers to Classes** (Classes → Edit → Assign Teachers)

## Default Login (if you create via code)
- **Email**: admin@school.com
- **Password**: Admin@123

⚠️ **Change this password immediately after first login!**

## Database Location
- SQLite database: `SchoolManagement.db` (in project root)
- To switch to SQL Server: Update connection string in `appsettings.json`

## Troubleshooting

### Database not created?
- Ensure the `wwwroot` folder exists
- Check file permissions
- Run `dotnet ef database update` manually

### Can't login?
- Verify user exists in database
- Check user is assigned to a role
- Ensure email is confirmed

### Pages show 404?
- Ensure all pages are in correct folders
- Check authorization attributes match user roles
- Verify routing in `Program.cs`

## Production Deployment

1. Change connection string to SQL Server
2. Update `appsettings.json` with production settings
3. Set up HTTPS certificates
4. Configure email settings for notifications
5. Set up backup strategy for database
6. Review and update security settings


