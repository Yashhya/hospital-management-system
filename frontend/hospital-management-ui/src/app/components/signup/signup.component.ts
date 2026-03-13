import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RegisterRequest } from '../../models/models';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './signup.component.html',
  styleUrl: './signup.component.css',
})
export class SignupComponent {
  formData: RegisterRequest = {
    username: '',
    password: '',
    confirmPassword: '',
    email: '',
    fullName: '',
  };

  error = '';
  success = '';
  loading = false;
  showPassword = false;
  showConfirmPassword = false;

  // Password strength
  passwordStrength = 0;
  passwordStrengthLabel = '';
  passwordStrengthColor = '';

  constructor(
    private authService: AuthService,
    private router: Router,
  ) {
    if (this.authService.hasToken()) {
      this.router.navigate(['/dashboard']);
    }
  }

  onPasswordChange(): void {
    const pw = this.formData.password;
    let strength = 0;
    if (pw.length >= 6) strength++;
    if (pw.length >= 10) strength++;
    if (/[A-Z]/.test(pw)) strength++;
    if (/[0-9]/.test(pw)) strength++;
    if (/[^A-Za-z0-9]/.test(pw)) strength++;

    this.passwordStrength = strength;
    if (strength <= 1) {
      this.passwordStrengthLabel = 'Weak';
      this.passwordStrengthColor = 'var(--danger)';
    } else if (strength <= 3) {
      this.passwordStrengthLabel = 'Medium';
      this.passwordStrengthColor = 'var(--warning)';
    } else {
      this.passwordStrengthLabel = 'Strong';
      this.passwordStrengthColor = 'var(--success)';
    }
  }

  get passwordsMatch(): boolean {
    return (
      this.formData.confirmPassword.length === 0 ||
      this.formData.password === this.formData.confirmPassword
    );
  }

  onSubmit(): void {
    this.error = '';
    this.success = '';

    if (!this.formData.username || !this.formData.password || !this.formData.confirmPassword) {
      this.error = 'Please fill in all required fields';
      return;
    }

    if (this.formData.username.length < 3) {
      this.error = 'Username must be at least 3 characters';
      return;
    }

    if (this.formData.password.length < 6) {
      this.error = 'Password must be at least 6 characters';
      return;
    }

    if (this.formData.password !== this.formData.confirmPassword) {
      this.error = 'Passwords do not match';
      return;
    }

    this.loading = true;

    this.authService.register(this.formData).subscribe({
      next: (response) => {
        this.loading = false;
        if (response.success) {
          this.success = response.message;
          setTimeout(() => {
            this.router.navigate(['/login']);
          }, 2000);
        } else {
          this.error = response.message;
        }
      },
      error: (err) => {
        this.loading = false;
        this.error = err.error?.message || 'Registration failed. Please try again.';
      },
    });
  }
}
