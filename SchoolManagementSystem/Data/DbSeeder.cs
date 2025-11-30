using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Data;

public static class DbSeeder
{
    public const string Admin1Id = "admin-1-id";
    public const string Admin2Id = "admin-2-id";
    public const string Admin3Id = "admin-3-id";
    public const string Admin4Id = "admin-4-id";
    
    public static Dictionary<int, string> TeacherIds = new();
    public static Dictionary<int, string> ParentIds = new();
    public static Dictionary<int, string> CoachIds = new();

    public static async Task SeedIdentityUsersAsync(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context)
    {
        if (!await roleManager.RoleExistsAsync("Admin"))
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        if (!await roleManager.RoleExistsAsync("Teacher"))
            await roleManager.CreateAsync(new IdentityRole("Teacher"));
        if (!await roleManager.RoleExistsAsync("Parent"))
            await roleManager.CreateAsync(new IdentityRole("Parent"));

        await SeedAdminAsync(userManager, "admin@school.co.za", "Super", "Admin", Admin1Id, "Password123!");
        await SeedAdminAsync(userManager, "discipline@school.co.za", "Discipline", "Admin", Admin2Id, "Password123!");
        await SeedAdminAsync(userManager, "sports@school.co.za", "Sports", "Admin", Admin3Id, "Password123!");
        await SeedAdminAsync(userManager, "transport@school.co.za", "Transport", "Admin", Admin4Id, "Password123!");

        // Seed 7 Teachers (one per grade)
        var teacherData = new[]
        {
            ("teacher1@school.co.za", "Sarah", "Johnson", "0821111111", 1),
            ("teacher2@school.co.za", "Michael", "Williams", "0822222222", 2),
            ("teacher3@school.co.za", "Emily", "Brown", "0823333333", 3),
            ("teacher4@school.co.za", "David", "Jones", "0824444444", 4),
            ("teacher5@school.co.za", "Jessica", "Davis", "0825555555", 5),
            ("teacher6@school.co.za", "James", "Miller", "0826666666", 6),
            ("teacher7@school.co.za", "Amanda", "Wilson", "0827777777", 7)
        };

        for (int i = 0; i < teacherData.Length; i++)
        {
            var (email, firstName, lastName, phone, grade) = teacherData[i];
            var teacherId = await SeedTeacherAsync(userManager, email, firstName, lastName, phone, grade);
            TeacherIds[grade] = teacherId;
        }

        // Seed 6 Parents
        var parentData = new[]
        {
            ("parent1@school.co.za", "John", "Smith", "0821000001", "123 Main Street, Johannesburg", 1),
            ("parent2@school.co.za", "Jane", "Johnson", "0821000002", "456 Oak Avenue, Cape Town", 2),
            ("parent3@school.co.za", "Robert", "Williams", "0821000003", "789 Pine Road, Durban", 3),
            ("parent4@school.co.za", "Mary", "Brown", "0821000004", "321 Elm Street, Pretoria", 4),
            ("parent5@school.co.za", "William", "Jones", "0821000005", "654 Maple Drive, Port Elizabeth", 5),
            ("parent6@school.co.za", "Elizabeth", "Davis", "0821000006", "987 Cedar Lane, Bloemfontein", 6)
        };

        for (int i = 0; i < parentData.Length; i++)
        {
            var (email, firstName, lastName, phone, address, index) = parentData[i];
            var parentId = await SeedParentAsync(userManager, email, firstName, lastName, phone, address, index);
            ParentIds[index] = parentId;
        }

        // Seed Coaches (6 total - some teachers also act as coaches)
        var coachData = new[]
        {
            ("coach1@school.co.za", "Robert", "Taylor", "0828888888", "Soccer", 1),
            ("coach2@school.co.za", "Lisa", "Anderson", "0829999999", "Netball", 2),
            ("coach3@school.co.za", "Patricia", "Garcia", "0821111112", "Rugby", 3),
            ("coach4@school.co.za", "John", "Mbeki", "0821313131", "Athletics", 4),
            ("coach5@school.co.za", "Sipho", "Dlamini", "0821414141", "Soccer", 5),
            ("coach6@school.co.za", "Nomsa", "Khumalo", "0821515151", "Netball", 6)
        };

        for (int i = 0; i < coachData.Length; i++)
        {
            var (email, firstName, lastName, phone, specialty, index) = coachData[i];
            var coachId = await SeedCoachAsync(userManager, email, firstName, lastName, phone, specialty, index);
            CoachIds[index] = coachId;
        }
    }

