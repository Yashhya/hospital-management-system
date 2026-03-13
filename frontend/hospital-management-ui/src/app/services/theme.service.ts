import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private darkMode = new BehaviorSubject<boolean>(this.getStoredTheme());
  isDarkMode$ = this.darkMode.asObservable();

  constructor() {
    this.applyTheme(this.darkMode.value);
  }

  toggleTheme(): void {
    const newValue = !this.darkMode.value;
    this.darkMode.next(newValue);
    localStorage.setItem('hospital_dark_mode', JSON.stringify(newValue));
    this.applyTheme(newValue);
  }

  private getStoredTheme(): boolean {
    const stored = localStorage.getItem('hospital_dark_mode');
    return stored ? JSON.parse(stored) : true; // dark mode by default
  }

  private applyTheme(isDark: boolean): void {
    document.body.classList.toggle('dark-theme', isDark);
    document.body.classList.toggle('light-theme', !isDark);
  }
}
