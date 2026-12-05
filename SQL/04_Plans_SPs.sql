USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_AddPlan @PlanName nvarchar(100),@DurationDays int,@Price decimal(12,2) AS BEGIN SET NOCOUNT ON; IF @DurationDays<=0 OR @Price<=0 THROW 50004,'DurationDays and Price must be greater than zero.',1; INSERT Plans(PlanName,DurationDays,Price) VALUES(@PlanName,@DurationDays,@Price); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_UpdatePlan @PlanID int,@PlanName nvarchar(100),@DurationDays int,@Price decimal(12,2) AS BEGIN SET NOCOUNT ON; IF @DurationDays<=0 OR @Price<=0 THROW 50005,'DurationDays and Price must be greater than zero.',1; UPDATE Plans SET PlanName=@PlanName,DurationDays=@DurationDays,Price=@Price WHERE PlanID=@PlanID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DeletePlan @PlanID int AS BEGIN SET NOCOUNT ON; UPDATE Plans SET IsActive=0 WHERE PlanID=@PlanID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAllPlans AS BEGIN SET NOCOUNT ON; SELECT PlanID,PlanName,DurationDays,Price,IsActive FROM Plans WHERE IsActive=1 ORDER BY PlanID DESC; END;
GO