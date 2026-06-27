USE CMCS;
GO 

--insert test accounts
INSERT INTO Lecturers (FirstName, LastName, Email, PasswordHash, Role)
VALUES ('John', 'Doe', 'john@college.edu', '12345', 'Lecturer');

INSERT INTO Approvers (FirstName, LastName, Email, PasswordHash, Role)
VALUES ('Jane', 'Smith', 'jane@college.edu', 'admin123', 'Approver');

USE CMCS;
GO 
INSERT INTO Coordinators (FirstName, LastName, Email, PasswordHash, Role)
VALUES ('Mark', 'Smith', 'mark@college.edu', 'admin124', 'Coordinators');

USE CMCS;
GO
INSERT INTO HR (FirstName, LastName, Email, PasswordHash, Role)
VALUES ('Jacob', 'Phillip', 'jacob@college.edu','12345','HR');