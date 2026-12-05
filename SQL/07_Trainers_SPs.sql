USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_AddTrainer @FullName nvarchar(120),@Phone nvarchar(30),@Specialty nvarchar(100),@Salary decimal(12,2) AS BEGIN SET NOCOUNT ON; INSERT Trainers(FullName,Phone,Specialty,Salary) VALUES(@FullName,@Phone,@Specialty,@Salary); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_UpdateTrainer @TrainerID int,@FullName nvarchar(120),@Phone nvarchar(30),@Specialty nvarchar(100),@Salary decimal(12,2) AS BEGIN SET NOCOUNT ON; UPDATE Trainers SET FullName=@FullName,Phone=@Phone,Specialty=@Specialty,Salary=@Salary WHERE TrainerID=@TrainerID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DeleteTrainer @TrainerID int AS BEGIN SET NOCOUNT ON; UPDATE Trainers SET IsActive=0 WHERE TrainerID=@TrainerID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAllTrainers AS BEGIN SET NOCOUNT ON; SELECT * FROM Trainers WHERE IsActive=1 ORDER BY TrainerID DESC; END;
GO