-- Quick Data Insertion Script for RtcWebApi Database
-- Run this in SQL Server Management Studio or Azure Data Studio

USE RtcWebApiDevDb;
GO

-- Clear existing data (optional - uncomment if you want to start fresh)
-- DELETE FROM CourseStudent;
-- DELETE FROM ExaminationResults;
-- DELETE FROM Attendances;
-- DELETE FROM Announcements;
-- DELETE FROM Examinations;
-- DELETE FROM Courses;
-- DELETE FROM Students;
-- DELETE FROM Instructors;
-- DELETE FROM Departments;

-- 1. Insert Departments
INSERT INTO Departments (Name, Description, CreatedAt, UpdatedAt) VALUES
('Computer Science', 'Department of Computer Science and Information Technology', GETDATE(), GETDATE()),
('Engineering', 'Department of Electrical and Mechanical Engineering', GETDATE(), GETDATE()),
('Business Administration', 'Department of Business and Management Studies', GETDATE(), GETDATE()),
('Arts and Humanities', 'Department of Arts, Literature and Cultural Studies', GETDATE(), GETDATE()),
('Mathematics', 'Department of Mathematics and Statistics', GETDATE(), GETDATE());

-- 2. Insert Instructors
INSERT INTO Instructors (Name, Email, DepartmentId, CreatedAt) VALUES
('Dr. Sarah Johnson', 'sarah.johnson@university.edu', 1, GETDATE()),
('Prof. Michael Chen', 'michael.chen@university.edu', 1, GETDATE()),
('Dr. Emily Rodriguez', 'emily.rodriguez@university.edu', 2, GETDATE()),
('Prof. David Thompson', 'david.thompson@university.edu', 2, GETDATE()),
('Dr. Lisa Wang', 'lisa.wang@university.edu', 3, GETDATE()),
('Prof. James Wilson', 'james.wilson@university.edu', 4, GETDATE()),
('Dr. Maria Garcia', 'maria.garcia@university.edu', 5, GETDATE());

-- 3. Insert Students
INSERT INTO Students (Name, Email, IdCard, DepartmentId, CreatedAt) VALUES
('Alex Smith', 'alex.smith@student.edu', 'CS2024001', 1, GETDATE()),
('Jordan Lee', 'jordan.lee@student.edu', 'CS2024002', 1, GETDATE()),
('Taylor Brown', 'taylor.brown@student.edu', 'CS2024003', 1, GETDATE()),
('Casey Davis', 'casey.davis@student.edu', 'EN2024001', 2, GETDATE()),
('Morgan Wilson', 'morgan.wilson@student.edu', 'EN2024002', 2, GETDATE()),
('Riley Johnson', 'riley.johnson@student.edu', 'BA2024001', 3, GETDATE()),
('Quinn Miller', 'quinn.miller@student.edu', 'BA2024002', 3, GETDATE()),
('Avery Taylor', 'avery.taylor@student.edu', 'AH2024001', 4, GETDATE()),
('Blake Anderson', 'blake.anderson@student.edu', 'MA2024001', 5, GETDATE()),
('Cameron Martinez', 'cameron.martinez@student.edu', 'CS2024004', 1, GETDATE());

-- 4. Insert Courses (with IsActive column)
INSERT INTO Courses (Name, Description, InstructorId, CreatedAt, UpdatedAt, IsActive) VALUES
('Introduction to Programming', 'Fundamental concepts of programming using Python', 1, GETDATE(), GETDATE(), 1),
('Data Structures and Algorithms', 'Advanced programming concepts and algorithm design', 1, GETDATE(), GETDATE(), 1),
('Database Management Systems', 'SQL, database design, and data modeling', 2, GETDATE(), GETDATE(), 1),
('Web Development', 'HTML, CSS, JavaScript and modern web frameworks', 2, GETDATE(), GETDATE(), 1),
('Circuit Analysis', 'Electrical circuit theory and analysis', 3, GETDATE(), GETDATE(), 1),
('Mechanical Design', 'Engineering design principles and CAD', 4, GETDATE(), GETDATE(), 1),
('Business Management', 'Principles of business administration and management', 5, GETDATE(), GETDATE(), 1),
('Marketing Strategy', 'Marketing concepts and strategic planning', 5, GETDATE(), GETDATE(), 1),
('Literature and Culture', 'Study of world literature and cultural analysis', 6, GETDATE(), GETDATE(), 1),
('Calculus I', 'Differential and integral calculus', 7, GETDATE(), GETDATE(), 1);

-- 5. Insert Course-Student Enrollments (using the many-to-many relationship table)
INSERT INTO CourseStudent (EnrolledCoursesId, EnrolledStudentsId) VALUES
(1, 1), (1, 2), (1, 3), (1, 10),  -- Intro to Programming
(2, 1), (2, 2), (2, 10),          -- Data Structures
(3, 1), (3, 2), (3, 3), (3, 10),  -- Database Management
(4, 1), (4, 2), (4, 3), (4, 10),  -- Web Development
(5, 4), (5, 5),                   -- Circuit Analysis
(6, 4), (6, 5),                   -- Mechanical Design
(7, 6), (7, 7),                   -- Business Management
(8, 6), (8, 7),                   -- Marketing Strategy
(9, 8),                           -- Literature and Culture
(10, 9);                          -- Calculus I

