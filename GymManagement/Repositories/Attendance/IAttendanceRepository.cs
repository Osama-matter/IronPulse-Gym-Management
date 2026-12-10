using System.Data;

namespace GymManagement.Repositories;

public interface IAttendanceRepository
{
    DataTable GetToday();
    void CheckIn(int memberId);
    void CheckOut(int memberId);    
}