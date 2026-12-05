USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStats
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT COUNT(*) FROM dbo.Members WHERE IsActive = 1) AS MembersCount,
        (SELECT COUNT(*) FROM dbo.Plans WHERE IsActive = 1) AS PlansCount,
        (SELECT COUNT(*) FROM dbo.Subscriptions WHERE Status = 'Active' AND EndDate >= CONVERT(date, GETDATE())) AS ActiveSubscriptions,
        (SELECT COUNT(*) FROM dbo.Subscriptions WHERE Status = 'Active' AND EndDate >= CONVERT(date, GETDATE()) AND EndDate <= DATEADD(day, 7, CONVERT(date, GETDATE()))) AS ExpiringCount,
        (SELECT COALESCE(SUM(Amount), 0) FROM dbo.Payments WHERE YEAR(PaymentDate) = YEAR(GETDATE()) AND MONTH(PaymentDate) = MONTH(GETDATE())) AS MonthlyRevenue,
        (SELECT COUNT(*) FROM dbo.Attendance WHERE CONVERT(date, CheckInTime) = CONVERT(date, GETDATE())) AS TodayCheckIns,
        (SELECT COUNT(*) FROM dbo.Attendance WHERE CONVERT(date, CheckInTime) = CONVERT(date, GETDATE()) AND CheckOutTime IS NULL) AS InGymCount;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetExpiringSubscriptions
    @Days int = 7
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SubscriptionID,
        s.MemberID,
        m.FullName,
        p.PlanName,
        s.EndDate,
        DATEDIFF(day, CONVERT(date, GETDATE()), s.EndDate) AS DaysLeft
    FROM dbo.Subscriptions s
    JOIN dbo.Members m ON m.MemberID = s.MemberID
    JOIN dbo.Plans p   ON p.PlanID   = s.PlanID
    WHERE s.Status = 'Active'
      AND s.EndDate >= CONVERT(date, GETDATE())
      AND s.EndDate <= DATEADD(day, @Days, CONVERT(date, GETDATE()))
    ORDER BY s.EndDate;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetMonthlyRevenue
    @Year int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MONTH(PaymentDate) AS [Month],
        SUM(Amount) AS Revenue
    FROM dbo.Payments
    WHERE YEAR(PaymentDate) = @Year
    GROUP BY MONTH(PaymentDate)
    ORDER BY [Month];
END;
GO
