using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Repositories;

public interface IPlanRepository
{
    List<Plan> GetAll();
}
