using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;
using GymManagement.Models;
using GymManagement.Models.Enum;
using GymManagement.Repositories;

namespace GymManagement.Services;

public class MemberService : IMemberService
{
    private static readonly Regex EgyptianPhoneRegex = new(@"^01[0125][0-9]{8}$", RegexOptions.Compiled);
    private readonly IMemberRepository _repo;

    public MemberService(IMemberRepository repo) => _repo = repo;

    public List<Member> GetAll(string? search = null) => _repo.GetAll(search);

    public int Add(string fullName, string phone, Gender gender, string? email, DateTime birthDate, string? address, bool isActive = true)
    {
        Validate(fullName, phone, email, birthDate, address);
        return _repo.Add(new Member
        {
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Gender = gender,
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            BirthDate = birthDate.Date,
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
            JoinDate = DateTime.Today,
            IsActive = isActive
        });
    }

    public void Update(int id, string fullName, string phone, Gender gender, string? email, DateTime birthDate, string? address, bool isActive = true)
    {
        if (id <= 0)
            throw new InvalidOperationException("Please select a valid member.");

        Validate(fullName, phone, email, birthDate, address);
        _repo.Update(new Member
        {
            MemberID = id,
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Gender = gender,
            Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
            BirthDate = birthDate.Date,
            Address = string.IsNullOrWhiteSpace(address) ? null : address.Trim(),
            IsActive = isActive
        });
    }

    public void Delete(int id)
    {
        if (id <= 0)
            throw new InvalidOperationException("Please select a valid member.");

        _repo.Delete(id);
    }

    private static void Validate(string fullName, string phone, string? email, DateTime birthDate, string? address)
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

        if (birthDate.Date > DateTime.Today)
            throw new InvalidOperationException("Birth date cannot be in the future.");

        if (!string.IsNullOrWhiteSpace(address) && address.Trim().Length > 250)
            throw new InvalidOperationException("Address cannot exceed 250 characters.");
    }
}
