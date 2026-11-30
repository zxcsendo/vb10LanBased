-- Seed preview/test students (safe to delete later via DeleteTestStudents.sql)
-- Marker: StudentNumber starts with TEST-

USE StudentInformationSystem;
GO

-- Avoid duplicates on re-run
DELETE FROM dbo.Students WHERE StudentNumber LIKE N'TEST-%';
GO

INSERT INTO dbo.Students
    (StudentNumber, FirstName, LastName, MiddleName, Course, YearLevel, Section, Gender, ContactNumber, Email, Address, DateRegistered)
VALUES
    (N'TEST-0001', N'Ana',      N'Reyes',    N'Marie',  N'BSIT',   N'1st Year', N'A', N'Female', N'09171110001', N'ana.reyes@test.dcsa.local',      N'Sample Brgy, City', DATEADD(day, -2, GETDATE())),
    (N'TEST-0002', N'Carlo',    N'Santos',   N'Jose',   N'BSIT',   N'2nd Year', N'B', N'Male',   N'09171110002', N'carlo.santos@test.dcsa.local',   N'Sample Brgy, City', DATEADD(day, -5, GETDATE())),
    (N'TEST-0003', N'Bea',      N'Dela Cruz',N'Anne',   N'BSCS',   N'1st Year', N'A', N'Female', N'09171110003', N'bea.delacruz@test.dcsa.local',   N'Sample Brgy, City', DATEADD(day, -1, GETDATE())),
    (N'TEST-0004', N'Marco',    N'Villanueva',N'Luis',  N'BSIS',   N'3rd Year', N'C', N'Male',   N'09171110004', N'marco.v@test.dcsa.local',        N'Sample Brgy, City', DATEADD(day, -8, GETDATE())),
    (N'TEST-0005', N'Liza',     N'Garcia',   N'Rose',   N'BSBA',   N'2nd Year', N'A', N'Female', N'09171110005', N'liza.garcia@test.dcsa.local',   N'Sample Brgy, City', DATEADD(hour, -6, GETDATE())),
    (N'TEST-0006', N'Diego',    N'Ramos',    N'Paul',   N'BSED',   N'4th Year', N'B', N'Male',   N'09171110006', N'diego.ramos@test.dcsa.local',   N'Sample Brgy, City', DATEADD(day, -12, GETDATE())),
    (N'TEST-0007', N'Hannah',   N'Tan',      N'Grace',  N'BEED',   N'1st Year', N'A', N'Female', N'09171110007', N'hannah.tan@test.dcsa.local',    N'Sample Brgy, City', DATEADD(day, -3, GETDATE())),
    (N'TEST-0008', N'Ivan',     N'Cruz',     N'Miguel', N'BSCrim', N'2nd Year', N'C', N'Male',   N'09171110008', N'ivan.cruz@test.dcsa.local',     N'Sample Brgy, City', DATEADD(day, -15, GETDATE())),
    (N'TEST-0009', N'Joyce',    N'Lim',      N'Ann',    N'BSHM',   N'3rd Year', N'A', N'Female', N'09171110009', N'joyce.lim@test.dcsa.local',     N'Sample Brgy, City', GETDATE()),
    (N'TEST-0010', N'Kevin',    N'Ocampo',   N'Ryan',   N'BSIT',   N'3rd Year', N'B', N'Male',   N'09171110010', N'kevin.ocampo@test.dcsa.local',  N'Sample Brgy, City', DATEADD(day, -20, GETDATE())),
    (N'TEST-0011', N'Mia',      N'Fernandez',N'Claire', N'BSCS',   N'2nd Year', N'A', N'Female', N'09171110011', N'mia.fernandez@test.dcsa.local', N'Sample Brgy, City', DATEADD(day, -4, GETDATE())),
    (N'TEST-0012', N'Nathan',   N'Bautista', N'Kyle',   N'BSBA',   N'1st Year', N'B', N'Male',   N'09171110012', N'nathan.b@test.dcsa.local',      N'Sample Brgy, City', DATEADD(day, -9, GETDATE()));
GO

SELECT COUNT(*) AS TestRows FROM dbo.Students WHERE StudentNumber LIKE N'TEST-%';
GO
