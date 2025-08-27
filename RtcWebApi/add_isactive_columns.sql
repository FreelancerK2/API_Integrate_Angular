-- Add IsActive columns to TeacherActivity tables
-- This script adds IsActive columns to existing tables that don't have them

-- Check if IsActive column exists in Courses table, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Courses' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE Courses ADD IsActive BIT NOT NULL DEFAULT 1;
    PRINT 'Added IsActive column to Courses table';
END
ELSE
BEGIN
    PRINT 'IsActive column already exists in Courses table';
END

-- Check if IsActive column exists in Examinations table, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Examinations' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE Examinations ADD IsActive BIT NOT NULL DEFAULT 1;
    PRINT 'Added IsActive column to Examinations table';
END
ELSE
BEGIN
    PRINT 'IsActive column already exists in Examinations table';
END

-- Check if IsActive column exists in Announcements table, if not add it
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Announcements' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE Announcements ADD IsActive BIT NOT NULL DEFAULT 1;
    PRINT 'Added IsActive column to Announcements table';
END
ELSE
BEGIN
    PRINT 'IsActive column already exists in Announcements table';
END

PRINT 'IsActive columns have been added to TeacherActivity tables';
