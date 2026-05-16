using BookingSystem.Core.DTO.AppointmentDto.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Core.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<bool> HasConflictAsync(int providerId, DateTime start, DateTime end);
        Task AddAsync(Appointment appointment);
        Task SaveAsync();
    }
}
