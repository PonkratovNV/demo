using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Models
{
    public class User
    {
        public int Id { get; set; }

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }

    }
}
