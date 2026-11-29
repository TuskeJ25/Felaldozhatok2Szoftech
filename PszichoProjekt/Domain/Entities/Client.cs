using System;
using System.Collections.Generic;
using System.Text;
using PszichoProjekt.Domain.Enums;

namespace PszichoProjekt.Domain.Entities
{
    public sealed class Client
    {
        public Client(string id, string name, string email, string? phone)
        {
            Id = id;
            Name = name;
            Email = email;
            Phone = phone;
        }

        public string Id { get; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
    }
}
