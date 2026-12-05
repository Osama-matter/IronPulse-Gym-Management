USE GymManagement;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Login @Username nvarchar(50),@Password nvarchar(255) AS
BEGIN SET NOCOUNT ON; IF NULLIF(LTRIM(RTRIM(@Username)),'') IS NULL OR NULLIF(@Password,'') IS NULL THROW 50001,'Username and password are required.',1; SELECT UserID,Username,FullName FROM dbo.Users WHERE Username=@Username AND [Password]=@Password; END;
GO