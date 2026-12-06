using PszichoProjekt.Application.Services;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PszichoProjektTeszt
{
    [TestClass]
    public class StatisticsServiceTests
    {
        private FakeStore _store = null!;
        private StatisticsService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _store = new FakeStore();
            _service = new StatisticsService(_store);
        }

        [TestMethod]
        // Test case: Statisztikai jelentés generálása adott időszakra
        public void GeneratePeriodReport()
        {
            // Arrange
            _store.PsychologistsList.Add(new Psychologist(
                "PSY01", "Dr. Szabó Ilona", "szabo.ilona@praxis.hu",
                null, new List<string> { "SPEC01", "SPEC02" }, true));

            _store.SpecialtiesList.Add(new Specialty(
                "SPEC01", "Kognitív viselkedésterápia",
                "Szorongásos és depressziós zavarok kezelése", true));
            _store.SpecialtiesList.Add(new Specialty(
                "SPEC02", "Család- és párterápia",
                "Kapcsolati és családi konfliktusok rendezése", true));

            // Két 50 perces idősáv, az egyik foglalt
            _store.TimeSlotsList.Add(new TimeSlot(
                "SLOT101", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 10, 0, 0), 50,
                ConsultationType.Personal, 18000));
            _store.TimeSlotsList.Add(new TimeSlot(
                "SLOT102", "PSY01", "SPEC01",
                new DateTime(2026, 11, 10, 12, 0, 0), 50,
                ConsultationType.Personal, 18000));

            _store.BookingsList.Add(new Booking(
                "BOOK501", "SLOT101", "CLI01",
                new DateTime(2026, 10, 22, 14, 0, 0), 18000,
                BookingStatus.Confirmed));

            // Act
            var report = _service.GeneratePeriodReport(
                new DateOnly(2026, 11, 1),
                new DateOnly(2026, 11, 30));

            // Assert: kihasználtság
            Assert.AreEqual(1, report.PsychologistsUtilization.Count);
            var utilization = report.PsychologistsUtilization[0];
            Assert.AreEqual("PSY01", utilization.PsychologistId);
            Assert.AreEqual(50, utilization.BookedMinutes);
            Assert.AreEqual(100, utilization.TotalOfferedMinutes);
            Assert.AreEqual(50.0, utilization.UtilizationPercentage);

            // Assert: legkeresettebb szakterület
            Assert.AreEqual("SPEC01", report.TopSpecialties[0].SpecializationId);
            Assert.AreEqual(1, report.TopSpecialties[0].BookingCount);
            Assert.AreEqual(0, report.TopSpecialties[1].BookingCount);
        }
    }
}
