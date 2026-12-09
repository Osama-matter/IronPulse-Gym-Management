using System;
using System.Data;
using GymManagement.Data;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    public DataTable GetToday()
    {
        var table = new DataTable();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetTodayAttendance", conn);

        conn.Open();
        using var r = cmd.ExecuteReader();
        table.Load(r);

        return table;
    }

    public void CheckIn(int memberId)
    {
        RunWithMember("dbo.sp_CheckIn", memberId);
    }

    public void CheckOut(int memberId)
    {
        RunWithMember("dbo.sp_CheckOut", memberId);
    }

    private static void RunWithMember(string procName, int memberId)
    {
        try
        {
            using var conn = Db.Create();
            using var cmd = Db.Proc(procName, conn);
            cmd.Parameters.AddWithValue("@MemberID", memberId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}