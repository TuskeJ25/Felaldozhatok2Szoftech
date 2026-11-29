using System;
using System.Collections.Generic;
using System.Text;

using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities;

public sealed class TimeSlot
{
    public TimeSlot(
        string id,
        string psychologistId,
        string specializationId,
        DateTime startTime,
        int durationMinutes,
        ConsultationType type,
        decimal price,
        bool isActive = true)
    {
        Id = id;
        PsychologistId = psychologistId;
        SpecializationId = specializationId;
        StartTime = startTime;
        DurationMinutes = durationMinutes;
        Type = type;
        Price = price;
        IsActive = isActive;
    }

    public string Id { get; }
    public string PsychologistId { get; }
    public string SpecializationId { get; }
    public DateTime StartTime { get; }
    public int DurationMinutes { get; }
    public ConsultationType Type { get; }
    public decimal Price { get; }
    public bool IsActive { get; set; }

    public DateTime EndTime => StartTime.AddMinutes(DurationMinutes);
}
