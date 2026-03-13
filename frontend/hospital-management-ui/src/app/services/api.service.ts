import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Patient, CreatePatient, Doctor, CreateDoctor, Specialization, Appointment, CreateAppointment, MedicalRecord, CreateMedicalRecord, Bill, CreateBill, Dashboard, DashboardChartData } from '../models/models';

const BASE = 'http://localhost:5226/api';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  // Dashboard
  getDashboard(): Observable<Dashboard> {
    return this.http.get<Dashboard>(`${BASE}/dashboard`);
  }
  
  getDashboardCharts(): Observable<DashboardChartData> {
    return this.http.get<DashboardChartData>(`${BASE}/dashboard/charts`);
  }

  // Patients
  getPatients(): Observable<Patient[]> {
    return this.http.get<Patient[]>(`${BASE}/patients`);
  }
  getPatient(id: number): Observable<Patient> {
    return this.http.get<Patient>(`${BASE}/patients/${id}`);
  }
  createPatient(patient: CreatePatient): Observable<Patient> {
    return this.http.post<Patient>(`${BASE}/patients`, patient);
  }
  updatePatient(id: number, patient: CreatePatient): Observable<Patient> {
    return this.http.put<Patient>(`${BASE}/patients/${id}`, patient);
  }
  deletePatient(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE}/patients/${id}`);
  }

  // Doctors
  getDoctors(): Observable<Doctor[]> {
    return this.http.get<Doctor[]>(`${BASE}/doctors`);
  }
  getDoctor(id: number): Observable<Doctor> {
    return this.http.get<Doctor>(`${BASE}/doctors/${id}`);
  }
  getDoctorsBySpecialization(specId: number): Observable<Doctor[]> {
    return this.http.get<Doctor[]>(`${BASE}/doctors/specialization/${specId}`);
  }
  getSpecializations(): Observable<Specialization[]> {
    return this.http.get<Specialization[]>(`${BASE}/doctors/specializations`);
  }
  createDoctor(doctor: CreateDoctor): Observable<Doctor> {
    return this.http.post<Doctor>(`${BASE}/doctors`, doctor);
  }
  updateDoctor(id: number, doctor: CreateDoctor): Observable<Doctor> {
    return this.http.put<Doctor>(`${BASE}/doctors/${id}`, doctor);
  }
  deleteDoctor(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE}/doctors/${id}`);
  }

  // Appointments
  getAppointments(): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${BASE}/appointments`);
  }
  getAppointmentsByDoctor(doctorId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${BASE}/appointments/doctor/${doctorId}`);
  }
  getAppointmentsByPatient(patientId: number): Observable<Appointment[]> {
    return this.http.get<Appointment[]>(`${BASE}/appointments/patient/${patientId}`);
  }
  createAppointment(appointment: CreateAppointment): Observable<Appointment> {
    return this.http.post<Appointment>(`${BASE}/appointments`, appointment);
  }
  cancelAppointment(id: number): Observable<any> {
    return this.http.put(`${BASE}/appointments/${id}/cancel`, {});
  }

  // Medical Records
  getMedicalRecords(): Observable<MedicalRecord[]> {
    return this.http.get<MedicalRecord[]>(`${BASE}/medicalrecords`);
  }
  getMedicalRecordsByPatient(patientId: number): Observable<MedicalRecord[]> {
    return this.http.get<MedicalRecord[]>(`${BASE}/medicalrecords/patient/${patientId}`);
  }
  createMedicalRecord(record: CreateMedicalRecord): Observable<MedicalRecord> {
    return this.http.post<MedicalRecord>(`${BASE}/medicalrecords`, record);
  }

  // Bills
  getBills(): Observable<Bill[]> {
    return this.http.get<Bill[]>(`${BASE}/bills`);
  }
  getBillsByPatient(patientId: number): Observable<Bill[]> {
    return this.http.get<Bill[]>(`${BASE}/bills/patient/${patientId}`);
  }
  createBill(bill: CreateBill): Observable<Bill> {
    return this.http.post<Bill>(`${BASE}/bills`, bill);
  }
  updateBillStatus(id: number, paymentStatus: string): Observable<Bill> {
    return this.http.put<Bill>(`${BASE}/bills/${id}/status`, { paymentStatus });
  }
}
