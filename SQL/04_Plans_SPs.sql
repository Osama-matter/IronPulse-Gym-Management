USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddPlan
    @PlanName     nvarchar(100),
    @DurationDays int,
    @Price        decimal(12,2),
    @Description  nvarchar(500) = NULL,
    @IsActive     bit = 1,
    @NewPlanID    int = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF @DurationDays <= 0 OR @Price <= 0
        THROW 50004, 'DurationDays and Price must be greater than zero.', 1;

    INSERT INTO dbo.Plans (PlanName, DurationDays, Price, [Description], IsActive)
    VALUES (@PlanName, @DurationDays, @Price, @Description, @IsActive);

    SET @NewPlanID = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UpdatePlan
    @PlanID       int,
    @PlanName     nvarchar(100),
    @DurationDays int,
    @Price        decimal(12,2),
    @Description  nvarchar(500) = NULL,
    @IsActive     bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @DurationDays <= 0 OR @Price <= 0
        THROW 50005, 'DurationDays and Price must be greater than zero.', 1;

    UPDATE dbo.Plans
    SET PlanName      = @PlanName,
        DurationDays  = @DurationDays,
        Price         = @Price,
        [Description] = @Description,
        IsActive      = @IsActive
    WHERE PlanID = @PlanID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DeletePlan
    @PlanID int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Plans
    SET IsActive = 0
    WHERE PlanID = @PlanID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllPlans
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PlanID,
        PlanName,
        DurationDays,
        Price,
        [Description],
        IsActive
    FROM dbo.Plans
    WHERE IsActive = 1
    ORDER BY PlanID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SearchPlans
    @Search nvarchar(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PlanID,
        PlanName,
        DurationDays,
        Price,
        [Description],
        IsActive
    FROM dbo.Plans
    WHERE IsActive = 1
      AND (
            PlanName LIKE N'%' + @Search + N'%'
            OR CAST(PlanID AS nvarchar(20)) LIKE N'%' + @Search + N'%'
          )
    ORDER BY PlanName;
END;
GO
