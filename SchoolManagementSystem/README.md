# School Management System

A comprehensive, full-stack web-based management system for South African primary schools (Grades 1-7). Built with ASP.NET Core 8, Entity Framework Core, and SQLite.

## 🎯 Features

### 1. Authentication & User Roles
- **Admin**: Full system access
- **Teacher**: Access to assigned classes, teams, and students only
- **Parent**: Access to their child's profile only
- Secure login system with Identity
- Role-based authorization throughout

### 2. Student Information System
- Complete student profiles with photos
- Personal information, class, grade
- Parent and emergency contact details
- Medical notes
- Sport participation tracking
- Discipline history
- Attendance history

### 3. Class Management
- Create and manage class groups (e.g., Grade 4B)
- Add/remove students
- Take attendance
- View discipline by class
- Class analytics
- Teacher assignment to classes

### 4. Discipline Management Module
- Add offence records with points system
- Select from predefined offence types
- Add descriptions and evidence photos
- Automatic parent notifications
- Weekly discipline reports
- Class rankings
- Student discipline history
- Visual charts and graphs

### 5. Academic Marks Module
- Enter classwork, homework, test, and exam marks
- Subject-based organization
- Student and parent mark viewing
- Progress charts
- Grade calculations

### 6. Sports Management Module
- **Sports Teams**: Create teams, add players, assign coaches
- **Training Schedules**: Manage practice times and venues
- **Fixtures/Match Management**: 
  - Create matches with opponents
  - Track scores and results
  - Player performance tracking
  - Match reports with photos
- **Sports Day/Inter-house Management**:
  - Event creation
  - Heat lists
  - Winners tracking
  - House points
- **Player Stats Dashboard**: Attendance, performance graphs, match history

### 7. Transport/Bus Management
- Bus creation and management
- Student allocation to buses
- Auto-balance and manual allocation
- Staff allocation (teachers/coaches)
- Event-based transport linking
- Parent consent system
- Print bus lists

### 8. Parent Portal
- View child's discipline records
- View academic marks
- See sports participation
- Approve/decline sports events
- Receive notifications
- View transport allocation
- Attendance summary

### 9. Messaging & Notifications
- In-app notifications
- Discipline alerts
- Absentee reports
- Sports event notices
- Transport reminders
- Structure ready for SMS/WhatsApp integration

### 10. Dashboards
- **Teacher Dashboard**: Student count, class list, recent discipline, marks to capture, upcoming fixtures, attendance graphs
- **Admin Dashboard**: Student analytics, discipline heatmap, offence frequency charts, sports participation stats, bus/transport stats, system users

## 🛠️ Tech Stack

### Backend
- **ASP.NET Core 8** (Razor Pages)
- **Entity Framework Core 8.0**
- **ASP.NET Core Identity** for authentication
- **SQLite** (local development, easily upgradeable to SQL Server)

### Frontend
- **HTML, CSS, JavaScript**
- **Bootstrap 5** for responsive layouts
- **Chart.js** for data visualization
- **Bootstrap Icons** for icons
- Modern, clean UI with sidebar navigation

## 📁 Project Structure

```
SchoolManagementSystem/
├── Areas/
│   └── Identity/
│       └── Pages/
│           └── Account/          # Login, Logout pages
├── Data/
│   └── ApplicationDbContext.cs   # EF Core DbContext
├── Models/                        # All database models
│   ├── ApplicationUser.cs
│   ├── Student.cs
│   ├── Class.cs
│   ├── DisciplineRecord.cs
│   ├── SportsTeam.cs
│   ├── Fixture.cs
│   ├── TransportBus.cs
│   └── ... (20+ models)
├── Pages/
│   ├── Admin/                    # Admin-only pages
│   ├── Teachers/                 # Teacher dashboard
│   ├── Parents/                  # Parent portal
│   ├── Students/                 # Student management
│   ├── Classes/                  # Class management
│   ├── Discipline/               # Discipline module
│   ├── Sports/                   # Sports management
│   ├── Marks/                    # Academic marks
│   └── Transport/                # Bus management
├── wwwroot/
│   ├── css/
│   │   └── site.css             # Custom styling
│   └── js/
│       └── site.js              # Custom JavaScript
└── Program.cs                    # Application configuration
```

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022, VS Code, or Rider

### Installation

1. **Clone or navigate to the project directory**
   ```bash
   cd "School Management System/SchoolManagementSystem"
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run database migrations** (database will be created automatically on first run)
   ```bash
   dotnet ef database update
   ```
   Or simply run the application - the database will be created automatically via `EnsureCreated()`.

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Access the application**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`
   - You'll be redirected to the login page

### Initial Setup

1. **Create Admin User** (via code or database)
   - The system seeds roles (Admin, Teacher, Parent) automatically
   - You'll need to create the first admin user manually or through code

2. **Seed Initial Data**
   - Offence types are seeded automatically
   - Subjects are seeded automatically
   - Create classes, students, and assign teachers through the UI

## 🔐 Security Features

- Role-based access control (RBAC)
- Teachers only see their assigned students
- Parents only see their child's data
- Admin sees all data
- Secure password requirements
- Account lockout after failed attempts
- Authorization checks on all pages

## 📊 Database

- **SQLite** for local development (file: `SchoolManagement.db`)
- **Easy migration to SQL Server**: Just change the connection string in `appsettings.json`
- All models use Entity Framework Core migrations
- Database is created automatically on first run

### Key Tables
- `AspNetUsers` - User accounts (extends Identity)
- `Students` - Student information
- `Classes` - Class groups
- `DisciplineRecords` - Discipline incidents
- `Marks` - Academic marks
- `SportsTeams` - Sports teams
- `Fixtures` - Match fixtures
- `TransportBuses` - Bus information
- `BusAllocations` - Student/staff bus assignments
- `Notifications` - In-app notifications

## 🎨 UI Features

- **Responsive Design**: Works on desktop, tablet, and mobile
- **Sidebar Navigation**: Role-based menu items
- **Modern Dashboard**: Cards, charts, and statistics
- **Search & Filter**: Tables support search and filtering
- **Charts**: Visual data representation with Chart.js
- **Clean Layout**: Professional, modern design

## 📝 Future Enhancements

- Mobile app API endpoints
- SMS/WhatsApp notification integration
- Email notifications
- Advanced reporting and exports
- Document management
- Fee management module
- Library management
- Timetable management

## 🔧 Configuration

### Connection String
Edit `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=SchoolManagement.db"
  }
}
```

For SQL Server:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SchoolManagement;Trusted_Connection=True;"
  }
}
```

### Identity Settings
Password requirements and lockout settings can be modified in `Program.cs`.

## 📄 License

This project is built for educational and commercial use.

## 👥 Support

For issues or questions, please contact the development team.

---

**Built with ❤️ for South African Primary Schools**


