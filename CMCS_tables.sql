USE CMCS;
GO

-- LECTURERS TABLE
CREATE TABLE Lecturers (
    LecturerID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),  
    Role NVARCHAR(50) DEFAULT 'Lecturer'
);

-- APPROVERS TABLE
CREATE TABLE Approvers (
    ApproverID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(50) DEFAULT 'Approver'
);

-- Table for claims
CREATE TABLE Claims (
    ClaimID INT IDENTITY(1,1) PRIMARY KEY,
    LecturerID INT FOREIGN KEY REFERENCES Lecturers(LecturerID),
    HoursWorked DECIMAL(5,2),
    HourlyRate DECIMAL(10,2),
    AdditionalNotes NVARCHAR(255),
    TotalAmount AS (HoursWorked * HourlyRate) PERSISTED,
    Status NVARCHAR(20) DEFAULT 'Pending',
    SubmissionDate DATETIME DEFAULT GETDATE()
);

-- Table for uploaded documents
CREATE TABLE ClaimDocuments (
    DocumentID INT IDENTITY(1,1) PRIMARY KEY,
    ClaimID INT FOREIGN KEY REFERENCES Claims(ClaimID),
    FileName NVARCHAR(255),
    FilePath NVARCHAR(255),
    UploadedDate DATETIME DEFAULT GETDATE()
);

USE CMCS;
GO

ALTER TABLE Claims
	ADD ApproverNotes NVARCHAR(255) NULL;

USE CMCS;
GO
	-- Coordinators TABLE
CREATE TABLE Coordinators (
    CoordinatorID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(50) DEFAULT 'Coordinator'
);

--HR table
USE CMCS;
GO

CREATE TABLE HR (
    HRID INT IDENTITY(1,1) PRIMARY KEY,
    FirstName NVARCHAR(50),
    LastName NVARCHAR(50),
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255),
    Role NVARCHAR(50) DEFAULT 'HR'
);
