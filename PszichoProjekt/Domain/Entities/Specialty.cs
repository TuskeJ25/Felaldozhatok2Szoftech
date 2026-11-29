using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities
{
    public sealed class Specialty
    {
        public Specialty(string id, string name, string description, bool isActive)
        {
            Id = id;
            Name = name;
            Description = description;
            IsActive = isActive;
        }

        public string Id { get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
