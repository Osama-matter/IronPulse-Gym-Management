using System.Collections.Generic;
using GymManagement.Models;

namespace GymManagement.Services;

public interface ITrainerService
{
    List<Trainer> GetAll(string? search = null);
    int Add(string fullName, string phone, string? email, string specialty, decimal hourlyRate, bool isAvailable = true);
    void Update(int id, string fullName, string phone, string? email, string specialty, decimal hourlyRate, bool isAvailable = true);
    void Delete(int id);
}