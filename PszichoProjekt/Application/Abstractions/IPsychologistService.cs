using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Application.Abstractions;

public interface IPsychologistService
{
    IReadOnlyList<Specialty> GetActiveAssignedSpecialties(string psychologistId);
    IReadOnlyList<TimeSlot> GetPsychologistTimeSlots(string psychologistId);
    IReadOnlyList<Booking> GetActiveBookingsForPsychologist(string psychologistId);

    OperationResult CreateTimeSlot(
        string slotId,
        string psychologistId,
        string specializationId,
        DateTime startTime,
        int durationMinutes,
        ConsultationType type,
        decimal price);

    OperationResult DeactivateTimeSlot(string psychologistId, string slotId);

    OperationResult CloseBookingAfterConsultation(
        string psychologistId,
        string bookingId,
        BookingStatus finalStatus);
}
