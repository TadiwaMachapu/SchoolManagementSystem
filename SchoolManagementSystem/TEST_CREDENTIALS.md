# Test Credentials

The system automatically creates test users when running in **Development mode**. Use these credentials to test the system:

## 🔐 Login Credentials

### Admin Account
- **Email**: `admin@school.com`
- **Password**: `Admin@123`
- **Role**: Admin (Full access to all features)

### Teacher Account
- **Email**: `teacher@school.com`
- **Password**: `Teacher@123`
- **Role**: Teacher (Access to assigned classes and students)

### Parent Account
- **Email**: `parent@school.com`
- **Password**: `Parent@123`
- **Role**: Parent (Access to child's information only)

## 📊 Test Data

The system automatically creates:

1. **Test Class**: Grade 4A
   - Assigned to the teacher account

2. **Test Student**: Tom Student (STU001)
   - Grade 4
   - Assigned to Grade 4A class
   - Linked to parent account
   - Has sample discipline record
   - Has sample attendance record
   - Has sample mark

3. **Pre-seeded Data**:
   - 8 Offence Types (Late to class, Disruptive behavior, etc.)
   - 8 Subjects (Mathematics, English, Afrikaans, etc.)

## 🚀 Quick Start

1. **Run the application**:
   ```bash
   dotnet run
   ```

2. **Login as Admin**:
   - Go to `https://localhost:5001` or `http://localhost:5000`
   - Login with `admin@school.com` / `Admin@123`
   - You'll see the Admin Dashboard

3. **Test Teacher Access**:
   - Logout and login with `teacher@school.com` / `Teacher@123`
   - You'll see the Teacher Dashboard
   - You can view the test student and class

4. **Test Parent Access**:
   - Logout and login with `parent@school.com` / `Parent@123`
   - You'll see the Parent Dashboard
   - You can view your child's information, discipline, marks, etc.

## ⚠️ Important Notes

- These credentials are **only created in Development mode**
- In Production, you'll need to create users manually
- **Change passwords** after first login for security
- The test data is created automatically on first run
- If users already exist, they won't be recreated (prevents duplicates)

## 🔄 Reset Test Data

To reset the test data:

1. Delete the `SchoolManagement.db` file
2. Run the application again
3. Test users and data will be recreated

## 📝 Additional Test Users

You can create additional test users through the Admin panel:
1. Login as Admin
2. Go to Admin → Users
3. Create new users and assign roles

---

**Happy Testing! 🎉**


