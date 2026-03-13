export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  role: string;
  expiration: string;
}

export interface RegisterRequest {
  username: string;
  password: string;
  confirmPassword: string;
  email?: string;
  fullName?: string;
}

export interface RegisterResponse {
  success: boolean;
  message: string;
  username?: string;
}

export interface Patient {
  patientId: number;
  patientName: string;
  gender: string;
  dateOfBirth: string;
  phone: string;
  email?: string;
  address?: string;
  registrationDate: string;
}

export interface CreatePatient {
  patientName: string;
  gender: string;
  dateOfBirth: string;
  phone: string;
  email?: string;
  address?: string;
}

export interface Doctor {
  doctorId: number;
  doctorName: string;
  specializationId: number;
  specializationName: string;
  phone: string;
  email?: string;
  experienceYears: number;
}

export interface CreateDoctor {
  doctorName: string;
  specializationId: number;
  phone: string;
  email?: string;
  experienceYears: number;
}

export interface Specialization {
  specializationId: number;
  specializationName: string;
}

export interface Appointment {
  appointmentId: number;
  patientId: number;
  patientName: string;
  doctorId: number;
  doctorName: string;
  appointmentDate: string;
  appointmentTime: string;
  status: string;
  createdAt: string;
}

export interface CreateAppointment {
  patientId: number;
  doctorId: number;
  appointmentDate: string;
  appointmentTime: string;
}

export interface MedicalRecord {
  recordId: number;
  appointmentId: number;
  patientName: string;
  doctorName: string;
  appointmentDate: string;
  diagnosis: string;
  treatment?: string;
  prescription?: string;
  recordDate: string;
}

export interface CreateMedicalRecord {
  appointmentId: number;
  diagnosis: string;
  treatment?: string;
  prescription?: string;
}

export interface Bill {
  billId: number;
  appointmentId: number;
  patientName: string;
  doctorName: string;
  appointmentDate: string;
  totalAmount: number;
  paymentStatus: string;
  billDate: string;
}

export interface CreateBill {
  appointmentId: number;
  totalAmount: number;
}

export interface Dashboard {
  totalPatients: number;
  totalDoctors: number;
  totalAppointments: number;
  todaysAppointments: number;
  totalRevenue: number;
  pendingBills: number;
}

export interface ChartDataPoint {
  label: string;
  value: number;
}

export interface DashboardChartData {
  monthlyProfit: ChartDataPoint[];
  appointmentsPerDay: ChartDataPoint[];
  patientRegistrationGrowth: ChartDataPoint[];
}
