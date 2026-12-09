using System;
using System.Collections.Generic;
using System.Data;
using GymManagement.Data;
using GymManagement.Models;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class TrainerRepository : ITrainerRepository
{
    public List<Trainer> GetAll(string? search = null)
    {
        var list = new List<Trainer>();
        bool hasSearch = !string.IsNullOrWhiteSpace(search);

        using var conn = Db.Create();
        using var cmd = Db.Proc(hasSearch ? "dbo.sp_SearchTrainers" : "dbo.sp_GetAllTrainers", conn);
        if (hasSearch)
        {
            cmd.Parameters.AddWithValue("@Search", search!.Trim());
        }

        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Trainer
            {
                TrainerID = r.GetInt32(0),
                FullName = r.GetString(1),
                Phone = r.GetString(2),
                Email = r.IsDBNull(3) ? null : r.GetString(3),
                Specialty = r.GetString(4),
                HourlyRate = r.GetDecimal(5),
                IsAvailable = r.GetBoolean(6),
                IsActive = r.GetBoolean(7)
            });
        }

        return list;
    }

    public int Add(Trainer t)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_AddTrainer", conn);
        AddCommonParams(cmd, t);

        var outId = new SqlParameter("@NewTrainerID", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outId);

        conn.Open();
        cmd.ExecuteNonQuery();
        return (int)outId.Value;
    }

    public void Update(Trainer t)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_UpdateTrainer", conn);
        cmd.Parameters.AddWithValue("@TrainerID", t.TrainerID);
        AddCommonParams(cmd, t);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    public void Delete(int trainerId)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_DeleteTrainer", conn);
        cmd.Parameters.AddWithValue("@TrainerID", trainerId);

        conn.Open();
        cmd.ExecuteNonQuery();
    }

    private static void AddCommonParams(SqlCommand cmd, Trainer t)
    {
        cmd.Parameters.AddWithValue("@FullName", t.FullName.Trim());
        cmd.Parameters.AddWithValue("@Phone", t.Phone.Trim());
        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(t.Email) ? DBNull.Value : t.Email.Trim());
        cmd.Parameters.AddWithValue("@Specialty", t.Specialty.Trim());
        cmd.Parameters.AddWithValue("@HourlyRate", t.HourlyRate);
        cmd.Parameters.AddWithValue("@IsAvailable", t.IsAvailable);
    }
}