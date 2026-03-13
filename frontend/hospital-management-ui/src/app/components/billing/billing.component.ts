import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Bill, CreateBill, Appointment } from '../../models/models';

@Component({
  selector: 'app-billing',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './billing.component.html',
  styleUrl: './billing.component.css'
})
export class BillingComponent implements OnInit {
  bills: Bill[] = [];
  filteredBills: Bill[] = [];
  appointments: Appointment[] = [];
  searchQuery = '';
  statusFilter = '';
  loading = true;
  showModal = false;
  isAdmin = false;
  patientId: number | null = null;

  form: CreateBill = { appointmentId: 0, totalAmount: 0 };

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    this.isAdmin = user?.role === 'Admin';
    this.patientId = this.authService.getPatientId();

    this.loadBills();
    if (this.isAdmin) {
      this.apiService.getAppointments().subscribe(d => this.appointments = d);
    }
  }

  loadBills(): void {
    this.loading = true;
    const fetchObs = this.isAdmin 
      ? this.apiService.getBills() 
      : (this.patientId ? this.apiService.getBillsByPatient(this.patientId) : null);

    if (!fetchObs) {
      this.loading = false;
      return;
    }

    fetchObs.subscribe({
      next: (data) => { this.bills = data; this.filter(); this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  filter(): void {
    const q = this.searchQuery.toLowerCase();
    this.filteredBills = this.bills.filter(b => {
      const matchesSearch = b.patientName.toLowerCase().includes(q) || b.doctorName.toLowerCase().includes(q);
      const matchesStatus = !this.statusFilter || b.paymentStatus === this.statusFilter;
      return matchesSearch && matchesStatus;
    });
  }

  openAdd(): void {
    this.form = { appointmentId: 0, totalAmount: 0 };
    this.showModal = true;
  }

  save(): void {
    if (!this.form.appointmentId || !this.form.totalAmount) return;
    this.apiService.createBill(this.form).subscribe({
      next: () => { this.showModal = false; this.loadBills(); }
    });
  }

  markPaid(id: number): void {
    this.apiService.updateBillStatus(id, 'Paid').subscribe({
      next: () => this.loadBills()
    });
  }

  getStatusClass(status: string): string {
    switch (status) {
      case 'Paid': return 'badge-success';
      case 'Pending': return 'badge-warning';
      case 'Cancelled': return 'badge-danger';
      default: return 'badge-info';
    }
  }

  get totalRevenue(): number {
    return this.bills.filter(b => b.paymentStatus === 'Paid').reduce((sum, b) => sum + b.totalAmount, 0);
  }

  get pendingAmount(): number {
    return this.bills.filter(b => b.paymentStatus === 'Pending').reduce((sum, b) => sum + b.totalAmount, 0);
  }
}
