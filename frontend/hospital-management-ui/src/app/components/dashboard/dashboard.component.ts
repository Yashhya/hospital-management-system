import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration } from 'chart.js';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Dashboard } from '../../models/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule, BaseChartDirective],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css'
})
export class DashboardComponent implements OnInit {
  dashboard: Dashboard | null = null;
  loading = true;
  loadingCharts = true;
  isAdmin = false;
  username = '';

  statsCards = [
    { key: 'totalPatients', label: 'Total Patients', icon: '🧑‍🤝‍🧑', color: '#6366f1', gradient: 'linear-gradient(135deg, #6366f1, #818cf8)', route: '/patients' },
    { key: 'totalDoctors', label: 'Total Doctors', icon: '👨‍⚕️', color: '#10b981', gradient: 'linear-gradient(135deg, #10b981, #34d399)', route: '/doctors' },
    { key: 'totalAppointments', label: 'Total Appointments', icon: '📅', color: '#f59e0b', gradient: 'linear-gradient(135deg, #f59e0b, #fbbf24)', route: '/appointments' },
    { key: 'todaysAppointments', label: "Today's Appointments", icon: '⏰', color: '#ec4899', gradient: 'linear-gradient(135deg, #ec4899, #f472b6)', route: '/appointments' },
    { key: 'totalRevenue', label: 'Total Revenue', icon: '💰', color: '#8b5cf6', gradient: 'linear-gradient(135deg, #8b5cf6, #a78bfa)', prefix: '₹', route: '/billing' },
    { key: 'pendingBills', label: 'Pending Bills', icon: '📄', color: '#ef4444', gradient: 'linear-gradient(135deg, #ef4444, #f87171)', route: '/billing' }
  ];

  public profitChartData: ChartConfiguration['data'] = { labels: [], datasets: [] };
  public apptChartData: ChartConfiguration['data'] = { labels: [], datasets: [] };
  public growthChartData: ChartConfiguration['data'] = { labels: [], datasets: [] };
  
  public chartOptions: ChartConfiguration['options'] = { responsive: true, maintainAspectRatio: false };

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    if (user) {
      this.username = user.username;
      this.isAdmin = user.role === 'Admin';
    }

    if (this.isAdmin) {
      this.loadDashboard();
      this.loadCharts();
    } else {
      this.loading = false;
      this.loadingCharts = false;
    }
  }

  loadDashboard(): void {
    this.apiService.getDashboard().subscribe({
      next: (data) => {
        this.dashboard = data;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
      }
    });
  }

  loadCharts(): void {
    this.apiService.getDashboardCharts().subscribe({
      next: (data) => {
        this.profitChartData = {
          labels: data.monthlyProfit.map(d => d.label),
          datasets: [{ data: data.monthlyProfit.map(d => d.value), label: 'Monthly Profit (₹)', borderColor: '#8b5cf6', backgroundColor: 'rgba(139, 92, 246, 0.2)', fill: true, tension: 0.4 }]
        };

        this.apptChartData = {
          labels: data.appointmentsPerDay.map(d => d.label),
          datasets: [{ data: data.appointmentsPerDay.map(d => d.value), label: 'Appointments Per Day', backgroundColor: '#f59e0b', borderRadius: 6 }]
        };

        this.growthChartData = {
          labels: data.patientRegistrationGrowth.map(d => d.label),
          datasets: [{ data: data.patientRegistrationGrowth.map(d => d.value), label: 'New Patients', borderColor: '#10b981', backgroundColor: '#10b981', fill: false, tension: 0.4 }]
        };

        this.loadingCharts = false;
      },
      error: () => {
        this.loadingCharts = false;
      }
    });
  }

  getValue(key: string): number {
    if (!this.dashboard) return 0;
    return (this.dashboard as any)[key] ?? 0;
  }
}
