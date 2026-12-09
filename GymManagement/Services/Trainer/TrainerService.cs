using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;
using GymManagement.Models;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class TrainerService : ITrainerService
{
    private static readonly Regex EgyptianPhoneRegex = new(@"^01[0125][0-9]{8}$", RegexOptions.Compiled);
    private readonly ITrainerRepository _repo;

    public TrainerService(ITrainerRepository repo) => _repo = repo;

    public List<Trainer> GetAll(string? search = null) => _repo.GetAll(search);

    public int Add(string fullName, string phone, string? email, string specialty, decimal hourlyRate, bool isAvailable = true)
    {
        Validate(fullName, phone, email, specialty, hourlyRate);
        return _repo.Add(new Trainer
        {
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            Specialty = specialty.Trim(),
            HourlyRate = hourlyRate,
            IsAvailable = isAvailable
        });
    }

    public void Update(int id, string fullName, string phone, string? email, string specialty, decimal hourlyRate, bool isAvailable = true)
    {
        if (id <= 0)
            throw new InvalidOperationException("Please select a valid trainer.");

        Validate(fullName, phone, email, specialty, hourlyRate);
        _repo.Update(new Trainer
        {
            TrainerID = id,
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            Specialty = specialty.Trim(),
            HourlyRate = hourlyRate,
            IsAvailable = isAvailable
        });
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Please select a valid trainer.");

        _repo.Delete(id);
    }

    private static void Validate(string fullName, string phone, string? email, string specialty, decimal hourlyRate)
    {
        string trimmedName = fullName?.Trim() ?? string.Empty;
        if (trimmedName.Length < 2 || trimmedName.Length > 120)
            throw new InvalidOperationException("Full name must be between 2 and 120 characters.");

        string trimmedPhone = phone?.Trim() ?? string.Empty;
        if (!EgyptianPhoneRegex.IsMatch(trimmedPhone))
            throw new InvalidOperationException("Phone must be a valid Egyptian mobile number (e.g. 01012345678).");

        if (!string.IsNullOrWhiteSpace(email))
        {
            string trimmedEmail = email.Trim();
            if (trimmedEmail.Length > 150 || !MailAddress.TryCreate(trimmedEmail, out _))
                throw new InvalidOperationException("Email address format is invalid.");
        }

        string trimmedSpecialty = specialty?.Trim() ?? string.Empty;
        if (trimmedSpecialty.Length == 0 || trimmedSpecialty.Length > 100)
            throw new InvalidOperationException("Specialty is required (max 100 characters).");

        if (hourlyRate < 0)
            throw new InvalidOperationException("Hourly rate cannot be negative.");
    }
}