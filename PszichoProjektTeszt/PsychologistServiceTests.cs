using PszichoProjekt.Application.Services;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PszichoProjektTeszt
{
    [TestClass]
    public class PsychologistServiceTests
    {
        private FakeStore _store = null!;
        private FakeClock _clock = null!;
        private PsychologistService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _store = new FakeStore();
            _clock = new FakeClock();
            _service = new PsychologistService(_store, _clock);
        }

        [TestMethod]
        //Test case: Időpont létrehozása érvényes adatokkal
        public void CreateTimeSlot()
        {
            // Arrange
            _clock.Now = new DateTime(2026, 11, 1, 8, 0, 0);

            _store.PsychologistsList.Add(new Psychologist(
                "PSY01", "Dr. Szabó Ilona", "szabo.ilona@praxis.hu",
                null, new List<string> { "SPEC01", "SPEC02" }, true));

            _store.SpecialtiesList.Add(new Specialty(
                "SPEC01", "Kognitív viselkedésterápia",
                "Szorongásos és depressziós zavarok kezelése", true));

            _store.TimeSlotsList.Add(new TimeSlot(
                "SLOT101", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 10, 0, 0), 50,
                ConsultationType.Personal, 18000));

            // Act
            var result = _service.CreateTimeSlot(
                "SLOT102", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 12, 0, 0), 50,
                ConsultationType.Personal, 18000);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(2, _store.TimeSlotsList.Count);
            var created = _store.TimeSlotsList.Single(s => s.Id == "SLOT102");
            Assert.AreEqual("PSY01", created.PsychologistId);
            Assert.IsTrue(created.IsActive);
        }

        [TestMethod]
        //Test case: Időpont deaktiválása, ha az aktív és a pszichológus saját időpontja
        public void DeactivateTimeSlot()
        {
            // Arrange
            var slot = new TimeSlot(
                "SLOT101", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 10, 0, 0), 50,
                ConsultationType.Personal, 18000);
            _store.TimeSlotsList.Add(slot);

            // Act
            var result = _service.DeactivateTimeSlot("PSY01", "SLOT101");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.IsFalse(slot.IsActive);
        }

        [TestMethod]
        //Test case: Foglalás lezárása konzultáció után, ha a foglalás státusza "Confirmed"
        public void CloseBookingAfterConsultation()
        {
            // Arrange
            _clock.Now = new DateTime(2026, 11, 10, 12, 0, 0);

            _store.TimeSlotsList.Add(new TimeSlot(
                "SLOT101", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 10, 0, 0), 50,
                ConsultationType.Personal, 18000));

            var booking = new Booking(
                "BOOK501", "SLOT101", "CLI01",
                new DateTime(2026, 10, 22, 14, 0, 0), 18000,
                BookingStatus.Confirmed);
            _store.BookingsList.Add(booking);

            // Act
            var result = _service.CloseBookingAfterConsultation(
                "PSY01", "BOOK501", BookingStatus.Completed);

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(BookingStatus.Completed, booking.Status);
        }
    }
}
