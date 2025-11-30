using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // DbSets for all entities
    public DbSet<Student> Students { get; set; }
    public DbSet<Class> Classes { get; set; }
    public DbSet<TeacherClass> TeacherClasses { get; set; }
    public DbSet<OffenceType> OffenceTypes { get; set; }
    public DbSet<DisciplineRecord> DisciplineRecords { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Mark> Marks { get; set; }
    public DbSet<SportsTeam> SportsTeams { get; set; }
    public DbSet<SportsPlayer> SportsPlayers { get; set; }
    public DbSet<Fixture> Fixtures { get; set; }
    public DbSet<FixtureAttendance> FixtureAttendances { get; set; }
    public DbSet<PlayerStat> PlayerStats { get; set; }
    public DbSet<TrainingSchedule> TrainingSchedules { get; set; }
    public DbSet<SportsDayEvent> SportsDayEvents { get; set; }
    public DbSet<HeatList> HeatLists { get; set; }
    public DbSet<EventResult> EventResults { get; set; }
    public DbSet<TransportBus> TransportBuses { get; set; }
    public DbSet<BusAllocation> BusAllocations { get; set; }
    public DbSet<Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configure relationships and constraints
        
        // Student relationships
        builder.Entity<Student>()
            .HasOne(s => s.Parent)
            .WithMany(u => u.Students)
            .HasForeignKey(s => s.ParentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<Student>()
            .HasOne(s => s.Class)
            .WithMany(c => c.Students)
            .HasForeignKey(s => s.ClassId)
            .OnDelete(DeleteBehavior.SetNull);

        // TeacherClass relationships
        builder.Entity<TeacherClass>()
            .HasOne(tc => tc.Teacher)
            .WithMany(u => u.TeacherClasses)
            .HasForeignKey(tc => tc.TeacherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TeacherClass>()
            .HasOne(tc => tc.Class)
            .WithMany(c => c.TeacherClasses)
            .HasForeignKey(tc => tc.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        // DisciplineRecord relationships
        builder.Entity<DisciplineRecord>()
            .HasOne(d => d.Student)
            .WithMany(s => s.DisciplineRecords)
            .HasForeignKey(d => d.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<DisciplineRecord>()
            .HasOne(d => d.RecordedBy)
            .WithMany()
            .HasForeignKey(d => d.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Attendance relationships
        builder.Entity<Attendance>()
            .HasOne(a => a.Student)
            .WithMany(s => s.Attendances)
            .HasForeignKey(a => a.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Attendance>()
            .HasOne(a => a.RecordedBy)
            .WithMany()
            .HasForeignKey(a => a.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Mark relationships
        builder.Entity<Mark>()
            .HasOne(m => m.Student)
            .WithMany(s => s.Marks)
            .HasForeignKey(m => m.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Mark>()
            .HasOne(m => m.RecordedBy)
            .WithMany()
            .HasForeignKey(m => m.RecordedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // SportsTeam relationships
        builder.Entity<SportsTeam>()
            .HasOne(st => st.Coach)
            .WithMany(u => u.CoachedTeams)
            .HasForeignKey(st => st.CoachId)
            .OnDelete(DeleteBehavior.SetNull);

        // SportsPlayer relationships
        builder.Entity<SportsPlayer>()
            .HasOne(sp => sp.Student)
            .WithMany(s => s.SportsPlayers)
            .HasForeignKey(sp => sp.StudentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Fixture relationships
        builder.Entity<Fixture>()
            .HasOne(f => f.Team)
            .WithMany(t => t.Fixtures)
            .HasForeignKey(f => f.TeamId)
            .OnDelete(DeleteBehavior.Cascade);

        // BusAllocation relationships
        builder.Entity<BusAllocation>()
            .HasOne(ba => ba.Student)
            .WithMany(s => s.BusAllocations)
            .HasForeignKey(ba => ba.StudentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<BusAllocation>()
            .HasOne(ba => ba.Staff)
            .WithMany()
            .HasForeignKey(ba => ba.StaffUserId)
            .OnDelete(DeleteBehavior.SetNull);

        // Notification relationships
        builder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // Indexes for performance
        builder.Entity<Student>()
            .HasIndex(s => s.StudentNumber)
            .IsUnique();

        builder.Entity<Student>()
            .HasIndex(s => s.ParentId);

        builder.Entity<Attendance>()
            .HasIndex(a => new { a.StudentId, a.Date });

        builder.Entity<DisciplineRecord>()
            .HasIndex(d => d.StudentId);

        builder.Entity<DisciplineRecord>()
            .HasIndex(d => d.RecordedAt);

        // Seed Classes
        SeedClasses(builder);
        
        // Seed Transport Routes
        SeedTransportRoutes(builder);
        
        // Seed Sports Teams (will be seeded after coaches are created)
    }

    private static void SeedClasses(ModelBuilder builder)
    {
        var classes = new List<Class>();
        var classId = 1;
        var currentYear = DateTime.Now.Year;

        // Create 1 class per grade (Grade 1, Grade 2, ..., Grade 7)
        for (int grade = 1; grade <= 7; grade++)
        {
            classes.Add(new Class
            {
                Id = classId++,
                Name = $"Grade {grade}",
                Grade = grade,
                Description = $"Grade {grade} Class",
                AcademicYear = currentYear,
                CreatedAt = DateTime.UtcNow
            });
        }

        builder.Entity<Class>().HasData(classes);
    }

    private static void SeedTransportRoutes(ModelBuilder builder)
    {
        var routes = new List<TransportBus>
        {
            new TransportBus
            {
                Id = 1,
                BusNumber = "BUS001",
                BusName = "North Ridge Pickup Route",
                RouteName = "North Ridge Pickup Route",
                DriverName = "John Mkhize",
                DriverPhone = "0821234567",
                Capacity = 45,
                Stops = "North Ridge Primary, Oak Street, Pine Avenue, Main Road",
                VehicleRegistration = "GP 123-456",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TransportBus
            {
                Id = 2,
                BusNumber = "BUS002",
                BusName = "WestLeaf Drop-Off Route",
                RouteName = "WestLeaf Drop-Off Route",
                DriverName = "Sarah Ndlovu",
                DriverPhone = "0822345678",
                Capacity = 50,
                Stops = "WestLeaf Mall, Elm Street, Maple Drive, School Gate",
                VehicleRegistration = "GP 234-567",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TransportBus
            {
                Id = 3,
                BusNumber = "BUS003",
                BusName = "Sports Day Shuttle – East",
                RouteName = "Sports Day Shuttle – East",
                DriverName = "David Botha",
                DriverPhone = "0823456789",
                Capacity = 40,
                Stops = "East Campus, Sports Complex, Main Field",
                VehicleRegistration = "GP 345-678",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TransportBus
            {
                Id = 4,
                BusNumber = "BUS004",
                BusName = "Sports Day Shuttle – West",
                RouteName = "Sports Day Shuttle – West",
                DriverName = "Thabo Molefe",
                DriverPhone = "0824567890",
                Capacity = 40,
                Stops = "West Campus, Stadium Entrance, Parking Lot",
                VehicleRegistration = "GP 456-789",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new TransportBus
            {
                Id = 5,
                BusNumber = "BUS005",
                BusName = "Central City Morning + Afternoon",
                RouteName = "Central City Morning + Afternoon",
                DriverName = "Maria van der Merwe",
                DriverPhone = "0825678901",
                Capacity = 55,
                Stops = "City Center, Railway Station, Bus Terminal, School",
                VehicleRegistration = "GP 567-890",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        builder.Entity<TransportBus>().HasData(routes);
    }
}


