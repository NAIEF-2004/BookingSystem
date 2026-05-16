using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BookingSystem.Core.DTO.AppointmentDto.Entities
{
    public class Availability
    {
        public int Id { get; set; }
        
        [ForeignKey("Provider")]
        public int ProviderId { get; set; }
        
        public User Provider { get; set; } = null!;

        [Required(ErrorMessage = "Day of week is required")]
        public DayOfWeek DayOfWeek { get; set; }
        
        [Required(ErrorMessage = "Start time is required")]
        public TimeSpan StartTime { get; set; }
        
        [Required(ErrorMessage = "End time is required")]
        public TimeSpan EndTime { get; set; }
    }
}
