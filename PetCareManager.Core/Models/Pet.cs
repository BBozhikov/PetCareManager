using System;
using System.Collections.Generic;
using System.Text;
using PetCareManager.Core.Enums;

namespace PetCareManager.Core.Models
{
    public class Pet
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Species Species { get; set; }
        public Gender Gender { get; set; }
        public decimal? Weight { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Notes { get; set; }

    }
}
