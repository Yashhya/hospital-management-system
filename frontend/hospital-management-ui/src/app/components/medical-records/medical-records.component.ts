import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { MedicalRecord, CreateMedicalRecord, Appointment } from '../../models/models';

@Component({
  selector: 'app-medical-records',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './medical-records.component.html',
  styleUrl: './medical-records.component.css'
})
export class MedicalRecordsComponent implements OnInit {
  records: MedicalRecord[] = [];
  filteredRecords: MedicalRecord[] = [];
  appointments: Appointment[] = [];
  searchQuery = '';
  loading = true;
  showModal = false;
  isAdmin = false;
  patientId: number | null = null;

  form: CreateMedicalRecord = { appointmentId: 0, diagnosis: '', treatment: '', prescription: '' };

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    this.isAdmin = user?.role === 'Admin';
    this.patientId = this.authService.getPatientId();

    this.loadRecords();
    if (this.isAdmin) {
      this.apiService.getAppointments().subscribe(d => this.appointments = d.filter(a => a.status === 'Completed'));
    }
  }

  loadRecords(): void {
    this.loading = true;
    const fetchObs = this.isAdmin 
      ? this.apiService.getMedicalRecords() 
      : (this.patientId ? this.apiService.getMedicalRecordsByPatient(this.patientId) : null);

    if (!fetchObs) {
      this.loading = false;
      return;
    }

    fetchObs.subscribe({
      next: (data) => { this.records = data; this.filter(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  filter(): void {
    const q = this.searchQuery.toLowerCase();
    this.filteredRecords = this.records.filter(r =>
      r.patientName.toLowerCase().includes(q) ||
      r.doctorName.toLowerCase().includes(q) ||
      r.diagnosis.toLowerCase().includes(q)
    );
  }

  openAdd(): void {
    this.form = { appointmentId: 0, diagnosis: '', treatment: '', prescription: '' };
    this.showModal = true;
  }

  save(): void {
    if (!this.form.appointmentId || !this.form.diagnosis) return;
    this.apiService.createMedicalRecord(this.form).subscribe({
      next: () => { this.showModal = false; this.loadRecords(); }
    });
  }
}
