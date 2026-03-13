import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Patient, CreatePatient } from '../../models/models';

@Component({
  selector: 'app-patients',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './patients.component.html',
  styleUrl: './patients.component.css'
})
export class PatientsComponent implements OnInit {
  patients: Patient[] = [];
  filteredPatients: Patient[] = [];
  searchQuery = '';
  loading = true;
  showModal = false;
  editMode = false;
  editId = 0;

  form: CreatePatient = {
    patientName: '', gender: '', dateOfBirth: '', phone: '', email: '', address: ''
  };

  constructor(private apiService: ApiService) {}

  ngOnInit(): void { this.loadPatients(); }

  loadPatients(): void {
    this.loading = true;
    this.apiService.getPatients().subscribe({
      next: (data) => { this.patients = data; this.filter(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  filter(): void {
    const q = this.searchQuery.toLowerCase();
    this.filteredPatients = this.patients.filter(p =>
      p.patientName.toLowerCase().includes(q) ||
      p.phone.includes(q) ||
      (p.email?.toLowerCase().includes(q))
    );
  }

  openAdd(): void {
    this.editMode = false;
    this.form = { patientName: '', gender: '', dateOfBirth: '', phone: '', email: '', address: '' };
    this.showModal = true;
  }

  openEdit(patient: Patient): void {
    this.editMode = true;
    this.editId = patient.patientId;
    this.form = {
      patientName: patient.patientName,
      gender: patient.gender,
      dateOfBirth: patient.dateOfBirth.split('T')[0],
      phone: patient.phone,
      email: patient.email || '',
      address: patient.address || ''
    };
    this.showModal = true;
  }

  save(): void {
    if (!this.form.patientName || !this.form.gender || !this.form.dateOfBirth || !this.form.phone) return;

    if (this.editMode) {
      this.apiService.updatePatient(this.editId, this.form).subscribe({
        next: () => { this.showModal = false; this.loadPatients(); }
      });
    } else {
      this.apiService.createPatient(this.form).subscribe({
        next: () => { this.showModal = false; this.loadPatients(); }
      });
    }
  }

  delete(id: number): void {
    if (confirm('Are you sure you want to delete this patient?')) {
      this.apiService.deletePatient(id).subscribe({
        next: () => this.loadPatients()
      });
    }
  }
}