-- 6. Insert Examinations (with IsActive column)
INSERT INTO Examinations (Title, Description, CourseId, ExamDate, Duration, CreatedAt, UpdatedAt, IsActive) VALUES
('Midterm Exam - Programming', 'Covers Python basics and programming fundamentals', 1, DATEADD(day, 30, GETDATE()), '01:30:00', GETDATE(), GETDATE(), 1),
('Final Exam - Programming', 'Comprehensive exam covering all programming concepts', 1, DATEADD(day, 90, GETDATE()), '02:00:00', GETDATE(), GETDATE(), 1),
('Data Structures Quiz', 'Quiz on linked lists, stacks, and queues', 2, DATEADD(day, 45, GETDATE()), '01:00:00', GETDATE(), GETDATE(), 1),
('Database Design Project', 'Practical project on database design and SQL', 3, DATEADD(day, 60, GETDATE()), '03:00:00', GETDATE(), GETDATE(), 1),
('Web Development Assignment', 'Build a responsive website using HTML/CSS/JS', 4, DATEADD(day, 75, GETDATE()), '04:00:00', GETDATE(), GETDATE(), 1),
('Circuit Analysis Midterm', 'Midterm exam on electrical circuit theory', 5, DATEADD(day, 35, GETDATE()), '01:30:00', GETDATE(), GETDATE(), 1),
('Business Management Final', 'Final exam on business principles and management', 7, DATEADD(day, 85, GETDATE()), '02:30:00', GETDATE(), GETDATE(), 1);

-- 7. Insert Examination Results
INSERT INTO ExaminationResults (StudentId, ExaminationId, MarksObtained, IsPassed, SubmittedAt, CreatedAt, UpdatedAt, Remarks) VALUES
(1, 1, 85, 1, GETDATE(), GETDATE(), GETDATE(), 'Excellent understanding of Python basics'),
(2, 1, 78, 1, GETDATE(), GETDATE(), GETDATE(), 'Good performance, needs improvement in loops'),
(3, 1, 92, 1, GETDATE(), GETDATE(), GETDATE(), 'Outstanding work on all concepts'),
(10, 1, 65, 1, GETDATE(), GETDATE(), GETDATE(), 'Passed but needs more practice'),
(1, 2, 88, 1, GETDATE(), GETDATE(), GETDATE(), 'Strong performance in final exam'),
(2, 2, 82, 1, GETDATE(), GETDATE(), GETDATE(), 'Good understanding of advanced concepts'),
(1, 3, 90, 1, GETDATE(), GETDATE(), GETDATE(), 'Excellent grasp of data structures'),
(2, 3, 85, 1, GETDATE(), GETDATE(), GETDATE(), 'Good understanding of algorithms'),
(4, 6, 75, 1, GETDATE(), GETDATE(), GETDATE(), 'Satisfactory performance in circuit analysis'),
(6, 7, 80, 1, GETDATE(), GETDATE(), GETDATE(), 'Good understanding of business concepts');

-- 8. Insert Attendances
INSERT INTO Attendances (StudentId, CourseId, Date, Status, Remarks, CreatedAt, UpdatedAt) VALUES
-- Programming course attendance
(1, 1, DATEADD(day, -7, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(2, 1, DATEADD(day, -7, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(3, 1, DATEADD(day, -7, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(10, 1, DATEADD(day, -7, GETDATE()), 2, 'Late', GETDATE(), GETDATE()),
(1, 1, DATEADD(day, -5, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(2, 1, DATEADD(day, -5, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(3, 1, DATEADD(day, -5, GETDATE()), 3, 'Absent - Medical', GETDATE(), GETDATE()),
(10, 1, DATEADD(day, -5, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
-- Data Structures course attendance
(1, 2, DATEADD(day, -6, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(2, 2, DATEADD(day, -6, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(10, 2, DATEADD(day, -6, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
-- Database course attendance
(1, 3, DATEADD(day, -4, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(2, 3, DATEADD(day, -4, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(3, 3, DATEADD(day, -4, GETDATE()), 2, 'Late', GETDATE(), GETDATE()),
(10, 3, DATEADD(day, -4, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
-- Engineering course attendance
(4, 5, DATEADD(day, -3, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(5, 5, DATEADD(day, -3, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
-- Business course attendance
(6, 7, DATEADD(day, -2, GETDATE()), 1, 'Present', GETDATE(), GETDATE()),
(7, 7, DATEADD(day, -2, GETDATE()), 1, 'Present', GETDATE(), GETDATE());

-- 9. Insert Announcements (with IsActive column)
INSERT INTO Announcements (Title, Content, AuthorId, DepartmentId, CreatedAt, UpdatedAt, IsActive) VALUES
('Welcome to Spring Semester 2024', 'Welcome back students! We hope you had a great break. Classes begin on Monday.', 1, 1, GETDATE(), GETDATE(), 1),
('Programming Lab Schedule Update', 'The programming lab will be closed on Friday for maintenance. Alternative lab times will be posted.', 1, 1, GETDATE(), GETDATE(), 1),
('Database Project Deadline Extended', 'Due to technical issues, the database project deadline has been extended by one week.', 2, 1, GETDATE(), GETDATE(), 1),
('Engineering Workshop Registration', 'Registration for the upcoming engineering workshop is now open. Limited seats available.', 3, 2, GETDATE(), GETDATE(), 1),
('Business Case Study Competition', 'Annual business case study competition registration starts next week. Great prizes to be won!', 5, 3, GETDATE(), GETDATE(), 1),
('Mathematics Tutoring Available', 'Free mathematics tutoring is available every Tuesday and Thursday from 2-4 PM.', 7, 5, GETDATE(), GETDATE(), 1),
('Library Hours Extended', 'The library will now be open until 10 PM on weekdays to accommodate evening students.', 6, 4, GETDATE(), GETDATE(), 1);

PRINT 'Data insertion completed successfully!';
