using System;
using System.Collections.Generic;
using System.Data;
using GymManagement.Data;
using GymManagement.Models;
using GymManagement.Models.Enum;
using Microsoft.Data.SqlClient;

namespace GymManagement.Repositories;

public class MemberRepository : IMemberRepository
{
    private const string DuplicatePhoneMsg = "رقم التليفون ده مسجل لعضو تاني";

    public List<Member> GetAll(string? search = null)
    {
        var list = new List<Member>();
        bool hasSearch = !string.IsNullOrWhiteSpace(search);

        using var conn = Db.Create();
        using var cmd = Db.Proc(hasSearch ? "dbo.sp_SearchMembers" : "dbo.sp_GetAllMembers", conn);
        if (hasSearch)
        {
            cmd.Parameters.AddWithValue("@Search", search!.Trim());
        }

        conn.Open();
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Member
            {
                MemberID = r.GetInt32(0),
                FullName = r.GetString(1),
                Phone = r.GetString(2),
                Gender = System.Enum.Parse<Gender>(r.GetString(3), ignoreCase: true),
                Email = r.IsDBNull(4) ? null : r.GetString(4),
                BirthDate = r.GetDateTime(5),
                Address = r.IsDBNull(6) ? null : r.GetString(6),
                JoinDate = r.GetDateTime(7),
                IsActive = r.GetBoolean(8)
            });
        }

        return list;
    }

    public int Add(Member m)
    {
        try
        {
            using var conn = Db.Create();
            using var cmd = Db.Proc("dbo.sp_AddMember", conn);
            cmd.Parameters.AddWithValue("@FullName", m.FullName);
            cmd.Parameters.AddWithValue("@Phone", m.Phone);
            cmd.Parameters.AddWithValue("@Gender", m.Gender.ToString());
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(m.Email) ? DBNull.Value : m.Email.Trim());
            cmd.Parameters.AddWithValue("@BirthDate", m.BirthDate.Date);
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(m.Address) ? DBNull.Value : m.Address.Trim());
            cmd.Parameters.AddWithValue("@JoinDate", m.JoinDate.Date);
            cmd.Parameters.AddWithValue("@IsActive", m.IsActive);

            var outId = new SqlParameter("@NewMemberID", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(outId);

            conn.Open();
            cmd.ExecuteNonQuery();
            return (int)outId.Value;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new InvalidOperationException(DuplicatePhoneMsg);
        }
    }

    public void Update(Member m)
    {
        try
        {
            using var conn = Db.Create();
            using var cmd = Db.Proc("dbo.sp_UpdateMember", conn);
            cmd.Parameters.AddWithValue("@MemberID", m.MemberID);
            cmd.Parameters.AddWithValue("@FullName", m.FullName);
            cmd.Parameters.AddWithValue("@Phone", m.Phone);
            cmd.Parameters.AddWithValue("@Gender", m.Gender.ToString());
            cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(m.Email) ? DBNull.Value : m.Email.Trim());
            cmd.Parameters.AddWithValue("@BirthDate", m.BirthDate.Date);
            cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(m.Address) ? DBNull.Value : m.Address.Trim());
            cmd.Parameters.AddWithValue("@IsActive", m.IsActive);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        {
            throw new InvalidOperationException(DuplicatePhoneMsg);
        }
    }

    public void Delete(int memberId)
    {
        using var conn = Db.Create();
        using var cmd = Db.Proc("dbo.sp_DeleteMember", conn);
        cmd.Parameters.AddWithValue("@MemberID", memberId);
        conn.Open();
        cmd.ExecuteNonQuery();
    }
}
