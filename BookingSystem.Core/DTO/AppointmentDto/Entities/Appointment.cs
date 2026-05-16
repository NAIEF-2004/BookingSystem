using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BookingSystem.Core.DTO.AppointmentDto.Entities
{
    public class Appointment
    {
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }
        
        public User User { get; set; } = null!;

        [ForeignKey("Provider")]
        public int ProviderId { get; set; }
        
        public User Provider { get; set; } = null!;

        [ForeignKey("Service")]
        public int ServiceId { get; set; }
        
        public Service Service { get; set; } = null!;

        [Required(ErrorMessage = "Start time is required")]
        public DateTime StartTime { get; set; }
        
        [Required(ErrorMessage = "End time is required")]
        public DateTime EndTime { get; set; }

        [Required(ErrorMessage = "Status is required")]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";
    }
}
