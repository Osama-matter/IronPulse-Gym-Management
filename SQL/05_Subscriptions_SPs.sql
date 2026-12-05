USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_AddSubscription @MemberID int,@PlanID int,@StartDate date AS
BEGIN SET NOCOUNT ON; DECLARE @Days int; SELECT @Days=DurationDays FROM Plans WHERE PlanID=@PlanID AND IsActive=1; IF @Days IS NULL THROW 50006,'Plan does not exist or is inactive.',1; IF NOT EXISTS(SELECT 1 FROM Members WHERE MemberID=@MemberID AND IsActive=1) THROW 50007,'Member does not exist or is inactive.',1; INSERT Subscriptions(MemberID,PlanID,StartDate,EndDate,Status) OUTPUT INSERTED.SubscriptionID VALUES(@MemberID,@PlanID,@StartDate,DATEADD(day,@Days,@StartDate),'Active'); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_CancelSubscription @SubscriptionID int AS BEGIN SET NOCOUNT ON; UPDATE Subscriptions SET Status='Cancelled' WHERE SubscriptionID=@SubscriptionID AND Status='Active'; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAllSubscriptions AS BEGIN SET NOCOUNT ON; SELECT s.SubscriptionID,s.MemberID,m.FullName MemberName,s.PlanID,p.PlanName,s.StartDate,s.EndDate,s.Status,CASE WHEN s.EndDate<CONVERT(date,GETDATE()) THEN 'Expired' ELSE s.Status END DisplayStatus FROM Subscriptions s JOIN Members m ON m.MemberID=s.MemberID JOIN Plans p ON p.PlanID=s.PlanID ORDER BY s.SubscriptionID DESC; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetMemberSubscriptions @MemberID int AS BEGIN SET NOCOUNT ON; SELECT * FROM Subscriptions WHERE MemberID=@MemberID ORDER BY StartDate DESC; END;
GO