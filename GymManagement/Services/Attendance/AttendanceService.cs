using System;
using System.Data;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _repo;

    public AttendanceService(IAttendanceRepository repo) => _repo = repo;

    public DataTable GetToday() => _repo.GetToday();

    public int CheckIn(string memberIdText)
    {
        int memberId = ParseMemberId(memberIdText);
        _repo.CheckIn(memberId);
        return memberId;
    }

    public int CheckOut(string memberIdText)
    {
        int memberId = ParseMemberId(memberIdText);
        _repo.CheckOut(memberId);
        return memberId;
    }

    private static int ParseMemberId(string memberIdText)
    {
        string text = memberIdText?.Trim() ?? string.Empty;

        if (text.StartsWith("MEM-", StringComparison.OrdinalIgnoreCase))
            text = text.Substring(4);

        if (!int.TryParse(text, out int memberId) || memberId <= 0)
            throw new InvalidOperationException("Please enter a valid member ID (e.g. 5 or MEM-5).");

        return memberId;
    }
}