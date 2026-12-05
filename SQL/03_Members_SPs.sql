USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_AddMember @FullName nvarchar(120),@Phone nvarchar(30),@Gender nvarchar(10),@JoinDate date AS
BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM Members WHERE Phone=@Phone) THROW 50002,'Phone already exists.',1; INSERT Members(FullName,Phone,Gender,JoinDate) VALUES(@FullName,@Phone,@Gender,@JoinDate); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_UpdateMember @MemberID int,@FullName nvarchar(120),@Phone nvarchar(30),@Gender nvarchar(10),@JoinDate date AS
BEGIN SET NOCOUNT ON; IF EXISTS(SELECT 1 FROM Members WHERE Phone=@Phone AND MemberID<>@MemberID) THROW 50003,'Phone already exists.',1; UPDATE Members SET FullName=@FullName,Phone=@Phone,Gender=@Gender,JoinDate=@JoinDate WHERE MemberID=@MemberID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_DeleteMember @MemberID int AS BEGIN SET NOCOUNT ON; UPDATE Members SET IsActive=0 WHERE MemberID=@MemberID; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetAllMembers AS BEGIN SET NOCOUNT ON; SELECT MemberID,FullName,Phone,Gender,JoinDate,IsActive FROM Members WHERE IsActive=1 ORDER BY MemberID DESC; END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_SearchMembers @Search nvarchar(120) AS BEGIN SET NOCOUNT ON; SELECT MemberID,FullName,Phone,Gender,JoinDate,IsActive FROM Members WHERE IsActive=1 AND (FullName LIKE '%'+@Search+'%' OR Phone LIKE '%'+@Search+'%') ORDER BY FullName; END;
GO