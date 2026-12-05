using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IMemberRepository
{
    List<Member> GetAll(string? search = null);
    int Add(Member m);
    void Update(Member m);
    void Delete(int memberId);
}
