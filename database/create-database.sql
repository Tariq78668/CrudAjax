-- Creates the StudentData database this app reads from, with a few departments to choose from.
-- Safe to run more than once: it only adds what is missing.
IF DB_ID(N'StudentData') IS NULL
    CREATE DATABASE StudentData;
GO

USE StudentData;
GO

IF OBJECT_ID(N'dbo.tbldepartment') IS NULL
    CREATE TABLE dbo.tbldepartment
    (
        DepartmentID   int IDENTITY (1, 1) NOT NULL CONSTRAINT PK_tbldepartment PRIMARY KEY,
        DepartmentName nvarchar(50) NULL
    );
GO

IF OBJECT_ID(N'dbo.tblStudent') IS NULL
    CREATE TABLE dbo.tblStudent
    (
        StudentID    int IDENTITY (1, 1) NOT NULL CONSTRAINT PK_tblStudent PRIMARY KEY,
        StudentName  nvarchar(50) NULL,
        Email        nvarchar(50) NULL,
        IsDeleted    bit NULL,
        DepartmentID int NULL CONSTRAINT FK_tblStudent_tblStudent REFERENCES dbo.tbldepartment (DepartmentID)
    );
GO

IF NOT EXISTS (SELECT 1 FROM dbo.tbldepartment)
    INSERT INTO dbo.tbldepartment (DepartmentName) VALUES (N'Computer Science'), (N'Mathematics'), (N'Physics');
GO
