using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.Data;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Services
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync();
        Task<DoctorDto?> GetByIdAsync(int id);
        Task<IEnumerable<DoctorDto>> GetBySpecializationAsync(int specializationId);
        Task<DoctorDto> CreateAsync(CreateDoctorDto dto);
        Task<DoctorDto?> UpdateAsync(int id, UpdateDoctorDto dto);
        Task<bool> DeleteAsync(int id);
        Task<int> GetCountAsync();
        Task<IEnumerable<SpecializationDto>> GetSpecializationsAsync();
    }

    public class DoctorService : IDoctorService
    {
        private readonly HospitalDbContext _context;

        public DoctorService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync()
        {
            return await _context.Doctors
                .Include(d => d.Specialization)
                .OrderBy(d => d.DoctorName)
                .Select(d => MapToDto(d))
                .ToListAsync();
        }

        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialization)
                .FirstOrDefaultAsync(d => d.DoctorId == id);
            return doctor == null ? null : MapToDto(doctor);
        }

        public async Task<IEnumerable<DoctorDto>> GetBySpecializationAsync(int specializationId)
        {
            return await _context.Doctors
                .Include(d => d.Specialization)
                .Where(d => d.SpecializationId == specializationId)
                .Select(d => MapToDto(d))
                .ToListAsync();
        }

        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto)
        {
            var doctor = new Doctor
            {
                DoctorName = dto.DoctorName,
                SpecializationId = dto.SpecializationId,
                Phone = dto.Phone,
                Email = dto.Email,
                ExperienceYears = dto.ExperienceYears
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            // Reload with specialization
            await _context.Entry(doctor).Reference(d => d.Specialization).LoadAsync();
            return MapToDto(doctor);
        }

        public async Task<DoctorDto?> UpdateAsync(int id, UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialization)
                .FirstOrDefaultAsync(d => d.DoctorId == id);
            if (doctor == null) return null;

            doctor.DoctorName = dto.DoctorName;
            doctor.SpecializationId = dto.SpecializationId;
            doctor.Phone = dto.Phone;
            doctor.Email = dto.Email;
            doctor.ExperienceYears = dto.ExperienceYears;

            await _context.SaveChangesAsync();
            await _context.Entry(doctor).Reference(d => d.Specialization).LoadAsync();
            return MapToDto(doctor);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return false;

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetCountAsync()
        {
            return await _context.Doctors.CountAsync();
        }

        public async Task<IEnumerable<SpecializationDto>> GetSpecializationsAsync()
        {
            return await _context.Specializations
                .OrderBy(s => s.SpecializationName)
                .Select(s => new SpecializationDto
                {
                    SpecializationId = s.SpecializationId,
                    SpecializationName = s.SpecializationName
                })
                .ToListAsync();
        }

        private static DoctorDto MapToDto(Doctor doctor)
        {
            return new DoctorDto
            {
                DoctorId = doctor.DoctorId,
                DoctorName = doctor.DoctorName,
                SpecializationId = doctor.SpecializationId,
                SpecializationName = doctor.Specialization?.SpecializationName ?? "",
                Phone = doctor.Phone,
                Email = doctor.Email,
                ExperienceYears = doctor.ExperienceYears
            };
        }
    }
}
