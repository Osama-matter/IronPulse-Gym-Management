using System;
using System.Collections.Generic;
using GymManagement.Models;
using GymManagement.Models.Enum;

namespace GymManagement.Services;

public interface IMemberService
{
    List<Member> GetAll(string? search = null);
    int Add(string fullName, string phone, Gender gender, string? email, DateTime birthDate, string? address, bool isActive = true);
    void Update(int id, string fullName, string phone, Gender gender, string? email, DateTime birthDate, string? address, bool isActive = true);
    void Delete(int id);
}
