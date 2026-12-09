using System.Data;

namespace GymManagement.Services;

public interface IAttendanceService
{
    DataTable GetToday();
    int CheckIn(string memberIdText);
    int CheckOut(string memberIdText);
}