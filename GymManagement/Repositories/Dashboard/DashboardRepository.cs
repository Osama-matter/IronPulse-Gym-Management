using System;
using System.Collections.Generic;
using GymManagement.Data;

namespace GymManagement.Repositories.Dashboard;

internal class DashboardRepository : IDashboardRepository
{
    public DashboardStats GetStats()
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetDashboardStats", conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
            return new DashboardStats();

        return new DashboardStats
        {
            MembersCount = Convert.ToInt32(reader["MembersCount"]),
            PlansCount = Convert.ToInt32(reader["PlansCount"]),
            ActiveSubscriptions = Convert.ToInt32(reader["ActiveSubscriptions"]),
            ExpiringCount = Convert.ToInt32(reader["ExpiringCount"]),
            MonthlyRevenue = Convert.ToDecimal(reader["MonthlyRevenue"]),
            TodayCheckIns = Convert.ToInt32(reader["TodayCheckIns"]),
            InGymCount = Convert.ToInt32(reader["InGymCount"])
        };
    }

    public List<ExpiringSubscription> GetExpiringSubscriptions(int days = 7)
    {
        var subscriptions = new List<ExpiringSubscription>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetExpiringSubscriptions", conn);
        cmd.Parameters.AddWithValue("@Days", days);

        conn.Open();
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            subscriptions.Add(new ExpiringSubscription
            {
                SubscriptionID = Convert.ToInt32(reader["SubscriptionID"]),
                MemberID = Convert.ToInt32(reader["MemberID"]),
                FullName = Convert.ToString(reader["FullName"]) ?? string.Empty,
                PlanName = Convert.ToString(reader["PlanName"]) ?? string.Empty,
                EndDate = Convert.ToDateTime(reader["EndDate"]),
                DaysLeft = Convert.ToInt32(reader["DaysLeft"])
            });
        }

        return subscriptions;
    }

    public List<MonthlyRevenue> GetMonthlyRevenue(int year)
    {
        var revenue = new List<MonthlyRevenue>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetMonthlyRevenue", conn);
        cmd.Parameters.AddWithValue("@Year", year);

        conn.Open();
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            revenue.Add(new MonthlyRevenue
            {
                Year = year,
                Month = Convert.ToInt32(reader["Month"]),
                Revenue = Convert.ToDecimal(reader["Revenue"])
            });
        }

        return revenue;
    }
}

internal class DashboardStats
{
    public int MembersCount { get; set; }
    public int PlansCount { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int ExpiringCount { get; set; }
    public decimal MonthlyRevenue { get; set; }
    public int TodayCheckIns { get; set; }
    public int InGymCount { get; set; }
}

internal class ExpiringSubscription
{
    public int SubscriptionID { get; set; }
    public int MemberID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public DateTime EndDate { get; set; }
    public int DaysLeft { get; set; }
}

internal class MonthlyRevenue
{
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal Revenue { get; set; }
}
