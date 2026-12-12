using System.Collections.Generic;

namespace GymManagement.Repositories.Dashboard;

internal interface IDashboardRepository
{
    DashboardStats GetStats();
    List<ExpiringSubscription> GetExpiringSubscriptions(int days = 7);
    List<MonthlyRevenue> GetMonthlyRevenue(int year);
}
