-- Remove preview/test students seeded by SeedTestStudents.sql
USE StudentInformationSystem;
GO

DELETE FROM dbo.Students WHERE StudentNumber LIKE N'TEST-%';
GO

SELECT COUNT(*) AS RemainingTestRows FROM dbo.Students WHERE StudentNumber LIKE N'TEST-%';
GO
