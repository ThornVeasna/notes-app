-- Run this script against your SQL Server instance to create the database schema.
-- Usage: sqlcmd -S localhost -U sa -P YourStrong!Passw0rd -i schema.sql

IF DB_ID('NotesAppDb') IS NULL
BEGIN
    CREATE DATABASE NotesAppDb;
END
GO

USE NotesAppDb;
GO

IF OBJECT_ID('dbo.Notes', 'U') IS NOT NULL DROP TABLE dbo.Notes;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Username      NVARCHAR(50)  NOT NULL,
    Email         NVARCHAR(256) NOT NULL,
    PasswordHash  NVARCHAR(256) NOT NULL,
    CreatedAt     DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_Username UNIQUE (Username),
    CONSTRAINT UQ_Users_Email UNIQUE (Email)
);
GO

CREATE TABLE dbo.Notes (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT           NOT NULL,
    Title       NVARCHAR(200) NOT NULL,
    Content     NVARCHAR(MAX) NULL,
    CreatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt   DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Notes_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(Id) ON DELETE CASCADE
);
GO

CREATE INDEX IX_Notes_UserId ON dbo.Notes(UserId);
GO
