using HospitalManagement.API.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.API.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
        Task<DashboardChartDataDto> GetChartDataAsync();
    }

    public class DashboardService : IDashboardService
    {
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        private readonly IBillService _billService;
        private readonly Data.HospitalDbContext _context;

        public DashboardService(
            IPatientService patientService,
            IDoctorService doctorService,
            IAppointmentService appointmentService,
            IBillService billService,
            Data.HospitalDbContext context)
        {
            _patientService = patientService;
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _billService = billService;
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            return new DashboardDto
            {
                TotalPatients = await _patientService.GetCountAsync(),
                TotalDoctors = await _doctorService.GetCountAsync(),
                TotalAppointments = await _appointmentService.GetCountAsync(),
                TodaysAppointments = await _appointmentService.GetTodaysCountAsync(),
                TotalRevenue = await _billService.GetTotalRevenueAsync(),
                PendingBills = await _billService.GetPendingCountAsync()
            };
        }

        public async Task<DashboardChartDataDto> GetChartDataAsync()
        {
            var result = new DashboardChartDataDto();

            // 1. Monthly Profit (Revenue) for the last 6 months
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var billsData = await _context.Bills
                .Where(b => b.PaymentStatus == "Paid" && b.BillDate >= sixMonthsAgo)
                .ToListAsync();

            var profitGrouped = billsData
                .GroupBy(b => new { b.BillDate.Year, b.BillDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartDataPointDto
                {
                    Label = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Value = g.Sum(b => b.TotalAmount)
                })
                .ToList();
            result.MonthlyProfit = profitGrouped;

            // 2. Appointments Per Day for the last 7 days
            var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
            var appointmentsData = await _context.Appointments
                .Where(a => a.AppointmentDate >= sevenDaysAgo)
                .ToListAsync();

            var apptsGrouped = appointmentsData
                .GroupBy(a => a.AppointmentDate.Date)
                .OrderBy(g => g.Key)
                .Select(g => new ChartDataPointDto
                {
                    Label = g.Key.ToString("yyyy-MM-dd"),
                    Value = g.Count()
                })
                .ToList();
            result.AppointmentsPerDay = apptsGrouped;

            // 3. Patient Registration Growth for the last 6 months
            var patientsData = await _context.Patients
                .Where(p => p.RegistrationDate >= sixMonthsAgo)
                .ToListAsync();

            var registrationsGrouped = patientsData
                .GroupBy(p => new { p.RegistrationDate.Year, p.RegistrationDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartDataPointDto
                {
                    Label = $"{g.Key.Year}-{g.Key.Month:D2}",
                    Value = g.Count()
                })
                .ToList();
            result.PatientRegistrationGrowth = registrationsGrouped;

            return result;
        }
    }
}
