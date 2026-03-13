import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { ThemeService } from '../../services/theme.service';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.css'
})
export class LayoutComponent implements OnInit {
  sidebarCollapsed = false;
  isDarkMode = true;
  username = '';
  role = '';

  navItems: any[] = [];

  constructor(
    private authService: AuthService,
    private themeService: ThemeService,
    private router: Router
  ) {}

  ngOnInit(): void {
    const user = this.authService.getUser();
    if (user) {
      this.username = user.username;
      this.role = user.role;
    }

    if (this.role === 'Admin') {
      this.navItems = [
        { path: '/dashboard', icon: '📊', label: 'Dashboard' },
        { path: '/patients', icon: '🧑‍🤝‍🧑', label: 'Patients' },
        { path: '/doctors', icon: '👨‍⚕️', label: 'Doctors' },
        { path: '/appointments', icon: '📅', label: 'Appointments' },
        { path: '/medical-records', icon: '📋', label: 'Medical Records' },
        { path: '/billing', icon: '💳', label: 'Billing' }
      ];
    } else {
      this.navItems = [
        { path: '/dashboard', icon: '🏠', label: 'Home' },
        { path: '/doctors', icon: '👨‍⚕️', label: 'Doctors' },
        { path: '/appointments', icon: '📅', label: 'My Appointments' },
        { path: '/medical-records', icon: '📋', label: 'My History' },
        { path: '/billing', icon: '💳', label: 'My Bills' }
      ];
    }

    this.themeService.isDarkMode$.subscribe(isDark => {
      this.isDarkMode = isDark;
    });
  }

  toggleSidebar(): void {
    this.sidebarCollapsed = !this.sidebarCollapsed;
  }

  toggleTheme(): void {
    this.themeService.toggleTheme();
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
