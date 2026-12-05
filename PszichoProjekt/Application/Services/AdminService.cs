using System;
using System.Collections.Generic;
using System.Text;

using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;
namespace PszichoProjekt.Application.Services;

public sealed class AdminService : IAdminService
{
    private readonly IConsultationStore _store;

    public AdminService(IConsultationStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public IReadOnlyList<Specialty> GetAllSpecialties() => _store.Specialties;

    public OperationResult AddSpecialty(string id, string name, string description, bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(id))
            return new OperationResult(false, "A szakterület azonosítója nem lehet üres.");

        if (string.IsNullOrWhiteSpace(name))
            return new OperationResult(false, "A szakterület neve nem lehet üres.");

        var normalizedId = id.Trim();
        if (_store.Specialties.Any(s => string.Equals(s.Id, normalizedId, StringComparison.OrdinalIgnoreCase)))
            return new OperationResult(false, $"Már létezik szakterület '{normalizedId}' azonosítóval.");

        var specialty = new Specialty(
            normalizedId,
            name.Trim(),
            description?.Trim() ?? string.Empty,
            isActive);

        _store.AddSpecialty(specialty);
        return new OperationResult(true, $"A(z) '{specialty.Name}' szakterület felvéve.");
    }

    public OperationResult UpdateSpecialty(string specialtyId, string name, string description)
    {
        var specialty = FindSpecialty(specialtyId);
        if (specialty is null)
            return new OperationResult(false, $"Nem található szakterület: '{specialtyId}'.");

        if (string.IsNullOrWhiteSpace(name))
            return new OperationResult(false, "A szakterület neve nem lehet üres.");

        specialty.Name = name.Trim();
        specialty.Description = description?.Trim() ?? string.Empty;
        return new OperationResult(true, $"A(z) '{specialty.Id}' szakterület adatai frissítve.");
    }

    public OperationResult DeactivateSpecialty(string specialtyId)
    {
        var specialty = FindSpecialty(specialtyId);
        if (specialty is null)
            return new OperationResult(false, $"Nem található szakterület: '{specialtyId}'.");

        if (!specialty.IsActive)
            return new OperationResult(true, $"A(z) '{specialty.Name}' szakterület már inaktív.");

        // Ha egy aktív pszichológusnak ez volt az egyetlen aktív szakterülete, tiltjuk az inaktiválást
        foreach (var psy in _store.Psychologists.Where(p => p.IsActive))
        {
            var assignedActiveSpecialties = psy.SpecializationIds
                .Select(sid => _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, sid, StringComparison.OrdinalIgnoreCase)))
                .Where(s => s is not null && s.IsActive && !string.Equals(s.Id, specialty.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();

            bool hasThisSpecialty = psy.SpecializationIds.Any(
                sid => string.Equals(sid, specialty.Id, StringComparison.OrdinalIgnoreCase));

            if (hasThisSpecialty && assignedActiveSpecialties.Count == 0)
            {
                return new OperationResult(
                    false,
                    $"A(z) '{specialty.Name}' szakterület nem inaktiválható, mert '{psy.Name}' aktív pszichológusnak ez az egyetlen aktív szakterülete.");
            }
        }

        specialty.IsActive = false;
        return new OperationResult(true, $"A(z) '{specialty.Name}' szakterület inaktiválva lett.");
    }

    public IReadOnlyList<Psychologist> GetAllPsychologists() => _store.Psychologists;

