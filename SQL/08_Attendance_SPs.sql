USE GymDB;
GO
CREATE OR ALTER PROCEDURE dbo.sp_CheckIn @MemberID int AS
BEGIN SET NOCOUNT ON; IF NOT EXISTS(SELECT 1 FROM Subscriptions WHERE MemberID=@MemberID AND Status='Active' AND EndDate>=CONVERT(date,GETDATE())) THROW 50011,'Member has no active non-expired subscription.',1; INSERT Attendance(MemberID) VALUES(@MemberID); END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_GetTodayAttendance AS BEGIN SET NOCOUNT ON; SELECT a.AttendanceID,a.MemberID,m.FullName,a.CheckInTime FROM Attendance a JOIN Members m ON m.MemberID=a.MemberID WHERE CONVERT(date,a.CheckInTime)=CONVERT(date,GETDATE()) ORDER BY a.CheckInTime DESC; END;
GO