IF DB_ID(N'StudentInformationSystem') IS NULL
BEGIN
    CREATE DATABASE StudentInformationSystem;
END
GO

USE StudentInformationSystem;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentID       INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        StudentNumber   NVARCHAR(30)  NOT NULL,
        FirstName       NVARCHAR(50)  NOT NULL,
        LastName        NVARCHAR(50)  NOT NULL,
        MiddleName      NVARCHAR(50)  NULL,
        Course          NVARCHAR(80)  NOT NULL,
        YearLevel       NVARCHAR(20)  NOT NULL,
        Section         NVARCHAR(20)  NOT NULL,
        Gender          NVARCHAR(20)  NOT NULL,
        ContactNumber   NVARCHAR(30)  NULL,
        Email           NVARCHAR(100) NULL,
        Address         NVARCHAR(255) NULL,
        DateRegistered  DATETIME      NOT NULL CONSTRAINT DF_Students_DateRegistered DEFAULT (GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'sis_user')
BEGIN
    CREATE LOGIN sis_user WITH PASSWORD = N'Sis@12345', CHECK_POLICY = OFF;
END
GO

USE StudentInformationSystem;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'sis_user')
BEGIN
    CREATE USER sis_user FOR LOGIN sis_user;
END
GO

ALTER ROLE db_datareader ADD MEMBER sis_user;
ALTER ROLE db_datawriter ADD MEMBER sis_user;
GO

EXEC xp_instance_regwrite N'HKEY_LOCAL_MACHINE', N'Software\Microsoft\MSSQLServer\MSSQLServer', N'LoginMode', REG_DWORD, 2;
GO

SELECT name AS DatabaseName FROM sys.databases WHERE name = N'StudentInformationSystem';
SELECT COUNT(*) AS StudentRows FROM dbo.Students;
SELECT name AS LoginName FROM sys.server_principals WHERE name = N'sis_user';
GO
