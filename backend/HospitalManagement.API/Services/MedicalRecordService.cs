using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.Data;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Services
{
    public interface IMedicalRecordService
    {
        Task<IEnumerable<MedicalRecordDto>> GetAllAsync();
        Task<IEnumerable<MedicalRecordDto>> GetByPatientAsync(int patientId);
        Task<MedicalRecordDto> CreateAsync(CreateMedicalRecordDto dto);
        Task<MedicalRecordDto?> UpdateAsync(int id, UpdateMedicalRecordDto dto);
    }

    public class MedicalRecordService : IMedicalRecordService
    {
        private readonly HospitalDbContext _context;

        public MedicalRecordService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetAllAsync()
        {
            return await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .OrderByDescending(mr => mr.RecordDate)
                .Select(mr => MapToDto(mr))
                .ToListAsync();
        }

        public async Task<IEnumerable<MedicalRecordDto>> GetByPatientAsync(int patientId)
        {
            return await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .Where(mr => mr.Appointment!.PatientId == patientId)
                .OrderByDescending(mr => mr.RecordDate)
                .Select(mr => MapToDto(mr))
                .ToListAsync();
        }

        public async Task<MedicalRecordDto> CreateAsync(CreateMedicalRecordDto dto)
        {
            var record = new MedicalRecord
            {
                AppointmentId = dto.AppointmentId,
                Diagnosis = dto.Diagnosis,
                Treatment = dto.Treatment,
                Prescription = dto.Prescription,
                RecordDate = DateTime.UtcNow
            };

            _context.MedicalRecords.Add(record);
            await _context.SaveChangesAsync();

            await _context.Entry(record).Reference(r => r.Appointment).LoadAsync();
            if (record.Appointment != null)
            {
                await _context.Entry(record.Appointment).Reference(a => a.Patient).LoadAsync();
                await _context.Entry(record.Appointment).Reference(a => a.Doctor).LoadAsync();
            }

            return MapToDto(record);
        }

        public async Task<MedicalRecordDto?> UpdateAsync(int id, UpdateMedicalRecordDto dto)
        {
            var record = await _context.MedicalRecords
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(mr => mr.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .FirstOrDefaultAsync(mr => mr.RecordId == id);

            if (record == null) return null;

            record.Diagnosis = dto.Diagnosis;
            record.Treatment = dto.Treatment;
            record.Prescription = dto.Prescription;

            await _context.SaveChangesAsync();
            return MapToDto(record);
        }

        private static MedicalRecordDto MapToDto(MedicalRecord record)
        {
            return new MedicalRecordDto
            {
                RecordId = record.RecordId,
                AppointmentId = record.AppointmentId,
                PatientName = record.Appointment?.Patient?.PatientName ?? "",
                DoctorName = record.Appointment?.Doctor?.DoctorName ?? "",
                AppointmentDate = record.Appointment?.AppointmentDate ?? DateTime.MinValue,
                Diagnosis = record.Diagnosis,
                Treatment = record.Treatment,
                Prescription = record.Prescription,
                RecordDate = record.RecordDate
            };
        }
    }
}
