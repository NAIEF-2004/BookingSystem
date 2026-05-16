using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Core.DTO.AppointmentDto
{
    public class CreateAppointmentDto
    {
        public int ServiceId { get; set; }
        public DateTime StartTime { get; set; }
    }
}
