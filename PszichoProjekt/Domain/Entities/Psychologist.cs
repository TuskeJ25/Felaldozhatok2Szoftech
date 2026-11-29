using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities
{
    public sealed class Psychologist
    {
        public Psychologist(
            string id,
            string name,
            string email,
            string? phone,
            IEnumerable<string> specializationIds,
            bool isActive)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
            SpecializationIds = specializationIds.ToList();
            IsActive = isActive;
        }

        public string Id { get; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public List<string> SpecializationIds { get; }
        public bool IsActive { get; set; }
    }
}
