IF DB_ID(N'GymManagement') IS NULL
    CREATE DATABASE GymManagement;
GO

USE GymManagement;
GO

-- Drop tables (children first, parents last)
IF OBJECT_ID('dbo.Payments',      'U') IS NOT NULL DROP TABLE dbo.Payments;
IF OBJECT_ID('dbo.Attendance',    'U') IS NOT NULL DROP TABLE dbo.Attendance;
IF OBJECT_ID('dbo.Subscriptions', 'U') IS NOT NULL DROP TABLE dbo.Subscriptions;
IF OBJECT_ID('dbo.Trainers',      'U') IS NOT NULL DROP TABLE dbo.Trainers;
IF OBJECT_ID('dbo.Members',       'U') IS NOT NULL DROP TABLE dbo.Members;
IF OBJECT_ID('dbo.Plans',         'U') IS NOT NULL DROP TABLE dbo.Plans;
IF OBJECT_ID('dbo.Users',         'U') IS NOT NULL DROP TABLE dbo.Users;
GO

-- Users
CREATE TABLE dbo.Users (
    UserID      int IDENTITY(1,1) PRIMARY KEY,
    Username    nvarchar(50)  NOT NULL UNIQUE,
    [Password]  nvarchar(255) NOT NULL,
    FullName    nvarchar(120) NOT NULL
);
GO

-- Members
CREATE TABLE dbo.Members (
    MemberID    int IDENTITY(1,1) PRIMARY KEY,
    FullName    nvarchar(120) NOT NULL,
    Phone       nvarchar(30)  NOT NULL UNIQUE,
    Gender      nvarchar(10)  NOT NULL,
    Email       nvarchar(150) NULL,
    BirthDate   date          NOT NULL,
    Address     nvarchar(250) NULL,
    JoinDate    date          NOT NULL
        CONSTRAINT DF_Members_JoinDate DEFAULT CONVERT(date, GETDATE()),
    IsActive    bit           NOT NULL
        CONSTRAINT DF_Members_IsActive DEFAULT 1,
    CONSTRAINT CK_Members_Gender
        CHECK (Gender IN ('Male', 'Female', 'Other'))
);
GO

-- Plans
CREATE TABLE dbo.Plans (
    PlanID        int IDENTITY(1,1) PRIMARY KEY,
    PlanName      nvarchar(100)  NOT NULL,
    DurationDays  int            NOT NULL,
    Price         decimal(12,2)  NOT NULL,
    [Description] nvarchar(500)  NULL,
    IsActive      bit            NOT NULL
        CONSTRAINT DF_Plans_IsActive DEFAULT 1,
    CONSTRAINT CK_Plans_Duration CHECK (DurationDays > 0),
    CONSTRAINT CK_Plans_Price    CHECK (Price > 0)
);
GO

-- Subscriptions
CREATE TABLE dbo.Subscriptions (
    SubscriptionID  int IDENTITY(1,1) PRIMARY KEY,
    MemberID        int          NOT NULL,
    PlanID          int          NOT NULL,
    StartDate       date         NOT NULL,
    EndDate         date         NOT NULL,
    Status          nvarchar(10) NOT NULL,
    CONSTRAINT CK_Subscriptions_Status
        CHECK (Status IN ('Active', 'Cancelled')),
    CONSTRAINT FK_Subscriptions_Members
        FOREIGN KEY (MemberID) REFERENCES dbo.Members (MemberID),
    CONSTRAINT FK_Subscriptions_Plans
        FOREIGN KEY (PlanID)   REFERENCES dbo.Plans (PlanID)
);
GO

-- Payments
CREATE TABLE dbo.Payments (
    PaymentID       int IDENTITY(1,1) PRIMARY KEY,
    SubscriptionID  int           NOT NULL,
    Amount          decimal(12,2) NOT NULL,
    PaymentDate     date          NOT NULL,
    PaymentMethod   nvarchar(10)  NOT NULL,
    UserID          int           NOT NULL,
    CONSTRAINT CK_Payments_Amount
        CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method
        CHECK (PaymentMethod IN ('Cash', 'Card')),
    CONSTRAINT FK_Payments_Subscriptions
        FOREIGN KEY (SubscriptionID) REFERENCES dbo.Subscriptions (SubscriptionID),
    CONSTRAINT FK_Payments_Users
        FOREIGN KEY (UserID)         REFERENCES dbo.Users (UserID)
);
GO

-- Trainers
CREATE TABLE dbo.Trainers (
    TrainerID    int IDENTITY(1,1) PRIMARY KEY,
    FullName     nvarchar(120)  NOT NULL,
    Phone        nvarchar(30)   NOT NULL,
    Email        nvarchar(150)  NULL,
    Specialty    nvarchar(100)  NOT NULL,
    HourlyRate   decimal(12,2)  NOT NULL,
    IsAvailable  bit            NOT NULL
        CONSTRAINT DF_Trainers_IsAvailable DEFAULT 1,
    IsActive     bit            NOT NULL
        CONSTRAINT DF_Trainers_IsActive DEFAULT 1,
    CONSTRAINT CK_Trainers_HourlyRate CHECK (HourlyRate >= 0)
);
GO

-- Attendance
CREATE TABLE dbo.Attendance (
    AttendanceID  int IDENTITY(1,1) PRIMARY KEY,
    MemberID      int          NOT NULL,
    CheckInTime   datetime2(0) NOT NULL
        CONSTRAINT DF_Attendance_CheckIn DEFAULT SYSDATETIME(),
    CheckOutTime  datetime2(0) NULL,
    CONSTRAINT FK_Attendance_Members
        FOREIGN KEY (MemberID) REFERENCES dbo.Members (MemberID)
);
GO
