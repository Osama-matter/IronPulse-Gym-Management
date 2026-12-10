using System.Collections.Generic;
using GymManagement.Data;
using GymManagement.Models;

namespace GymManagement.Repositories;

public class PlanRepository : IPlanRepository
{
    public List<Plan> GetAll()
    {
        var plans = new List<Plan>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetAllPlans", conn);

        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            plans.Add(new Plan
            {
                PlanID = reader.GetInt32(0),
                PlanName = reader.GetString(1),
                DurationDays = reader.GetInt32(2),
                Price = reader.GetDecimal(3),
                Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                IsActive = reader.GetBoolean(5)
            });
        }

        return plans;
    }
}
