using System;
using System.Collections.Generic;
using System.Data;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Models.Enum;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class SubscriptionRepository : ISubscriptionRepository
{
    public List<SubscriptionListItem> GetAll()
    {
        var list = new List<SubscriptionListItem>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetAllSubscriptions", conn);

        conn.Open();
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new SubscriptionListItem
            {
                SubscriptionID = r.GetInt32(0),
                MemberID = r.GetInt32(1),
                MemberName = r.GetString(2),
                PlanID = r.GetInt32(3),
                PlanName = r.GetString(4),
                Price = r.GetDecimal(5),
                StartDate = r.GetDateTime(6),
                EndDate = r.GetDateTime(7),
                Status = Enum.Parse<SubscriptionStatus>(r.GetString(8), ignoreCase: true)
            });
        }

        return list;
    }

    public List<SubscriptionListItem> GetByMemberId(int memberId)
    {
        var list = new List<SubscriptionListItem>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetMemberSubscriptions", conn);

        cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;

        conn.Open();
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new SubscriptionListItem
            {
                SubscriptionID = r.GetInt32(0),
                MemberID = r.GetInt32(1),
                PlanID = r.GetInt32(2),
                PlanName = r.GetString(3),
                Price = r.GetDecimal(4),
                StartDate = r.GetDateTime(5),
                EndDate = r.GetDateTime(6),
                Status = Enum.Parse<SubscriptionStatus>(r.GetString(7), ignoreCase: true)
            });
        }

        return list;
    }

    public int Add(Subscription s)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_AddSubscription", conn);

        cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = s.MemberID;
        cmd.Parameters.Add("@PlanID", SqlDbType.Int).Value = s.PlanID;
        cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = s.StartDate.Date;

        conn.Open();

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public int Renew(int subscriptionId, DateTime? startDate = null)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_RenewSubscription", conn);

        cmd.Parameters.Add("@SubscriptionID", SqlDbType.Int).Value = subscriptionId;
        cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.HasValue
            ? startDate.Value.Date
            : DBNull.Value;

        conn.Open();

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Cancel(int subscriptionId)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_CancelSubscription", conn);

        cmd.Parameters.Add("@SubscriptionID", SqlDbType.Int).Value = subscriptionId;

        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