    private static async Task<string> SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string userId,
        string password)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null) return existing.Id;

        var user = new ApplicationUser
        {
            Id = userId,
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Admin");
        }
        return user.Id;
    }

    private static async Task<string> SeedTeacherAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string phone,
        int grade)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            TeacherIds[grade] = existing.Id;
            return existing.Id;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phone,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, "Password123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Teacher");
        }
        return user.Id;
    }

    private static async Task<string> SeedParentAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string phone,
        string address,
        int index)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            ParentIds[index] = existing.Id;
            return existing.Id;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phone,
            Address = address,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, "Password123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Parent");
        }
        return user.Id;
    }

    private static async Task<string> SeedCoachAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string firstName,
        string lastName,
        string phone,
        string specialty,
        int index)
    {
        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
        {
            CoachIds[index] = existing.Id;
            return existing.Id;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = phone,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, "Password123!");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "Teacher");
        }
        return user.Id;
    }

    public static async Task SeedStudentsAndRelationshipsAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        await Task.Delay(100);

        var allParents = await userManager.GetUsersInRoleAsync("Parent");
        var parentList = allParents.OrderBy(p => p.Email).ToList();

        var allTeachers = await userManager.GetUsersInRoleAsync("Teacher");
        var teacherList = allTeachers.OrderBy(t => t.Email).ToList();

        var classes = await context.Classes.OrderBy(c => c.Grade).ToListAsync();

        var students = new List<Student>();
        var studentId = 1;
        var random = new Random(42);

        // Student first names
        var firstNames = new[]
        {
            "Emma", "Liam", "Olivia", "Noah", "Ava", "Ethan", "Sophia", "Mason", "Isabella", "James",
            "Mia", "Benjamin", "Charlotte", "Lucas", "Amelia", "Henry", "Harper", "Alexander", "Evelyn", "Michael",
            "Abigail", "Daniel", "Emily", "Matthew", "Elizabeth", "Aiden", "Sofia", "Joseph", "Avery", "David",
            "Ella", "Jackson", "Madison", "Logan", "Scarlett", "Samuel", "Victoria", "Oliver", "Aria", "Sebastian",
            "Grace", "Carter", "Chloe", "Wyatt", "Penelope", "Owen", "Riley", "Jack", "Layla", "Luke",
            "Zoey", "John", "Nora", "Dylan", "Lily", "Grayson", "Addison", "Levi", "Eleanor", "Isaac",
            "Natalie", "Gabriel", "Luna", "Julian", "Hannah", "Mateo", "Lillian", "Anthony", "Aubrey", "Jaxon"
        };

        var lastNames = new[]
        {
            "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
            "Hernandez", "Lopez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Lee",
            "Thompson", "White", "Harris", "Sanchez", "Clark", "Ramirez", "Lewis", "Robinson", "Walker", "Young",
            "Allen", "King", "Wright", "Scott", "Torres", "Nguyen", "Hill", "Flores", "Green", "Adams",
            "Nelson", "Baker", "Hall", "Rivera", "Campbell", "Mitchell", "Carter", "Roberts", "Gomez", "Phillips",
            "Evans", "Turner", "Diaz", "Parker", "Cruz", "Edwards", "Collins", "Reyes", "Stewart", "Morris",
            "Morales", "Murphy", "Cook", "Rogers", "Gutierrez", "Ortiz", "Morgan", "Cooper", "Peterson", "Bailey"
        };

        // Create 70 students (10 per grade)
        var nameIndex = 0;
        for (int grade = 1; grade <= 7; grade++)
        {
            var classItem = classes.FirstOrDefault(c => c.Grade == grade);
            if (classItem == null) continue;

            for (int i = 0; i < 10; i++)
            {
                var firstName = firstNames[nameIndex % firstNames.Length];
                var lastName = lastNames[nameIndex % lastNames.Length];
                var gender = random.Next(2) == 0 ? "Male" : "Female";
                var birthYear = 2024 - grade - 6;
                var birthMonth = random.Next(1, 13);
                var birthDay = random.Next(1, 29);
                var dateOfBirth = new DateTime(birthYear, birthMonth, birthDay);

                students.Add(new Student
                {
                    Id = studentId++,
                    StudentNumber = $"STU{studentId - 1:D4}",
                    FirstName = firstName,
                    LastName = lastName,
                    DateOfBirth = dateOfBirth,
                    Gender = gender,
                    Grade = grade,
                    ClassId = classItem.Id,
                    EmergencyContactName = "Emergency Contact",
                    EmergencyContactPhone = "0123456789",
                    MedicalNotes = random.Next(10) < 2 ? "No known allergies" : null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
                nameIndex++;
            }
        }

        // Assign students to parents (distributed across grades)
        // Parent 1: 1 child (Grade 1)
        // Parent 2: 2 children (Grades 2, 4)
        // Parent 3: 3 children (Grades 3, 5, 7)
        // Parent 4: 4 children (Grades 1, 2, 6, 7)
        // Parent 5: 5 children (Grades 1, 3, 4, 5, 6)
        // Parent 6: 3 children (Grades 2, 4, 7)
        
        var parentAssignments = new[]
        {
            (1, 1),   // Parent 1 -> Student 1 (Grade 1)
            (2, 11),  // Parent 2 -> Student 11 (Grade 2)
            (2, 31),  // Parent 2 -> Student 31 (Grade 4)
            (3, 21),  // Parent 3 -> Student 21 (Grade 3)
            (3, 41),  // Parent 3 -> Student 41 (Grade 5)
            (3, 61),  // Parent 3 -> Student 61 (Grade 7)
            (4, 2),   // Parent 4 -> Student 2 (Grade 1)
            (4, 12),  // Parent 4 -> Student 12 (Grade 2)
            (4, 52),  // Parent 4 -> Student 52 (Grade 6)
            (4, 62),  // Parent 4 -> Student 62 (Grade 7)
            (5, 3),   // Parent 5 -> Student 3 (Grade 1)
            (5, 22),  // Parent 5 -> Student 22 (Grade 3)
            (5, 32),  // Parent 5 -> Student 32 (Grade 4)
            (5, 42),  // Parent 5 -> Student 42 (Grade 5)
            (5, 53),  // Parent 5 -> Student 53 (Grade 6)
            (6, 13),  // Parent 6 -> Student 13 (Grade 2)
            (6, 33),  // Parent 6 -> Student 33 (Grade 4)
            (6, 63)   // Parent 6 -> Student 63 (Grade 7)
        };

        foreach (var (parentIndex, studentIndex) in parentAssignments)
        {
            if (parentIndex <= parentList.Count && studentIndex <= students.Count)
            {
                var parent = parentList[parentIndex - 1];
                var student = students[studentIndex - 1];
                student.ParentId = parent.Id;
                student.EmergencyContactName = $"{parent.FirstName} {parent.LastName}";
                student.EmergencyContactPhone = parent.PhoneNumber ?? "0123456789";
            }
        }

        // Assign remaining students to parents (round-robin to distribute evenly)
        var unassignedStudents = students.Where(s => s.ParentId == null).ToList();
        var parentIndexCounter = 1;
        foreach (var student in unassignedStudents)
        {
            var parent = parentList[(parentIndexCounter - 1) % parentList.Count];
            student.ParentId = parent.Id;
            student.EmergencyContactName = $"{parent.FirstName} {parent.LastName}";
            student.EmergencyContactPhone = parent.PhoneNumber ?? "0123456789";
            parentIndexCounter++;
        }

        if (!await context.Students.AnyAsync())
        {
            context.Students.AddRange(students);
            await context.SaveChangesAsync();
        }

        // Assign teachers to classes (one teacher per grade)
        if (!await context.TeacherClasses.AnyAsync())
        {
            var teacherClassRelations = new List<TeacherClass>();
            var tcId = 1;

            for (int grade = 1; grade <= 7; grade++)
            {
                var classItem = classes.FirstOrDefault(c => c.Grade == grade);
                if (classItem != null && TeacherIds.ContainsKey(grade))
                {
                    teacherClassRelations.Add(new TeacherClass
                    {
                        Id = tcId++,
                        TeacherId = TeacherIds[grade],
                        ClassId = classItem.Id,
                        Subject = "Class Teacher",
                        AssignedAt = DateTime.UtcNow
                    });
                }
            }

            context.TeacherClasses.AddRange(teacherClassRelations);
            await context.SaveChangesAsync();
        }

        await SeedSportsTeamsAsync(context, userManager);
        await SeedDisciplineRecordsAsync(context, userManager);
        await SeedMarksAsync(context, userManager);
        await SeedSportsPlayersAsync(context);
        await SeedBusAllocationsAsync(context, userManager);
    }

    private static async Task SeedSportsTeamsAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.SportsTeams.AnyAsync()) return;

        var coaches = new List<string>();
        if (CoachIds.ContainsKey(1)) coaches.Add(CoachIds[1]);
        if (CoachIds.ContainsKey(2)) coaches.Add(CoachIds[2]);
        if (CoachIds.ContainsKey(3)) coaches.Add(CoachIds[3]);
        if (CoachIds.ContainsKey(4)) coaches.Add(CoachIds[4]);
        if (CoachIds.ContainsKey(5)) coaches.Add(CoachIds[5]);
        if (CoachIds.ContainsKey(6)) coaches.Add(CoachIds[6]);

        var teams = new List<SportsTeam>();
        var teamId = 1;

        for (int grade = 1; grade <= 7; grade++)
        {
            var ageGroup = grade <= 3 ? $"U/{grade + 6}" : grade <= 5 ? $"U/{grade + 6}" : $"U/{grade + 6}";
            
            teams.Add(new SportsTeam 
            { 
                Id = teamId++, 
                Name = $"Grade {grade} Boys Soccer", 
                Sport = "Soccer", 
                AgeGroup = ageGroup, 
                GradeLevel = grade, 
                CoachId = coaches.Count > 0 ? coaches[0] : null, 
                IsActive = true, 
                CreatedAt = DateTime.UtcNow 
            });
            
            teams.Add(new SportsTeam 
            { 
                Id = teamId++, 
                Name = $"Grade {grade} Girls Soccer", 
                Sport = "Soccer", 
                AgeGroup = ageGroup, 
                GradeLevel = grade, 
                CoachId = coaches.Count > 4 ? coaches[4] : (coaches.Count > 0 ? coaches[0] : null), 
                IsActive = true, 
                CreatedAt = DateTime.UtcNow 
            });
            
            teams.Add(new SportsTeam 
            { 
                Id = teamId++, 
                Name = $"Grade {grade} Netball", 
                Sport = "Netball", 
                AgeGroup = ageGroup, 
                GradeLevel = grade, 
                CoachId = coaches.Count > 1 ? coaches[1] : null, 
                IsActive = true, 
                CreatedAt = DateTime.UtcNow 
            });
            
            if (grade >= 5)
            {
                teams.Add(new SportsTeam 
                { 
                    Id = teamId++, 
                    Name = $"Grade {grade} Boys Rugby", 
                    Sport = "Rugby", 
                    AgeGroup = ageGroup, 
                    GradeLevel = grade, 
                    CoachId = coaches.Count > 2 ? coaches[2] : null, 
                    IsActive = true, 
                    CreatedAt = DateTime.UtcNow 
                });
            }
            
            teams.Add(new SportsTeam 
            { 
                Id = teamId++, 
                Name = $"Grade {grade} Mixed Athletics", 
                Sport = "Athletics", 
                AgeGroup = ageGroup, 
                GradeLevel = grade, 
                CoachId = coaches.Count > 3 ? coaches[3] : null, 
                IsActive = true, 
                CreatedAt = DateTime.UtcNow 
            });
        }

        context.SportsTeams.AddRange(teams);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSportsPlayersAsync(ApplicationDbContext context)
    {
        if (await context.SportsPlayers.AnyAsync()) return;

        var students = await context.Students
            .Where(s => s.IsActive)
            .ToListAsync();

        var teams = await context.SportsTeams
            .Where(t => t.IsActive)
            .ToListAsync();

        var players = new List<SportsPlayer>();
        var playerId = 1;
        var random = new Random(42);
        var positions = new Dictionary<string, string[]>
        {
            { "Soccer", new[] { "Goalkeeper", "Defender", "Midfielder", "Forward" } },
            { "Netball", new[] { "Goal Shooter", "Goal Attack", "Wing Attack", "Centre", "Wing Defence", "Goal Defence", "Goal Keeper" } },
            { "Rugby", new[] { "Prop", "Hooker", "Lock", "Flanker", "Scrum-half", "Fly-half", "Centre", "Wing", "Fullback" } },
            { "Athletics", new[] { "Sprinter", "Long Distance", "Field Events", "Track Events" } }
        };

        foreach (var student in students)
        {
            var grade = student.Grade;
            var gradeTeams = teams.Where(t => t.GradeLevel == grade).ToList();
            if (!gradeTeams.Any()) continue;

            var gender = student.Gender?.ToLower() ?? "male";
            var eligibleTeams = gradeTeams.Where(t => 
                (t.Sport == "Soccer" && ((gender == "male" && t.Name.Contains("Boys")) || (gender == "female" && t.Name.Contains("Girls")))) ||
                (t.Sport == "Netball" && gender == "female") ||
                (t.Sport == "Rugby" && gender == "male" && t.Name.Contains("Boys")) ||
                (t.Sport == "Athletics")
            ).ToList();

            if (!eligibleTeams.Any()) continue;

            var teamsToJoin = eligibleTeams.OrderBy(x => random.Next()).Take(random.Next(1, 3)).ToList();

            foreach (var team in teamsToJoin)
            {
                var teamPositions = positions.ContainsKey(team.Sport) ? positions[team.Sport] : new[] { "Player" };
                var position = teamPositions[random.Next(teamPositions.Length)];

                players.Add(new SportsPlayer
                {
                    Id = playerId++,
                    StudentId = student.Id,
                    TeamId = team.Id,
                    Position = position,
                    Status = random.Next(10) < 8 ? "Active" : (random.Next(2) == 0 ? "Injured" : "Suspended"),
                    JoinedAt = DateTime.UtcNow.AddDays(-random.Next(1, 180))
                });
            }
        }

        context.SportsPlayers.AddRange(players);
        await context.SaveChangesAsync();
    }

    private static async Task SeedBusAllocationsAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.BusAllocations.AnyAsync()) return;

        var students = await context.Students
            .Where(s => s.IsActive)
            .ToListAsync();

        var buses = await context.TransportBuses
            .Where(b => b.IsActive)
            .ToListAsync();

        if (!buses.Any() || !students.Any()) return;

        var allocations = new List<BusAllocation>();
        var allocationId = 1;
        var random = new Random(42);
        var consentStatuses = new[] { "Pending", "Approved", "Approved", "Approved" };

        foreach (var student in students)
        {
            var bus = buses[random.Next(buses.Count)];
            var daysAgo = random.Next(1, 30);
            var allocationDate = DateTime.UtcNow.AddDays(-daysAgo);
            var consentStatus = consentStatuses[random.Next(consentStatuses.Length)];

            allocations.Add(new BusAllocation
            {
                Id = allocationId++,
                BusId = bus.Id,
                StudentId = student.Id,
                AllocationDate = allocationDate,
                Status = "Approved",
                ParentConsentStatus = consentStatus,
                ParentConsentDate = consentStatus == "Approved" ? allocationDate.AddDays(random.Next(1, 3)) : null,
                CreatedAt = allocationDate
            });
        }

        var allTeachers = await userManager.GetUsersInRoleAsync("Teacher");
        var teacherList = allTeachers.ToList();
        var staffAllocations = 0;

        foreach (var bus in buses)
        {
            var teachersForBus = teacherList.OrderBy(x => random.Next()).Take(random.Next(1, 3)).ToList();
            foreach (var teacher in teachersForBus)
            {
                allocations.Add(new BusAllocation
                {
                    Id = allocationId++,
                    BusId = bus.Id,
                    StaffUserId = teacher.Id,
                    AllocationDate = DateTime.UtcNow.AddDays(-random.Next(1, 30)),
                    Status = "Approved",
                    CreatedAt = DateTime.UtcNow
                });
                staffAllocations++;
            }
        }

        context.BusAllocations.AddRange(allocations);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDisciplineRecordsAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.DisciplineRecords.AnyAsync()) return;

        var students = await context.Students
            .Include(s => s.Class)
            .Where(s => s.IsActive)
            .ToListAsync();

        var offenceTypes = await context.OffenceTypes.ToListAsync();
        if (!offenceTypes.Any()) return;

        var allTeachers = await userManager.GetUsersInRoleAsync("Teacher");
        var teachersByGrade = allTeachers
            .Where(t => TeacherIds.ContainsValue(t.Id))
            .ToDictionary(t => TeacherIds.FirstOrDefault(kvp => kvp.Value == t.Id).Key, t => t.Id);

        var disciplineRecords = new List<DisciplineRecord>();
        var recordId = 1;
        var random = new Random(42);
        var descriptions = new[]
        {
            "Student arrived late to class without valid reason",
            "Failed to complete assigned homework",
            "Disruptive behavior during lesson",
            "Talking out of turn repeatedly",
            "Not following classroom rules",
            "Inappropriate language used",
            "Not prepared for class",
            "Distracting other students",
            "Refused to follow instructions",
            "Left classroom without permission"
        };

        var statuses = new[] { "Active", "Resolved", "Active" };

        foreach (var student in students)
        {
            if (!student.ClassId.HasValue) continue;

            var grade = student.Grade;
            if (!teachersByGrade.ContainsKey(grade)) continue;

            var teacherId = teachersByGrade[grade];
            var recordCount = random.Next(1, 6);

            for (int i = 0; i < recordCount; i++)
            {
                var offenceType = offenceTypes[random.Next(offenceTypes.Count)];
                var daysAgo = random.Next(1, 90);
                var recordedAt = DateTime.UtcNow.AddDays(-daysAgo);
                var incidentDate = recordedAt.AddHours(-random.Next(1, 5));

                disciplineRecords.Add(new DisciplineRecord
                {
                    Id = recordId++,
                    StudentId = student.Id,
                    OffenceTypeId = offenceType.Id,
                    RecordedByUserId = teacherId,
                    Points = offenceType.Points,
                    Description = descriptions[random.Next(descriptions.Length)],
                    RecordedAt = recordedAt,
                    IncidentDate = incidentDate,
                    Status = statuses[random.Next(statuses.Length)]
                });
            }
        }

        context.DisciplineRecords.AddRange(disciplineRecords);
        await context.SaveChangesAsync();
    }

    private static async Task SeedMarksAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.Marks.AnyAsync()) return;

        var students = await context.Students
            .Include(s => s.Class)
            .Where(s => s.IsActive)
            .ToListAsync();

        var subjects = await context.Subjects.ToListAsync();
        if (!subjects.Any()) return;

        var allTeachers = await userManager.GetUsersInRoleAsync("Teacher");
        var teachersByGrade = allTeachers
            .Where(t => TeacherIds.ContainsValue(t.Id))
            .ToDictionary(t => TeacherIds.FirstOrDefault(kvp => kvp.Value == t.Id).Key, t => t.Id);

        var marks = new List<Mark>();
        var markId = 1;
        var random = new Random(42);

        var subjectMap = new Dictionary<int, List<string>>
        {
            { 1, new List<string> { "English", "Mathematics", "Life Skills" } },
            { 2, new List<string> { "English", "Mathematics", "Life Skills" } },
            { 3, new List<string> { "English", "Mathematics", "Natural Sciences", "Social Sciences" } },
            { 4, new List<string> { "English", "Mathematics", "Natural Sciences", "Social Sciences" } },
            { 5, new List<string> { "English", "Mathematics", "Natural Sciences", "Social Sciences", "Technology" } },
            { 6, new List<string> { "English", "Mathematics", "Natural Sciences", "Social Sciences", "Technology" } },
            { 7, new List<string> { "English", "Mathematics", "Natural Sciences", "Social Sciences", "Technology" } }
        };

        var comments = new[]
        {
            "Good effort shown",
            "Needs improvement",
            "Excellent work",
            "Well done",
            "Keep practicing",
            "Good progress",
            "Needs more attention",
            "Outstanding performance",
            "Satisfactory work",
            "Could do better"
        };

        foreach (var student in students)
        {
            if (!student.ClassId.HasValue) continue;

            var grade = student.Grade;
            if (!teachersByGrade.ContainsKey(grade) || !subjectMap.ContainsKey(grade)) continue;

            var teacherId = teachersByGrade[grade];
            var gradeSubjects = subjectMap[grade];

            foreach (var subjectName in gradeSubjects)
            {
                Subject? subject = null;
                if (subjectName == "English")
                    subject = subjects.FirstOrDefault(s => s.Name == "English");
                else if (subjectName == "Mathematics")
                    subject = subjects.FirstOrDefault(s => s.Name == "Mathematics");
                else if (subjectName == "Natural Sciences")
                    subject = subjects.FirstOrDefault(s => s.Name == "Natural Sciences");
                else if (subjectName == "Social Sciences")
                    subject = subjects.FirstOrDefault(s => s.Name == "Social Sciences");
                else if (subjectName == "Life Skills")
                    subject = subjects.FirstOrDefault(s => s.Name == "Life Skills");
                else if (subjectName == "Technology")
                    subject = subjects.FirstOrDefault(s => s.Name == "Technology");
                
                if (subject == null) continue;

                for (int i = 0; i < 3; i++)
                {
                    var assessmentType = random.Next(2) == 0 ? "Schoolwork" : "Homework";
                    var score = random.Next(50, 101);
                    var daysAgo = random.Next(1, 60);
                    var assessmentDate = DateTime.UtcNow.AddDays(-daysAgo);

                    marks.Add(new Mark
                    {
                        Id = markId++,
                        StudentId = student.Id,
                        SubjectId = subject.Id,
                        AssessmentType = assessmentType,
                        Score = score,
                        MaxScore = 100,
                        AssessmentDate = assessmentDate,
                        Comments = comments[random.Next(comments.Length)],
                        RecordedByUserId = teacherId,
                        RecordedAt = assessmentDate.AddHours(-random.Next(1, 3))
                    });
                }

                for (int i = 0; i < 2; i++)
                {
                    var score = random.Next(45, 101);
                    var daysAgo = random.Next(1, 90);
                    var assessmentDate = DateTime.UtcNow.AddDays(-daysAgo);

                    marks.Add(new Mark
                    {
                        Id = markId++,
                        StudentId = student.Id,
                        SubjectId = subject.Id,
                        AssessmentType = "Test",
                        Score = score,
                        MaxScore = 100,
                        AssessmentDate = assessmentDate,
                        Comments = comments[random.Next(comments.Length)],
                        RecordedByUserId = teacherId,
                        RecordedAt = assessmentDate.AddHours(-random.Next(1, 3))
                    });
                }
            }
        }

        context.Marks.AddRange(marks);
        await context.SaveChangesAsync();
    }
}
