using Microsoft.VisualStudio.TestTools.UnitTesting;
using PszichoProjekt.Application.Services;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace PszichoProjektTeszt
{
    [TestClass]
    public class LoadTests
    {
        private FakeStore _store = null!;
        private FakeClock _clock = null!;

        [TestInitialize]
        public void Setup()
        {
            _store = new FakeStore();
            _clock = new FakeClock();
        }

        [TestMethod]
        // Test case: Szabad idősávok keresése nagy adatmennyiségre (2000 idősáv, ebből 1000 foglalt)
        public void SearchAvailableSlots()
        {
            // Arrange
            const int slotCount = 2000;

            _clock.Now = new DateTime(2026, 10, 1, 8, 0, 0);

            _store.SpecialtiesList.Add(new Specialty(
                "SPEC01", "Kognitív viselkedésterápia",
                "Szorongásos és depressziós zavarok kezelése", true));
            _store.PsychologistsList.Add(new Psychologist(
                "PSY01", "Dr. Szabó Ilona", "szabo.ilona@praxis.hu",
                null, new List<string> { "SPEC01" }, true));

            var start = new DateTime(2026, 11, 1, 8, 0, 0);

            for (int i = 0; i < slotCount; i++)
            {
                var slotId = $"SLOT{i:0000}";
                _store.TimeSlotsList.Add(new TimeSlot(
                    slotId, "PSY01", "SPEC01",
                    start.AddHours(i), 50,
                    ConsultationType.Personal, 18000));

                // Az első 1000 idősáv foglalt
                if (i < 1000)
                {
                    _store.BookingsList.Add(new Booking(
                        $"BOOK{i:0000}", slotId, "CLI01",
                        new DateTime(2026, 9, 20, 9, 0, 0), 18000,
                        BookingStatus.Confirmed));
                }
            }

            var service = new ClientService(_store, _clock);

            // Act
            var stopwatch = Stopwatch.StartNew();
            var results = service.SearchAvailableSlots(null, null, null);
            stopwatch.Stop();

            // Assert: helyesség
            Assert.AreEqual(1000, results.Count);
            Assert.AreEqual("SLOT1000", results[0].SlotId); // időrendben az első szabad

            // Assert: teljesítmény
            Assert.IsTrue(
                stopwatch.ElapsedMilliseconds < 5000,
                $"A keresés túl lassú: {stopwatch.ElapsedMilliseconds} ms.");
        }
    }
}