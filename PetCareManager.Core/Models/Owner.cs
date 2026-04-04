using System;
using System.Collections.Generic;
using System.Text;

namespace PetCareManager.Core.Models
{
    public class Owner
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Phone { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

    }
}
