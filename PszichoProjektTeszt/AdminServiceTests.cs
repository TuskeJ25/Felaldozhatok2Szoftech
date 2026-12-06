using PszichoProjekt.Application.Services;
using PszichoProjekt.Domain.Entities;
using PszichoProjekt.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PszichoProjektTeszt
{
    [TestClass]
    public class AdminServiceTests
    {
        private FakeStore _store = null!;
        private AdminService _service = null!;

        [TestInitialize]
        public void Setup()
        {
            _store = new FakeStore();
            _service = new AdminService(_store);
        }

        [TestMethod]
        // Test case: Szakterület hozzáadása
        public void AddSpecialty()
        {
            // Act
            var result = _service.AddSpecialty(
                "SPEC03",
                "Pszichoanalízis",
                "Tudattalan folyamatok feltárása");

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, _store.SpecialtiesList.Count);

            var specialty = _store.SpecialtiesList[0];
            Assert.AreEqual("SPEC03", specialty.Id);
            Assert.AreEqual("Pszichoanalízis", specialty.Name);
            Assert.AreEqual("Tudattalan folyamatok feltárása", specialty.Description);
            Assert.IsTrue(specialty.IsActive);
        }

        [TestMethod]
        // Test case: Pszichológus hozzáadása
        public void AddPsychologist()
        {
            // Arrange: a pszichológushoz létező, aktív szakterület kell
            _store.SpecialtiesList.Add(new Specialty(
                "SPEC01",
                "Kognitív viselkedésterápia",
                "Szorongásos és depressziós zavarok kezelése",
                true));

            // Act
            var result = _service.AddPsychologist(
                "PSY02",
                "Dr. Kovács Béla",
                "kovacs.bela@praxis.hu",
                null,
                new List<string> { "SPEC01" });

            // Assert
            Assert.IsTrue(result.Success);
            Assert.AreEqual(1, _store.PsychologistsList.Count);

            var psychologist = _store.PsychologistsList[0];
            Assert.AreEqual("PSY02", psychologist.Id);
            Assert.AreEqual("Dr. Kovács Béla", psychologist.Name);
            Assert.AreEqual("kovacs.bela@praxis.hu", psychologist.Email);
            Assert.IsTrue(psychologist.IsActive);
            CollectionAssert.AreEqual(new List<string> { "SPEC01" }, psychologist.SpecializationIds.ToList());
        }
    }
}