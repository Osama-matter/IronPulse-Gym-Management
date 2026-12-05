USE GymManagement;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CheckIn
    @MemberID int
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Subscriptions
        WHERE MemberID = @MemberID
          AND Status = 'Active'
          AND EndDate >= CONVERT(date, GETDATE())
    )
        THROW 50011, 'Member has no active non-expired subscription.', 1;

    IF EXISTS (
        SELECT 1
        FROM dbo.Attendance
        WHERE MemberID = @MemberID
          AND CONVERT(date, CheckInTime) = CONVERT(date, GETDATE())
          AND CheckOutTime IS NULL
    )
        THROW 50015, 'Member is already checked in.', 1;

    INSERT INTO dbo.Attendance (MemberID)
    VALUES (@MemberID);
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_CheckOut
    @MemberID int
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @AttendanceID int;
    SELECT TOP 1 @AttendanceID = AttendanceID
    FROM dbo.Attendance
    WHERE MemberID = @MemberID
      AND CheckOutTime IS NULL
    ORDER BY CheckInTime DESC;

    IF @AttendanceID IS NULL
        THROW 50016, 'No active check-in found for this member.', 1;

    UPDATE dbo.Attendance
    SET CheckOutTime = SYSDATETIME()
    WHERE AttendanceID = @AttendanceID;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_GetTodayAttendance
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AttendanceID,
        a.MemberID,
        m.FullName,
        a.CheckInTime,
        a.CheckOutTime,
        CASE WHEN a.CheckOutTime IS NULL THEN 'In Gym' ELSE 'Checked Out' END AS Status
    FROM dbo.Attendance a
    JOIN dbo.Members m ON m.MemberID = a.MemberID
    WHERE CONVERT(date, a.CheckInTime) = CONVERT(date, GETDATE())
    ORDER BY a.CheckInTime DESC;
END;
GO
