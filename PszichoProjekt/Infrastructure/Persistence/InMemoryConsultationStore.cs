using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Domain.Entities;
namespace PszichoProjekt.Infrastructure.Persistence;

public sealed class InMemoryConsultationStore : IConsultationStore
{
    private readonly List<Specialty> _specialties = [];
    private readonly List<Psychologist> _psychologists = [];
    private readonly List<Client> _clients = [];
    private readonly List<TimeSlot> _timeSlots = [];
    private readonly List<Booking> _bookings = [];
    private readonly List<WaitingListEntry> _waitingList = [];

    public IReadOnlyList<Specialty> Specialties => _specialties;
    public IReadOnlyList<Psychologist> Psychologists => _psychologists;
    public IReadOnlyList<Client> Clients => _clients;
    public IReadOnlyList<TimeSlot> TimeSlots => _timeSlots;
    public IReadOnlyList<Booking> Bookings => _bookings;
    public IReadOnlyList<WaitingListEntry> WaitingList => _waitingList;

    public void Initialize(LoadedConsultationData data)
    {
        ArgumentNullException.ThrowIfNull(data);

        _specialties.Clear();
        _psychologists.Clear();
        _clients.Clear();
        _timeSlots.Clear();
        _bookings.Clear();
        _waitingList.Clear();

        _specialties.AddRange(data.Specialties);
        _psychologists.AddRange(data.Psychologists);
        _clients.AddRange(data.Clients);
        _timeSlots.AddRange(data.TimeSlots);
        _bookings.AddRange(data.Bookings);
        _waitingList.AddRange(data.WaitingList);
    }

    public void AddSpecialty(Specialty specialty)
    {
        ArgumentNullException.ThrowIfNull(specialty);
        _specialties.Add(specialty);
    }

    public void AddPsychologist(Psychologist psychologist)
    {
        ArgumentNullException.ThrowIfNull(psychologist);
        _psychologists.Add(psychologist);
    }

    public void AddTimeSlot(TimeSlot timeSlot)
    {
        ArgumentNullException.ThrowIfNull(timeSlot);
        _timeSlots.Add(timeSlot);
    }

    public void AddBooking(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);
        _bookings.Add(booking);
    }

    public void AddWaitingListEntry(WaitingListEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        _waitingList.Add(entry);
    }

    public void RemoveWaitingListEntry(string entryId)
    {
        var index = _waitingList.FindIndex(w => string.Equals(w.Id, entryId, StringComparison.OrdinalIgnoreCase));
        if (index >= 0)
        {
            _waitingList.RemoveAt(index);
        }
    }
}
