using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjekt.Application.Abstractions
{
    internal interface IConsultationStore
    {
        IReadOnlyList<Specialty> Specialties { get; }
        IReadOnlyList<Psychologist> Psychologists { get; }
        IReadOnlyList<Client> Clients { get; }
        IReadOnlyList<TimeSlot> TimeSlots { get; }
        IReadOnlyList<Booking> Bookings { get; }
        IReadOnlyList<WaitingListEntry> WaitingList { get; }

        void Initialize(LoadedConsultationData data);

        void AddSpecialty(Specialty specialty);
        void AddPsychologist(Psychologist psychologist);
        void AddTimeSlot(TimeSlot timeSlot);
        void AddBooking(Booking booking);
        void AddWaitingListEntry(WaitingListEntry entry);
        void RemoveWaitingListEntry(string entryId);
    }
}
