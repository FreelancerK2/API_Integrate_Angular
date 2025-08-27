import { NgIf } from '@angular/common';
import { Component, ElementRef } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-login',
  imports: [FormsModule, NgIf, RouterModule],
  templateUrl: './login.html',
})
export class Login {
  loading = false;
  showPassword = false;
  errorMessage = '';
  successMessage = '';
  validationErrors: { [key: string]: string } = {};

  constructor(private router: Router) {}

  // Cookie utility methods
  setCookie(name: string, value: string, days: number = 7): void {
    const expires = new Date();
    expires.setTime(expires.getTime() + (days * 24 * 60 * 60 * 1000));
    
    // Secure cookie with SameSite and path
    const cookieString = `${name}=${value}; expires=${expires.toUTCString()}; path=/; SameSite=Strict`;
    document.cookie = cookieString;
    
    console.log(`Cookie set: ${name} (expires in ${days} days)`);
  }

  getCookie(name: string): string | null {
    const nameEQ = name + "=";
    const ca = document.cookie.split(';');
    
    for (let i = 0; i < ca.length; i++) {
      let c = ca[i];
      while (c.charAt(0) === ' ') c = c.substring(1, c.length);
      if (c.indexOf(nameEQ) === 0) {
        return c.substring(nameEQ.length, c.length);
      }
    }
    return null;
  }

  clearCookie(name: string): void {
    document.cookie = `${name}=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;`;
    console.log(`Cookie cleared: ${name}`);
  }

  clearAllAuthData(): void {
    // Clear localStorage
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    
    // Clear cookies
    this.clearCookie('authToken');
    this.clearCookie('user');
    
    console.log('All authentication data cleared');
  }

  // Enhanced validation method
  validateForm(form: NgForm): boolean {
    this.validationErrors = {};
    
    // Email validation
    if (!form.value.email) {
      this.validationErrors['email'] = 'Email is required';
    } else if (!this.isValidEmail(form.value.email)) {
      this.validationErrors['email'] = 'Please enter a valid email address';
    }
    
    // Password validation
    if (!form.value.password) {
      this.validationErrors['password'] = 'Password is required';
    } else if (form.value.password.length < 6) {
      this.validationErrors['password'] = 'Password must be at least 6 characters';
    }
    
    return Object.keys(this.validationErrors).length === 0;
  }

  // Email validation helper
  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  // Clear messages
  clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
    this.validationErrors = {};
  }

  onSubmit(event: Event, form: NgForm) {
    event.preventDefault();
    console.log('Form submitted:', form.value);

    // Clear previous messages
    this.clearMessages();

    // Validate form
    if (!this.validateForm(form)) {
      console.log('Validation errors:', this.validationErrors);
      return;
    }

    // Proceed with login
    this.doLogin(form);
  }

  async doLogin(form: NgForm) {
    this.loading = true;
    this.errorMessage = '';

    try {
      console.log('Attempting login with:', { email: form.value.email });

      const response = await fetch('http://172.104.190.114/api/auth/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(form.value)
      });

      console.log('Response status:', response.status);
      console.log('Response headers:', response.headers);

      if (response.ok) {
        const data = await response.json();
        console.log('Login successful:', data);
        
        // Store token in both localStorage and cookies for redundancy
        if (data.token) {
          // localStorage (existing approach)
          localStorage.setItem('authToken', data.token);
          localStorage.setItem('user', JSON.stringify(data.user));
          
          // Cookie storage (new approach)
          this.setCookie('authToken', data.token, 7); // 7 days
          this.setCookie('user', JSON.stringify(data.user), 7);
          
          console.log('Login successful, token stored in localStorage and cookies');
          console.log('User data stored:', data.user);
          
          // Show success message before navigation
          this.successMessage = 'Login successful! Redirecting...';
          
          // Navigate to dashboard using Angular router
          setTimeout(() => {
            this.router.navigate(['/dashboard']);
          }, 1000);
        } else {
          this.errorMessage = 'Login successful but no token received. Please contact support.';
        }
      } else {
        const errorData = await response.json().catch(() => ({ message: 'Unknown error occurred' }));
        console.log('Login failed with error:', errorData);
        
        // Handle specific error cases
        switch (response.status) {
          case 400:
            this.errorMessage = errorData.message || 'Invalid email or password format.';
            break;
          case 401:
            this.errorMessage = 'Invalid email or password. Please check your credentials.';
            break;
          case 403:
            this.errorMessage = 'Account is locked or disabled. Please contact support.';
            break;
          case 404:
            this.errorMessage = 'User account not found. Please check your email.';
            break;
          case 429:
            this.errorMessage = 'Too many login attempts. Please try again later.';
            break;
          case 500:
            this.errorMessage = 'Server error. Please try again later.';
            break;
          default:
            this.errorMessage = errorData.message || 'Login failed. Please check your credentials and try again.';
        }
      }
    } catch (error) {
      console.error('Login error:', error);
      
      // Handle specific network errors
      if (error instanceof TypeError && error.message.includes('fetch')) {
        this.errorMessage = 'Network error. Please check your internet connection and try again.';
      } else if (error instanceof TypeError && error.message.includes('JSON')) {
        this.errorMessage = 'Invalid response from server. Please try again.';
      } else {
        this.errorMessage = 'An unexpected error occurred. Please try again.';
      }
    } finally {
      this.loading = false;
    }
  }

  togglePassword() {
    this.showPassword = !this.showPassword;
    const passwordInput = document.getElementById('password') as HTMLInputElement;
    if (passwordInput) {
      passwordInput.type = this.showPassword ? 'text' : 'password';
    }
  }

  // Debug method to check stored data
  checkStoredData(): void {
    console.log('=== Authentication Data Check ===');
    console.log('localStorage authToken:', localStorage.getItem('authToken') ? 'Present' : 'Not found');
    console.log('localStorage user:', localStorage.getItem('user') ? 'Present' : 'Not found');
    console.log('Cookie authToken:', this.getCookie('authToken') ? 'Present' : 'Not found');
    console.log('Cookie user:', this.getCookie('user') ? 'Present' : 'Not found');
    console.log('===============================');
  }
}

