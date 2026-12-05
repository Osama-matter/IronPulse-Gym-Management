USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetAllMembers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MemberID,
        FullName,
        Phone,
        Gender,
        Email,
        BirthDate,
        Address,
        JoinDate,
        IsActive
    FROM dbo.Members
    WHERE IsActive = 1
    ORDER BY MemberID DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_SearchMembers
    @Search nvarchar(120)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        MemberID,
        FullName,
        Phone,
        Gender,
        Email,
        BirthDate,
        Address,
        JoinDate,
        IsActive
    FROM dbo.Members
    WHERE IsActive = 1
      AND (
            FullName LIKE N'%' + @Search + N'%'
            OR Phone LIKE N'%' + @Search + N'%'
            OR Email LIKE N'%' + @Search + N'%'
            OR CAST(MemberID AS nvarchar(20)) LIKE N'%' + @Search + N'%'
          )
    ORDER BY FullName;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_AddMember
    @FullName    nvarchar(120),
    @Phone       nvarchar(30),
    @Gender      nvarchar(10),
    @Email       nvarchar(150) = NULL,
    @BirthDate   date,
    @Address     nvarchar(250) = NULL,
    @JoinDate    date,
    @IsActive    bit = 1,
    @NewMemberID int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Members (FullName, Phone, Gender, Email, BirthDate, Address, JoinDate, IsActive)
    VALUES (@FullName, @Phone, @Gender, @Email, @BirthDate, @Address, @JoinDate, @IsActive);

    SET @NewMemberID = SCOPE_IDENTITY();
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_UpdateMember
    @MemberID  int,
    @FullName  nvarchar(120),
    @Phone     nvarchar(30),
    @Gender    nvarchar(10),
    @Email     nvarchar(150) = NULL,
    @BirthDate date,
    @Address   nvarchar(250) = NULL,
    @IsActive  bit = 1
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Members
    SET FullName  = @FullName,
        Phone     = @Phone,
        Gender    = @Gender,
        Email     = @Email,
        BirthDate = @BirthDate,
        Address   = @Address,
        IsActive  = @IsActive
    WHERE MemberID = @MemberID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_DeleteMember
    @MemberID int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Subscriptions
        SET Status = 'Cancelled'
        WHERE MemberID = @MemberID
          AND Status = 'Active';

        UPDATE dbo.Members
        SET IsActive = 0
        WHERE MemberID = @MemberID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
