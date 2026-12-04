using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Application.Models;

public sealed record OperationResult(bool Success, string Message);

public sealed record AvailableSlotItem(
    string SlotId,
    string PsychologistId,
    string PsychologistName,
    string SpecializationId,
    string SpecializationName,
    DateTime StartTime,
    int DurationMinutes,
    ConsultationType Type,
    decimal Price);

public sealed record PsychologistUtilizationItem(
    string PsychologistId,
    string PsychologistName,
    int BookedMinutes,
    int TotalOfferedMinutes,
    double? UtilizationPercentage)
{
    public bool IsInterpretable => UtilizationPercentage.HasValue;
}

public sealed record SpecialtyDemandItem(
    string SpecializationId,
    string SpecializationName,
    int BookingCount);

public sealed record PeriodStatisticsReport(
    DateOnly FromDate,
    DateOnly ToDate,
    IReadOnlyList<PsychologistUtilizationItem> PsychologistsUtilization,
    IReadOnlyList<SpecialtyDemandItem> TopSpecialties);
