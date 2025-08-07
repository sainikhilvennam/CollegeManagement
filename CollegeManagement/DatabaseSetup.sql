-- Create Database
CREATE DATABASE CollegeDB;
GO

USE CollegeDB;
GO

-- Create Students Table
CREATE TABLE Students (
    StudentId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Course NVARCHAR(100) NOT NULL,
    EnrollmentDate DATETIME NOT NULL
);
GO

-- Insert Sample Data
INSERT INTO Students (Name, Email, Age, Course, EnrollmentDate) VALUES
('Alice Smith', 'alice@example.com', 22, 'Mathematics', GETDATE()),
('Bob Johnson', 'bob@example.com', 21, 'Physics', GETDATE());
GO