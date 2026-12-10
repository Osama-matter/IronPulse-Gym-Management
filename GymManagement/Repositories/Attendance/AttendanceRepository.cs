using System;
using System.Data;
using GymManagement.Data;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private const string GetTodayProc = "dbo.usp_GetTodayAttendance";
    private const string CheckInProc = "dbo.usp_CheckIn";
    private const string CheckOutProc = "dbo.usp_CheckOut";

    public DataTable GetToday()
    {
        var table = new DataTable();

        using var conn = Db.Create();
        using var cmd = Db.Proc(GetTodayProc, conn);

        conn.Open();
        using var r = cmd.ExecuteReader();
        table.Load(r);

        return table;
    }

    public void CheckIn(int memberId) => RunWithMember(CheckInProc, memberId);

    public void CheckOut(int memberId) => RunWithMember(CheckOutProc, memberId);

    private static void RunWithMember(string procName, int memberId)
    {
        try
        {
            using var conn = Db.Create();
            using var cmd = Db.Proc(procName, conn);
            cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            // أخطاء الـ THROW بتاعتنا (50011, 50015, 50016) → رسالة للمستخدم
            throw new InvalidOperationException(ex.Message, ex);
        }
    }
}