# Seed Data Documentation

## Overview

The system now includes comprehensive seed data for testing and development. All seed data is automatically created when the application first runs.

## 📊 Seeded Data Summary

### 1. Classes (14 total)
- **Grade 1A** and **Grade 1B**
- **Grade 2A** and **Grade 2B**
- **Grade 3A** and **Grade 3B**
- **Grade 4A** and **Grade 4B**
- **Grade 5A** and **Grade 5B**
- **Grade 6A** and **Grade 6B**
- **Grade 7A** and **Grade 7B**

### 2. Students (70 total)
- **10 students per grade** (Grades 1-7)
- **5 students per class** (distributed across 2 classes per grade)
- Each student has:
  - Unique Student Number (STU0001 to STU0070)
  - First Name and Last Name
  - Date of Birth (age-appropriate for grade)
  - Gender (Male/Female)
  - Assigned to a class
  - Linked to a parent
  - Emergency contact information

### 3. Parents (40 total)
- Each parent has:
  - First Name and Last Name
  - Email (parent1@school.com to parent40@school.com)
  - Phone Number
  - Password: `Parent@123`
- **Parent-Student Distribution**:
  - Some parents have 1 child
  - Some parents have 2 children
  - A few have 3 children
  - All 70 students are linked to parents

### 4. Teachers (10 total)

#### Class Teachers (7):
1. **Sarah Johnson** (teacher1@school.com) - Grade 1
2. **Michael Williams** (teacher2@school.com) - Grade 2
3. **Emily Brown** (teacher3@school.com) - Grade 3
4. **David Jones** (teacher4@school.com) - Grade 4
5. **Jessica Davis** (teacher5@school.com) - Grade 5
6. **James Miller** (teacher6@school.com) - Grade 6
7. **Amanda Wilson** (teacher7@school.com) - Grade 7

#### Sports Coaches (3):
8. **Robert Taylor** (coach1@school.com) - Soccer Coach
9. **Lisa Anderson** (coach2@school.com) - Netball Coach
10. **Thomas Martinez** (coach3@school.com) - Athletics Coach

**Password for all teachers**: `Teacher@123`

### 5. Admins (4 total)

1. **Super Admin**
   - Email: `admin@school.com`
   - Name: Super Admin
   - Password: `Admin@123`
   - Role: Admin

2. **Discipline Admin**
   - Email: `discipline@school.com`
   - Name: Discipline Admin
   - Password: `Admin@123`
   - Role: Admin

3. **Sports Admin**
   - Email: `sports@school.com`
   - Name: Sports Admin
   - Password: `Admin@123`
   - Role: Admin

4. **Transport Admin**
   - Email: `transport@school.com`
   - Name: Transport Admin
   - Password: `Admin@123`
   - Role: Admin

### 6. Additional Seed Data

- **Offence Types**: 8 pre-configured discipline offences
- **Subjects**: 8 subjects (Mathematics, English, Afrikaans, etc.)

## 🔐 Login Credentials

### Admin Accounts
- `admin@school.com` / `Admin@123`
- `discipline@school.com` / `Admin@123`
- `sports@school.com` / `Admin@123`
- `transport@school.com` / `Admin@123`

### Teacher Accounts
- `teacher1@school.com` to `teacher7@school.com` / `Teacher@123`
- `coach1@school.com` to `coach3@school.com` / `Teacher@123`

### Parent Accounts
- `parent1@school.com` to `parent40@school.com` / `Parent@123`

## 🚀 How It Works

1. **On First Run**: The application automatically:
   - Creates the database
   - Seeds all classes (via EF Core migrations)
   - Creates all Identity users (Admins, Teachers, Parents)
   - Creates all students
   - Links students to parents and classes
   - Assigns teachers to their classes

2. **Subsequent Runs**: The seeding is idempotent - it checks if data exists before creating, so it's safe to run multiple times.

## 📝 Notes

- All student numbers are unique (STU0001 to STU0070)
- All email addresses are unique
- Parent-student relationships are properly linked
- Teacher-class assignments are configured
- The seed data uses a fixed random seed (42) for consistency

## 🔄 Resetting Seed Data

To reset all seed data:

1. Delete the `SchoolManagement.db` file
2. Run the application again
3. All seed data will be recreated automatically

## ⚠️ Important

- **Change passwords** after first login for security
- Seed data is designed for **development and testing** only
- In production, create users through the admin interface
- The seeding process is idempotent and safe to run multiple times

---

**Last Updated**: Seed data implementation complete with 70 students, 40 parents, 10 teachers, and 4 admins.

