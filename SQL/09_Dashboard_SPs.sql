USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetDashboardStats AS BEGIN SET NOCOUNT ON; SELECT (SELECT COUNT(*) FROM Members WHERE IsActive=1) MembersCount,(SELECT COUNT(*) FROM Plans WHERE IsActive=1) PlansCount,(SELECT COUNT(*) FROM Subscriptions WHERE Status='Active' AND EndDate>=CONVERT(date,GETDATE())) ActiveSubscriptions,(SELECT COALESCE(SUM(Amount),0) FROM Payments WHERE YEAR(PaymentDate)=YEAR(GETDATE()) AND MONTH(PaymentDate)=MONTH(GETDATE())) MonthlyRevenue; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetExpiringSubscriptions @Days int AS BEGIN SET NOCOUNT ON; SELECT s.SubscriptionID,m.FullName,p.PlanName,s.EndDate,DATEDIFF(day,CONVERT(date,GETDATE()),s.EndDate) DaysLeft FROM Subscriptions s JOIN Members m ON m.MemberID=s.MemberID JOIN Plans p ON p.PlanID=s.PlanID WHERE s.Status='Active' AND s.EndDate>=CONVERT(date,GETDATE()) AND s.EndDate<=DATEADD(day,@Days,CONVERT(date,GETDATE())) ORDER BY s.EndDate; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetMonthlyRevenue @Year int AS BEGIN SET NOCOUNT ON; SELECT MONTH(PaymentDate) [Month],SUM(Amount) Revenue FROM Payments WHERE YEAR(PaymentDate)=@Year GROUP BY MONTH(PaymentDate) ORDER BY [Month]; END;
GO