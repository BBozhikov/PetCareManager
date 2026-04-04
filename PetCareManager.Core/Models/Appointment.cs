using System;
using System.Collections.Generic;
using System.Text;
using PetCareManager.Core.Enums;

namespace PetCareManager.Core.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Reason { get; set; }
        public string? VetName { get; set; }
        public AppointmentStatus Status { get; set; }
    }
}
