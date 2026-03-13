import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Doctor, CreateDoctor, Specialization } from '../../models/models';

@Component({
  selector: 'app-doctors',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './doctors.component.html',
  styleUrl: './doctors.component.css'
})
export class DoctorsComponent implements OnInit {
  doctors: Doctor[] = [];
  filteredDoctors: Doctor[] = [];
  specializations: Specialization[] = [];
  searchQuery = '';
  filterSpec = 0;
  loading = true;
  showModal = false;
  editMode = false;
  editId = 0;

  form: CreateDoctor = { doctorName: '', specializationId: 0, phone: '', email: '', experienceYears: 0 };

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadDoctors();
    this.loadSpecializations();
  }

  loadDoctors(): void {
    this.loading = true;
    this.apiService.getDoctors().subscribe({
      next: (data) => { this.doctors = data; this.filter(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  loadSpecializations(): void {
    this.apiService.getSpecializations().subscribe({
      next: (data) => this.specializations = data
    });
  }

  filter(): void {
    const q = this.searchQuery.toLowerCase();
    this.filteredDoctors = this.doctors.filter(d => {
      const matchesSearch = d.doctorName.toLowerCase().includes(q) || d.specializationName.toLowerCase().includes(q);
      const matchesSpec = this.filterSpec === 0 || d.specializationId === this.filterSpec;
      return matchesSearch && matchesSpec;
    });
  }

  openAdd(): void {
    this.editMode = false;
    this.form = { doctorName: '', specializationId: 0, phone: '', email: '', experienceYears: 0 };
    this.showModal = true;
  }

  openEdit(doctor: Doctor): void {
    this.editMode = true;
    this.editId = doctor.doctorId;
    this.form = {
      doctorName: doctor.doctorName,
      specializationId: doctor.specializationId,
      phone: doctor.phone,
      email: doctor.email || '',
      experienceYears: doctor.experienceYears
    };
    this.showModal = true;
  }

  save(): void {
    if (!this.form.doctorName || !this.form.specializationId || !this.form.phone) return;

    if (this.editMode) {
      this.apiService.updateDoctor(this.editId, this.form).subscribe({
        next: () => { this.showModal = false; this.loadDoctors(); }
      });
    } else {
      this.apiService.createDoctor(this.form).subscribe({
        next: () => { this.showModal = false; this.loadDoctors(); }
      });
    }
  }

  delete(id: number): void {
    if (confirm('Are you sure you want to delete this doctor?')) {
      this.apiService.deleteDoctor(id).subscribe({
        next: () => this.loadDoctors()
      });
    }
  }
}
