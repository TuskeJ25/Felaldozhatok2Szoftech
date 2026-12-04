using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Application.Abstractions;

public interface IAdminService
{
    IReadOnlyList<Specialty> GetAllSpecialties();
    OperationResult AddSpecialty(string id, string name, string description, bool isActive = true);
    OperationResult UpdateSpecialty(string specialtyId, string name, string description);
    OperationResult DeactivateSpecialty(string specialtyId);

    IReadOnlyList<Psychologist> GetAllPsychologists();
    OperationResult AddPsychologist(
        string id,
        string name,
        string email,
        string? phone,
        IEnumerable<string> specializationIds,
        bool isActive = true);
    OperationResult UpdatePsychologist(
        string psychologistId,
        string name,
        string email,
        string? phone,
        IEnumerable<string> specializationIds);
    OperationResult DeactivatePsychologist(string psychologistId);
}
