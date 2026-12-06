using PszichoProjekt.Application.Services;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PszichoProjektTeszt
{
    [TestClass]
    public class ClientServiceTests
    {
        private FakeStore _store = null!;
        private FakeClock _clock = null!;
        private ClientService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _store = new FakeStore();
            _clock = new FakeClock();
            _service = new ClientService(_store, _clock);

            _store.ClientsList.Add(new Client(
                "CLI01", "Horváth Tamás", "tamas.horvath@example.com", "+36301234567"));

            _store.PsychologistsList.Add(new Psychologist(
                "PSY01", "Dr. Szabó Ilona", "szabo.ilona@praxis.hu",
                null, new List<string> { "SPEC01", "SPEC02" }, true));

            _store.SpecialtiesList.Add(new Specialty(
                "SPEC01", "Kognitív viselkedésterápia",
                "Szorongásos és depressziós zavarok kezelése", true));
        }

        [TestMethod]
        //Test case: Szabad aktív időpont foglalása
        public void BookSlot()
        {
            // Arrange
            _clock.Now = new DateTime(2026, 11, 1, 8, 0, 0);

            _store.TimeSlotsList.Add(new TimeSlot(
                "SLOT101", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 10, 0, 0), 50,
                ConsultationType.Personal, 18000));

            // Act
            var result = _service.BookSlot("BOOK501", "CLI01", "SLOT101");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, _store.BookingsList.Count);

            var booking = _store.BookingsList[0];
            Assert.AreEqual("BOOK501", booking.Id);
            Assert.AreEqual("SLOT101", booking.SlotId);
            Assert.AreEqual("CLI01", booking.ClientId);
            Assert.AreEqual(18000m, booking.BookedPrice);
            Assert.AreEqual(BookingStatus.Confirmed, booking.Status);
        }

        [TestMethod]
        //Test case: Foglalás lemondása több mint 24 órával a foglalás előtt
        public void CancelBooking()
        {
            // Arrange
            _clock.Now = new DateTime(2026, 11, 1, 8, 0, 0);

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
            var result = _service.CancelBooking("CLI01", "BOOK501");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(BookingStatus.Cancelled, booking.Status);
            Assert.AreEqual(_clock.Now, booking.CancelledAt);
            Assert.AreEqual(true, booking.CancelledWithinFreeWindow);
        }

        [TestMethod]
        //Test case: Érvényes adatokkal történő várólista csatlakozás
        public void JoinWaitingList()
        {
            // Arrange
            _clock.Now = new DateTime(2026, 10, 20, 9, 30, 0);

            // Act
            var result = _service.JoinWaitingList(
                "WAIT01",
                "CLI01",
                "PSY01",
                null,
                new DateOnly(2026, 11, 1),
                new DateOnly(2026, 11, 15));

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, _store.WaitingListList.Count);

            var entry = _store.WaitingListList[0];
            Assert.AreEqual("WAIT01", entry.Id);
            Assert.AreEqual("CLI01", entry.ClientId);
            Assert.AreEqual("PSY01", entry.PsychologistId);
            Assert.AreEqual(WaitingListStatus.Active, entry.Status);
        }
    }
}
