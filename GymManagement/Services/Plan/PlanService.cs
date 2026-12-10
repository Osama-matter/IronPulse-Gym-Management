using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class PlanService : IPlanService
{
    private readonly IPlanRepository _repository;

    public PlanService(IPlanRepository repository) => _repository = repository;

    public List<Plan> GetAll() => _repository.GetAll();
}
