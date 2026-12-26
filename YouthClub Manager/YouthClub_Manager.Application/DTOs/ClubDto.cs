using System;
using System.Collections.Generic;
using System.Text;

namespace YouthClub_Manager.Application.DTOs
{
    public class ClubDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? ShortName { get; set; }

        public string? City { get; set; }

        public string? Email { get; set; }

        public bool IsActive { get; set; }
    }
}
