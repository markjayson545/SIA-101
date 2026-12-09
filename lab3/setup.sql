IF DB_ID(N'BSoapDB') IS NULL
    CREATE DATABASE BSoapDB;
GO
USE BSoapDB;
GO
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
    CREATE TABLE dbo.Products (
        ProductId int IDENTITY PRIMARY KEY,
        Name nvarchar(50) NOT NULL,
        Price decimal(18, 2) NOT NULL CHECK (Price >= 0),
        Stock int NOT NULL CHECK (Stock >= 0)
    );
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
    CREATE TABLE dbo.Users (
        UserId uniqueidentifier PRIMARY KEY,
        Username nvarchar(50) NOT NULL UNIQUE,
        Password nvarchar(256) NOT NULL,
        AccountType nvarchar(50) NOT NULL,
        DateCreated datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
IF COL_LENGTH(N'dbo.Users', N'DateCreated') IS NULL
    ALTER TABLE dbo.Users ADD DateCreated datetime2 NOT NULL DEFAULT SYSUTCDATETIME();
IF OBJECT_ID(N'dbo.Tokens', N'U') IS NULL
    CREATE TABLE dbo.Tokens (
        TokenId uniqueidentifier PRIMARY KEY,
        UserId uniqueidentifier NOT NULL REFERENCES dbo.Users(UserId),
        Status nvarchar(50) NOT NULL CHECK (Status IN (N'Logged In', N'Logged Out')),
        DateCreated datetime2 NOT NULL,
        DateUpdated datetime2 NULL
    );
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'labdemo')
    INSERT dbo.Users (UserId, Username, Password, AccountType)
    VALUES (NEWID(), N'labdemo', N'og3Ps7690vW95eQ1MsrrdtXdUn+CXtmHATPcvvj77gONISVhtXUeBtd7yD8TpsvV', N'Student');
