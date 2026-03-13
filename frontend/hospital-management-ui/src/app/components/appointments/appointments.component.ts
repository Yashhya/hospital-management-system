import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Appointment, CreateAppointment, Patient, Doctor } from '../../models/models';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './appointments.component.html',
  styleUrl: './appointments.component.css'
})
export class AppointmentsComponent implements OnInit {
  appointments: Appointment[] = [];
  filteredAppointments: Appointment[] = [];
  patients: Patient[] = [];
  doctors: Doctor[] = [];
  searchQuery = '';
  statusFilter = '';
  loading = true;
  showModal = false;

  isAdmin = false;
  patientId: number | null = null;

  form: CreateAppointment = { patientId: 0, doctorId: 0, appointmentDate: '', appointmentTime: '' };

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    this.isAdmin = user?.role === 'Admin';
    this.patientId = this.authService.getPatientId();

    this.loadAppointments();
    if (this.isAdmin) {
      this.apiService.getPatients().subscribe(d => this.patients = d);
    }
    this.apiService.getDoctors().subscribe(d => this.doctors = d);
  }

  loadAppointments(): void {
    this.loading = true;
    const fetchObs = this.isAdmin 
      ? this.apiService.getAppointments() 
      : (this.patientId ? this.apiService.getAppointmentsByPatient(this.patientId) : null);

    if (!fetchObs) {
      this.loading = false;
      return;
    }

    fetchObs.subscribe({
      next: (data) => { this.appointments = data; this.filter(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  filter(): void {
    const q = this.searchQuery.toLowerCase();
    this.filteredAppointments = this.appointments.filter(a => {
      const matchesSearch = a.patientName.toLowerCase().includes(q) || a.doctorName.toLowerCase().includes(q);
      const matchesStatus = !this.statusFilter || a.status === this.statusFilter;
      return matchesSearch && matchesStatus;
    });
  }

  openAdd(): void {
    this.form = { patientId: 0, doctorId: 0, appointmentDate: '', appointmentTime: '' };
    this.showModal = true;
  }

  save(): void {
    if (this.isAdmin && !this.form.patientId) return;
    
    // If it's a regular user, force setting the form's patientId to the logged-in user's patientId
    if (!this.isAdmin && this.patientId) {
      this.form.patientId = this.patientId;
    }

    if (!this.form.doctorId || !this.form.appointmentDate || !this.form.appointmentTime || !this.form.patientId) return;

    this.apiService.createAppointment(this.form).subscribe({
      next: () => { this.showModal = false; this.loadAppointments(); }
    });
  }

  cancel(id: number): void {
    if (confirm('Cancel this appointment?')) {
      this.apiService.cancelAppointment(id).subscribe({
        next: () => this.loadAppointments()
      });
    }
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Scheduled': return 'badge-info';
      case 'Completed': return 'badge-success';
      case 'Cancelled': return 'badge-danger';
      default: return 'badge-info';
    }
  }
}
