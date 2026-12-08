-- Gym Management System: database setup for SQL Server Express
-- Run this in SQL Server Management Studio (or sqlcmd) against .\SQLEXPRESS.

IF DB_ID('BelgiumCampusGym') IS NULL
    CREATE DATABASE BelgiumCampusGym;
GO

USE BelgiumCampusGym;
GO

IF OBJECT_ID('dbo.TrainProgram', 'U') IS NULL
CREATE TABLE dbo.TrainProgram (
    ProgramID    INT           NOT NULL PRIMARY KEY,
    ProgramName  NVARCHAR(100) NOT NULL,
    Description  NVARCHAR(255) NULL,
    Instructor   NVARCHAR(100) NULL,
    Schedule     INT           NULL,  -- sessions per week
    Capacity     NVARCHAR(50)  NULL,
    Duration     INT           NULL   -- minutes per session
);
GO

IF OBJECT_ID('dbo.Members', 'U') IS NULL
CREATE TABLE dbo.Members (
    MemberID        INT           NOT NULL PRIMARY KEY,
    FirstName       NVARCHAR(50)  NOT NULL,
    LastName        NVARCHAR(50)  NOT NULL,
    DateOfBirth     DATE          NULL,
    Gender          NVARCHAR(20)  NULL,
    Phone           NVARCHAR(20)  NULL,
    Address         NVARCHAR(255) NULL,
    TrainingProgram NVARCHAR(100) NULL,
    StartDate       DATE          NULL,
    EndDate         DATE          NULL
);
GO

-- Sample data (fictional)
IF NOT EXISTS (SELECT 1 FROM dbo.TrainProgram)
INSERT INTO dbo.TrainProgram (ProgramID, ProgramName, Description, Instructor, Schedule, Capacity, Duration) VALUES
    (1, 'Strength Basics', 'Full-body weight training for beginners', 'Coach A', 3, '15', 60),
    (2, 'Cardio Blast',    'High-intensity interval training',        'Coach B', 4, '20', 45);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Members)
INSERT INTO dbo.Members (MemberID, FirstName, LastName, DateOfBirth, Gender, Phone, Address, TrainingProgram, StartDate, EndDate) VALUES
    (1001, 'Test', 'Member', '2000-01-01', 'Other', '000 000 0000', '1 Example Street', 'Strength Basics', '2024-02-01', '2024-12-31');
GO
