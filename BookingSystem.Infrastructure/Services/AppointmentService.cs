using BookingSystem.Core.DTO.AppointmentDto;
using BookingSystem.Core.DTO.AppointmentDto.Entities;
using BookingSystem.Core.Interfaces;
using BookingSystem.Infrastructure.DB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookingSystem.Infrastructure.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly AppDbContext _context;
    private readonly IAppointmentRepository _repo;

    public AppointmentService(AppDbContext context, IAppointmentRepository repo)
    {
        _context = context;
        _repo = repo;
    }

    public async Task<string> CreateAsync(int userId, CreateAppointmentDto dto)
    {
        // 1. Get Service
        var service = await _context.Services
            .FirstOrDefaultAsync(x => x.Id == dto.ServiceId);

        if (service == null)
            return "Service not found";

        // 2. Calculate End Time
        var endTime = dto.StartTime.AddMinutes(service.DurationInMinutes);

        // 3. Get Availability
        var availability = await _context.Availabilities.FirstOrDefaultAsync(a =>
            a.ProviderId == service.ProviderId &&
            a.DayOfWeek == dto.StartTime.DayOfWeek
        );

        if (availability == null)
            return "Provider not available on this day";

        // 4. Check Working Hours
        if (dto.StartTime.TimeOfDay < availability.StartTime ||
            endTime.TimeOfDay > availability.EndTime)
            return "Outside working hours";

        // 5. Check Conflict
        var conflict = await _repo.HasConflictAsync(service.ProviderId, dto.StartTime, endTime);

        if (conflict)
            return "Time slot already booked";

        // 6. Create Appointment
        var appointment = new Appointment
        {
            UserId = userId,
            ProviderId = service.ProviderId,
            ServiceId = service.Id,
            StartTime = dto.StartTime,
            EndTime = endTime,
            Status = "Pending"
        };

        await _repo.AddAsync(appointment);
        await _repo.SaveAsync();

        return "Appointment created successfully";
    }
  }
}

