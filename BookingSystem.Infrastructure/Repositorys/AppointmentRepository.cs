using BookingSystem.Core.DTO.AppointmentDto.Entities;
using BookingSystem.Core.Interfaces;
using BookingSystem.Infrastructure.DB;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositorys
{
    public class AppointmentRepository: IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasConflictAsync(int providerId, DateTime start, DateTime end)
        {
            var result= await _context.Appointments.AnyAsync(a =>
                a.ProviderId == providerId &&
                a.StartTime < end &&
                start < a.EndTime
                );
            return  result;
        }

        public async Task AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