    public OperationResult AddPsychologist(
        string id,
        string name,
        string email,
        string? phone,
        IEnumerable<string> specializationIds,
        bool isActive = true)
    {
        if (string.IsNullOrWhiteSpace(id))
            return new OperationResult(false, "A pszichológus azonosítója nem lehet üres.");

        if (string.IsNullOrWhiteSpace(name))
            return new OperationResult(false, "A pszichológus neve nem lehet üres.");

        if (string.IsNullOrWhiteSpace(email))
            return new OperationResult(false, "A pszichológus email címe nem lehet üres.");

        var normalizedId = id.Trim();
        if (_store.Psychologists.Any(p => string.Equals(p.Id, normalizedId, StringComparison.OrdinalIgnoreCase)))
            return new OperationResult(false, $"Már létezik pszichológus '{normalizedId}' azonosítóval.");

        var validation = ValidateAndNormalizeSpecialties(specializationIds, isActive);
        if (!validation.Success)
            return new OperationResult(false, validation.ErrorMessage!);

        var psychologist = new Psychologist(
            normalizedId,
            name.Trim(),
            email.Trim(),
            string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            validation.ResolvedIds!,
            isActive);

        _store.AddPsychologist(psychologist);
        return new OperationResult(true, $"'{psychologist.Name}' pszichológus felvéve.");
    }

    public OperationResult UpdatePsychologist(
        string psychologistId,
        string name,
        string email,
        string? phone,
        IEnumerable<string> specializationIds)
    {
        var psychologist = FindPsychologist(psychologistId);
        if (psychologist is null)
            return new OperationResult(false, $"Nem található pszichológus: '{psychologistId}'.");

        if (string.IsNullOrWhiteSpace(name))
            return new OperationResult(false, "A pszichológus neve nem lehet üres.");

        if (string.IsNullOrWhiteSpace(email))
            return new OperationResult(false, "A pszichológus email címe nem lehet üres.");

        var validation = ValidateAndNormalizeSpecialties(specializationIds, psychologist.IsActive);
        if (!validation.Success)
            return new OperationResult(false, validation.ErrorMessage!);

        psychologist.Name = name.Trim();
        psychologist.Email = email.Trim();
        psychologist.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

        psychologist.SpecializationIds.Clear();
        psychologist.SpecializationIds.AddRange(validation.ResolvedIds!);

        return new OperationResult(true, $"'{psychologist.Name}' pszichológus adatai módosítva.");
    }

    public OperationResult DeactivatePsychologist(string psychologistId)
    {
        var psychologist = FindPsychologist(psychologistId);
        if (psychologist is null)
            return new OperationResult(false, $"Nem található pszichológus: '{psychologistId}'.");

        if (!psychologist.IsActive)
            return new OperationResult(true, $"'{psychologist.Name}' már inaktív.");

        psychologist.IsActive = false;
        return new OperationResult(true, $"'{psychologist.Name}' pszichológus inaktiválva lett. Korábbi idősávjai és foglalásai megmaradtak.");
    }

    private (bool Success, List<string>? ResolvedIds, string? ErrorMessage) ValidateAndNormalizeSpecialties(
        IEnumerable<string> specializationIds,
        bool requireActiveSpecialty)
    {
        var rawList = specializationIds?.ToList() ?? [];
        if (rawList.Count == 0)
            return (false, null, "Legalább egy szakterületet meg kell adni.");

        var resolved = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var rawId in rawList)
        {
            if (string.IsNullOrWhiteSpace(rawId))
                return (false, null, "Üres szakterület-azonosító nem megengedett.");

            var spec = FindSpecialty(rawId.Trim());
            if (spec is null)
                return (false, null, $"Nem létező szakterület: '{rawId.Trim()}'.");

            if (seen.Add(spec.Id))
                resolved.Add(spec.Id);
        }

        if (requireActiveSpecialty && !resolved.Any(id => FindSpecialty(id)!.IsActive))
            return (false, null, "Aktív pszichológushoz legalább egy aktív szakterületnek kell tartoznia.");

        return (true, resolved, null);
    }

    private Specialty? FindSpecialty(string id) =>
        _store.Specialties.FirstOrDefault(s => string.Equals(s.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));

    private Psychologist? FindPsychologist(string id) =>
        _store.Psychologists.FirstOrDefault(p => string.Equals(p.Id, id?.Trim(), StringComparison.OrdinalIgnoreCase));
}
