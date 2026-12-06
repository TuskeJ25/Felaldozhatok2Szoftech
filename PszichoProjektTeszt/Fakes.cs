using System;
using System.Collections.Generic;
using System.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using PszichoProjekt.Application.Abstractions;
using PszichoProjekt.Application.Models;
using PszichoProjekt.Domain.Entities;

namespace PszichoProjektTeszt
{
    internal class FakeClock : IClock
    {
        public DateTime Now { get; set; }
    }

    internal class FakeStore : IConsultationStore
    {
        public List<Specialty> SpecialtiesList { get; } = new();
        public List<Psychologist> PsychologistsList { get; } = new();
        public List<Client> ClientsList { get; } = new();
        public List<TimeSlot> TimeSlotsList { get; } = new();
        public List<Booking> BookingsList { get; } = new();
        public List<WaitingListEntry> WaitingListList { get; } = new();

        public IReadOnlyList<Specialty> Specialties => SpecialtiesList;
        public IReadOnlyList<Psychologist> Psychologists => PsychologistsList;
        public IReadOnlyList<Client> Clients => ClientsList;
        public IReadOnlyList<TimeSlot> TimeSlots => TimeSlotsList;
        public IReadOnlyList<Booking> Bookings => BookingsList;
        public IReadOnlyList<WaitingListEntry> WaitingList => WaitingListList;

        public void Initialize(LoadedConsultationData data) { }

        public void AddSpecialty(Specialty specialty) => SpecialtiesList.Add(specialty);
        public void AddPsychologist(Psychologist psychologist) => PsychologistsList.Add(psychologist);
        public void AddTimeSlot(TimeSlot timeSlot) => TimeSlotsList.Add(timeSlot);
        public void AddBooking(Booking booking) => BookingsList.Add(booking);
        public void AddWaitingListEntry(WaitingListEntry entry) => WaitingListList.Add(entry);
        public void RemoveWaitingListEntry(string entryId) =>
            WaitingListList.RemoveAll(w => w.Id == entryId);
    }
}
