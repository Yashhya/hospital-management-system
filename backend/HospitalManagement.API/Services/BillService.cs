using Microsoft.EntityFrameworkCore;
using HospitalManagement.API.Data;
using HospitalManagement.API.DTOs;
using HospitalManagement.API.Models;

namespace HospitalManagement.API.Services
{
    public interface IBillService
    {
        Task<IEnumerable<BillDto>> GetAllAsync();
        Task<IEnumerable<BillDto>> GetByPatientAsync(int patientId);
        Task<BillDto> CreateAsync(CreateBillDto dto);
        Task<BillDto?> UpdateStatusAsync(int id, UpdateBillStatusDto dto);
        Task<decimal> GetTotalRevenueAsync();
        Task<int> GetPendingCountAsync();
    }

    public class BillService : IBillService
    {
        private readonly HospitalDbContext _context;

        public BillService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BillDto>> GetAllAsync()
        {
            return await _context.Bills
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .OrderByDescending(b => b.BillDate)
                .Select(b => MapToDto(b))
                .ToListAsync();
        }

        public async Task<IEnumerable<BillDto>> GetByPatientAsync(int patientId)
        {
            return await _context.Bills
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .Where(b => b.Appointment!.PatientId == patientId)
                .OrderByDescending(b => b.BillDate)
                .Select(b => MapToDto(b))
                .ToListAsync();
        }

        public async Task<BillDto> CreateAsync(CreateBillDto dto)
        {
            var bill = new Bill
            {
                AppointmentId = dto.AppointmentId,
                TotalAmount = dto.TotalAmount,
                PaymentStatus = "Pending",
                BillDate = DateTime.UtcNow
            };

            _context.Bills.Add(bill);
            await _context.SaveChangesAsync();

            await _context.Entry(bill).Reference(b => b.Appointment).LoadAsync();
            if (bill.Appointment != null)
            {
                await _context.Entry(bill.Appointment).Reference(a => a.Patient).LoadAsync();
                await _context.Entry(bill.Appointment).Reference(a => a.Doctor).LoadAsync();
            }

            return MapToDto(bill);
        }

        public async Task<BillDto?> UpdateStatusAsync(int id, UpdateBillStatusDto dto)
        {
            var bill = await _context.Bills
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Patient)
                .Include(b => b.Appointment)
                    .ThenInclude(a => a!.Doctor)
                .FirstOrDefaultAsync(b => b.BillId == id);

            if (bill == null) return null;

            bill.PaymentStatus = dto.PaymentStatus;
            await _context.SaveChangesAsync();
            return MapToDto(bill);
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _context.Bills
                .Where(b => b.PaymentStatus == "Paid")
                .SumAsync(b => b.TotalAmount);
        }

        public async Task<int> GetPendingCountAsync()
        {
            return await _context.Bills
                .CountAsync(b => b.PaymentStatus == "Pending");
        }

        private static BillDto MapToDto(Bill bill)
        {
            return new BillDto
            {
                BillId = bill.BillId,
                AppointmentId = bill.AppointmentId,
                PatientName = bill.Appointment?.Patient?.PatientName ?? "",
                DoctorName = bill.Appointment?.Doctor?.DoctorName ?? "",
                AppointmentDate = bill.Appointment?.AppointmentDate ?? DateTime.MinValue,
                TotalAmount = bill.TotalAmount,
                PaymentStatus = bill.PaymentStatus,
                BillDate = bill.BillDate
            };
        }
    }
}
