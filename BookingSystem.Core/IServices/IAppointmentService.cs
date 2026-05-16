using BookingSystem.Core.DTO.AppointmentDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Core.IServices
{
    public interface IAppointmentService
    {
        Task<string> CreateAsync(int userId, CreateAppointmentDto dto);
    }
}
