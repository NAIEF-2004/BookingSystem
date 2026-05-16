using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BookingSystem.Core.DTO.AppointmentDto.Entities
{
    public class Service
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Service name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be greater than 0")]
        public int DurationInMinutes { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Price must be 0 or greater")]
        public decimal Price { get; set; }

        [ForeignKey("Provider")]
        public int ProviderId { get; set; }
        
        public User Provider { get; set; } = null!;

        public List<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
