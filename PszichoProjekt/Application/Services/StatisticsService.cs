using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Application.Services;

public sealed class StatisticsService : IStatisticsService
{
    private readonly IConsultationStore _store;

    public StatisticsService(IConsultationStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public PeriodStatisticsReport GeneratePeriodReport(DateOnly fromDate, DateOnly toDate)
    {
        if (toDate < fromDate)
            (fromDate, toDate) = (toDate, fromDate);

        var slotsInPeriod = _store.TimeSlots
            .Where(t =>
            {
                var slotDate = DateOnly.FromDateTime(t.StartTime);
                return slotDate >= fromDate && slotDate <= toDate;
            })
            .ToList();

        var slotLookup = _store.TimeSlots.ToDictionary(t => t.Id, StringComparer.OrdinalIgnoreCase);

        // 1. Kihasználtság pszichológusonként
        var utilizationList = new List<PsychologistUtilizationItem>();
        foreach (var psy in _store.Psychologists)
        {
            var psySlots = slotsInPeriod
                .Where(t => string.Equals(t.PsychologistId, psy.Id, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalOfferedMinutes = psySlots.Sum(t => t.DurationMinutes);
            var psySlotIds = psySlots.Select(t => t.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);

            int bookedMinutes = _store.Bookings
                .Where(b => b.Status != BookingStatus.Cancelled && psySlotIds.Contains(b.SlotId))
                .Sum(b => slotLookup[b.SlotId].DurationMinutes);

            double? percentage = totalOfferedMinutes > 0
                ? Math.Round((double)bookedMinutes / totalOfferedMinutes * 100.0, 2)
                : null;

            utilizationList.Add(new PsychologistUtilizationItem(
                psy.Id,
                psy.Name,
                bookedMinutes,
                totalOfferedMinutes,
                percentage));
        }

        // 2. Legkeresettebb szakterületek (a lemondott foglalásokat is beleszámítva)
        var bookingsInPeriod = _store.Bookings
            .Where(b =>
            {
                if (!slotLookup.TryGetValue(b.SlotId, out var slot))
                    return false;

                var slotDate = DateOnly.FromDateTime(slot.StartTime);
                return slotDate >= fromDate && slotDate <= toDate;
            })
            .ToList();

        var specialtyCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var booking in bookingsInPeriod)
        {
            var slot = slotLookup[booking.SlotId];
            specialtyCounts[slot.SpecializationId] = specialtyCounts.GetValueOrDefault(slot.SpecializationId) + 1;
        }

        var topSpecialties = _store.Specialties
            .Select(spec => new SpecialtyDemandItem(
                spec.Id,
                spec.Name,
                specialtyCounts.GetValueOrDefault(spec.Id)))
            .OrderByDescending(x => x.BookingCount)
            .ThenBy(x => x.SpecializationName)
            .ToList();

        return new PeriodStatisticsReport(
            fromDate,
            toDate,
            utilizationList,
            topSpecialties);
    }
}
