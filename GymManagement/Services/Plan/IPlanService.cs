using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services;

public interface IPlanService
{
    List<Plan> GetAll();
}
