using System;
using System.Collections.Generic;
using System.Text;

using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities;

public sealed class WaitingListEntry
{
    public WaitingListEntry(
        string id,
        string clientId,
        string? psychologistId,
        string? specializationId,
        DateOnly preferredStartDate,
        DateOnly preferredEndDate,
        DateTime createdAt,
        WaitingListStatus status)
    {
        Id = id;
        ClientId = clientId;
        PsychologistId = psychologistId;
        SpecializationId = specializationId;
        PreferredStartDate = preferredStartDate;
        PreferredEndDate = preferredEndDate;
        CreatedAt = createdAt;
        Status = status;
    }

    public string Id { get; }
    public string ClientId { get; }
    public string? PsychologistId { get; }
    public string? SpecializationId { get; }
    public DateOnly PreferredStartDate { get; }
    public DateOnly PreferredEndDate { get; }
    public DateTime CreatedAt { get; }
    public WaitingListStatus Status { get; set; }
}
