using System;
using System.Collections.Generic;
using System.Data;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Dtos;
using GymManagement.Models.Enum;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class PaymentRepository : IPaymentRepository
{
    public List<PaymentListItem> GetAll()
    {
        var list = new List<PaymentListItem>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetAllPayments", conn);

        conn.Open();
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new PaymentListItem
            {
                PaymentID = r.GetInt32(0),
                SubscriptionID = r.GetInt32(1),
                MemberName = r.GetString(2),
                Amount = r.GetDecimal(3),
                PaymentDate = r.GetDateTime(4),
                PaymentMethod = Enum.Parse<PaymentMethod>(r.GetString(5), ignoreCase: true),
                UserID = r.GetInt32(6),
                UserName = r.GetString(7)
            });
        }

        return list;
    }

    public List<Payment> GetBySubscriptionId(int subscriptionId)
    {
        var list = new List<Payment>();

        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_GetPaymentsBySubscription", conn);

        cmd.Parameters.Add("@SubscriptionID", SqlDbType.Int).Value = subscriptionId;

        conn.Open();
        using var r = cmd.ExecuteReader();

        while (r.Read())
        {
            list.Add(new Payment
            {
                PaymentID = r.GetInt32(0),
                SubscriptionID = r.GetInt32(1),
                Amount = r.GetDecimal(2),
                PaymentDate = r.GetDateTime(3),
                PaymentMethod = Enum.Parse<PaymentMethod>(r.GetString(4), ignoreCase: true),
                UserID = r.GetInt32(5)
            });
        }

        return list;
    }

    public int Add(Payment p)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_AddPayment", conn);

        cmd.Parameters.Add("@SubscriptionID", SqlDbType.Int).Value = p.SubscriptionID;
        cmd.Parameters.Add("@Amount", SqlDbType.Decimal).Value = p.Amount;
        cmd.Parameters["@Amount"].Precision = 12;
        cmd.Parameters["@Amount"].Scale = 2;
        cmd.Parameters.Add("@PaymentDate", SqlDbType.Date).Value = p.PaymentDate.Date;
        cmd.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 10).Value = p.PaymentMethod.ToString();
        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = p.UserID;

        var outId = new SqlParameter("@NewPaymentID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };

        cmd.Parameters.Add(outId);

        conn.Open();
        cmd.ExecuteNonQuery();

        return (int)outId.Value;
    }
}
