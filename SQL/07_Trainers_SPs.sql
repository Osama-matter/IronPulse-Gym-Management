USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddTrainer
    @FullName     nvarchar(120),
    @Phone        nvarchar(30),
    @Email        nvarchar(150) = NULL,
    @Specialty    nvarchar(100),
    @HourlyRate   decimal(12,2),
    @IsAvailable  bit = 1,
    @NewTrainerID int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @HourlyRate < 0
        THROW 50013, 'HourlyRate cannot be negative.', 1;

    INSERT INTO dbo.Trainers (FullName, Phone, Email, Specialty, HourlyRate, IsAvailable)
    VALUES (@FullName, @Phone, @Email, @Specialty, @HourlyRate, @IsAvailable);

    SET @NewTrainerID = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UpdateTrainer
    @TrainerID   int,
    @FullName    nvarchar(120),
    @Phone       nvarchar(30),
    @Email       nvarchar(150) = NULL,
    @Specialty   nvarchar(100),
    @HourlyRate  decimal(12,2),
    @IsAvailable bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @HourlyRate < 0
        THROW 50014, 'HourlyRate cannot be negative.', 1;

    UPDATE dbo.Trainers
    SET FullName    = @FullName,
        Phone       = @Phone,
        Email       = @Email,
        Specialty   = @Specialty,
        HourlyRate  = @HourlyRate,
        IsAvailable = @IsAvailable
    WHERE TrainerID = @TrainerID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DeleteTrainer
    @TrainerID int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Trainers
    SET IsActive = 0
    WHERE TrainerID = @TrainerID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllTrainers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TrainerID,
        FullName,
        Phone,
        Email,
        Specialty,
        HourlyRate,
        IsAvailable,
        IsActive
    FROM dbo.Trainers
    WHERE IsActive = 1
    ORDER BY TrainerID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SearchTrainers
    @Search nvarchar(120)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TrainerID,
        FullName,
        Phone,
        Email,
        Specialty,
        HourlyRate,
        IsAvailable,
        IsActive
    FROM dbo.Trainers
    WHERE IsActive = 1
      AND (
            FullName LIKE N'%' + @Search + N'%'
            OR Specialty LIKE N'%' + @Search + N'%'
            OR Phone LIKE N'%' + @Search + N'%'
            OR CAST(TrainerID AS nvarchar(20)) LIKE N'%' + @Search + N'%'
          )
    ORDER BY FullName;
END;
GO
