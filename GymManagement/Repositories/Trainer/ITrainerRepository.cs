using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Repositories;

public interface ITrainerRepository
{
    List<Trainer> GetAll(string? search = null);
    int Add(Trainer t);
    void Update(Trainer t);
    void Delete(int trainerId);
}