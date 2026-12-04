using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Application.Abstractions;

public interface IClientService
{
    IReadOnlyList<AvailableSlotItem> SearchAvailableSlots(
        string? specializationId,
        DateOnly? date,
        string? psychologistId);

    OperationResult BookSlot(string bookingId, string clientId, string slotId);

    OperationResult CancelBooking(string clientId, string bookingId);

    OperationResult JoinWaitingList(
        string entryId,
        string clientId,
        string? psychologistId,
        string? specializationId,
        DateOnly preferredStartDate,
        DateOnly preferredEndDate);

    OperationResult CancelWaitingListEntry(string clientId, string entryId);

    IReadOnlyList<Booking> GetClientBookings(string clientId);

    IReadOnlyList<WaitingListEntry> GetClientWaitingList(string clientId);
}
