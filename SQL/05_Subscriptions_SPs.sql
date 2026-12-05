USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddSubscription
    @MemberID  int,
    @PlanID    int,
    @StartDate date
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Days int;
    SELECT @Days = DurationDays
    FROM dbo.Plans
    WHERE PlanID = @PlanID AND IsActive = 1;

    IF @Days IS NULL
        THROW 50006, 'Plan does not exist or is inactive.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Members WHERE MemberID = @MemberID AND IsActive = 1)
        THROW 50007, 'Member does not exist or is inactive.', 1;

    INSERT INTO dbo.Subscriptions (MemberID, PlanID, StartDate, EndDate, Status)
    OUTPUT INSERTED.SubscriptionID
    VALUES (@MemberID, @PlanID, @StartDate, DATEADD(day, @Days, @StartDate), 'Active');
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RenewSubscription
    @SubscriptionID int,
    @StartDate      date = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MemberID int, @PlanID int, @Days int;
    SELECT @MemberID = s.MemberID, @PlanID = s.PlanID, @Days = p.DurationDays
    FROM dbo.Subscriptions s
    JOIN dbo.Plans p ON p.PlanID = s.PlanID
    WHERE s.SubscriptionID = @SubscriptionID AND p.IsActive = 1;

    IF @MemberID IS NULL
        THROW 50012, 'Subscription or plan not found.', 1;

    DECLARE @EffectiveStart date = COALESCE(@StartDate, CONVERT(date, GETDATE()));

    INSERT INTO dbo.Subscriptions (MemberID, PlanID, StartDate, EndDate, Status)
    OUTPUT INSERTED.SubscriptionID
    VALUES (@MemberID, @PlanID, @EffectiveStart, DATEADD(day, @Days, @EffectiveStart), 'Active');
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CancelSubscription
    @SubscriptionID int
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Subscriptions
    SET Status = 'Cancelled'
    WHERE SubscriptionID = @SubscriptionID AND Status = 'Active';
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllSubscriptions
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SubscriptionID,
        s.MemberID,
        m.FullName AS MemberName,
        s.PlanID,
        p.PlanName,
        p.Price,
        s.StartDate,
        s.EndDate,
        s.Status,
        CASE
            WHEN s.Status = 'Cancelled' THEN 'Cancelled'
            WHEN s.EndDate < CONVERT(date, GETDATE()) THEN 'Expired'
            WHEN s.EndDate <= DATEADD(day, 7, CONVERT(date, GETDATE())) THEN 'Expiring Soon'
            ELSE s.Status
        END AS DisplayStatus
    FROM dbo.Subscriptions s
    JOIN dbo.Members m ON m.MemberID = s.MemberID
    JOIN dbo.Plans p   ON p.PlanID   = s.PlanID
    ORDER BY s.SubscriptionID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetMemberSubscriptions
    @MemberID int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SubscriptionID,
        s.MemberID,
        s.PlanID,
        p.PlanName,
        p.Price,
        s.StartDate,
        s.EndDate,
        s.Status
    FROM dbo.Subscriptions s
    JOIN dbo.Plans p ON p.PlanID = s.PlanID
    WHERE s.MemberID = @MemberID
    ORDER BY s.StartDate DESC;
END;
GO
