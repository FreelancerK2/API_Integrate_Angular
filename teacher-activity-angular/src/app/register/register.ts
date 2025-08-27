import { Component } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { RouterModule } from '@angular/router';
import { NgIf } from '@angular/common';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterModule, NgIf],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  loading = false;
  showPassword = false;
  errorMessage = '';
  successMessage = '';
  passwordsMatch = true;
  validationErrors: { [key: string]: string } = {};

  constructor(private router: Router) {}

  // Enhanced validation method
  validateForm(form: NgForm): boolean {
    this.validationErrors = {};
    
    // First Name validation
    if (!form.value.firstName) {
      this.validationErrors['firstName'] = 'First name is required';
    } else if (form.value.firstName.length < 2) {
      this.validationErrors['firstName'] = 'First name must be at least 2 characters';
    }
    
    // Last Name validation
    if (!form.value.lastName) {
      this.validationErrors['lastName'] = 'Last name is required';
    } else if (form.value.lastName.length < 2) {
      this.validationErrors['lastName'] = 'Last name must be at least 2 characters';
    }
    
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
    } else if (!this.isStrongPassword(form.value.password)) {
      this.validationErrors['password'] = 'Password must contain at least one uppercase letter, one lowercase letter, and one number';
    }
    
    // Confirm Password validation
    if (!form.value.confirmPassword) {
      this.validationErrors['confirmPassword'] = 'Please confirm your password';
    } else if (form.value.password !== form.value.confirmPassword) {
      this.validationErrors['confirmPassword'] = 'Passwords do not match';
      this.passwordsMatch = false;
    } else {
      this.passwordsMatch = true;
    }
    
    // Department validation
    if (!form.value.department) {
      this.validationErrors['department'] = 'Department is required';
    }
    
    return Object.keys(this.validationErrors).length === 0;
  }

  // Email validation helper
  isValidEmail(email: string): boolean {
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    return emailRegex.test(email);
  }

  // Password strength validation
  isStrongPassword(password: string): boolean {
    const hasUpperCase = /[A-Z]/.test(password);
    const hasLowerCase = /[a-z]/.test(password);
    const hasNumbers = /\d/.test(password);
    return hasUpperCase && hasLowerCase && hasNumbers;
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

    // Proceed with registration
    this.doRegister(form);
  }

  async doRegister(form: NgForm) {
    this.loading = true;
    this.errorMessage = '';

    try {
      console.log('Attempting registration with:', { 
        firstName: form.value.firstName,
        lastName: form.value.lastName,
        email: form.value.email,
        department: form.value.department
      });

      const response = await fetch('http://172.104.190.114/api/auth/register', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          firstName: form.value.firstName,
          lastName: form.value.lastName,
          email: form.value.email,
          password: form.value.password,
          department: form.value.department
        })
      });

      console.log('Response status:', response.status);
      console.log('Response headers:', response.headers);

      if (response.ok) {
        const data = await response.json();
        console.log('Registration successful:', data);
        
        // Show success message
        this.successMessage = 'Registration successful! Redirecting to login...';
        
        // Navigate to login page after a delay
        setTimeout(() => {
          this.router.navigate(['/login']);
        }, 2000);
      } else {
        const errorData = await response.json().catch(() => ({ message: 'Unknown error occurred' }));
        console.log('Registration failed with error:', errorData);
        
        // Handle specific error cases
        switch (response.status) {
          case 400:
            if (errorData.message?.includes('email')) {
              this.errorMessage = 'Invalid email format. Please check your email address.';
            } else if (errorData.message?.includes('password')) {
              this.errorMessage = 'Password does not meet requirements.';
            } else {
              this.errorMessage = errorData.message || 'Invalid registration data. Please check your information.';
            }
            break;
          case 409:
            this.errorMessage = 'An account with this email already exists. Please use a different email or try logging in.';
            break;
          case 422:
            this.errorMessage = 'Invalid registration data. Please check all fields and try again.';
            break;
          case 500:
            this.errorMessage = 'Server error. Please try again later.';
            break;
          default:
            this.errorMessage = errorData.message || 'Registration failed. Please try again.';
        }
      }
    } catch (error) {
      console.error('Registration error:', error);
      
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

  onPasswordChange() {
    const password = (document.getElementById('password') as HTMLInputElement)?.value;
    const confirmPassword = (document.getElementById('confirmPassword') as HTMLInputElement)?.value;
    
    if (confirmPassword) {
      this.passwordsMatch = password === confirmPassword;
    }
    
    // Clear password validation error if password is now valid
    if (password && password.length >= 6 && this.isStrongPassword(password)) {
      delete this.validationErrors['password'];
    }
  }

  onConfirmPasswordChange() {
    const password = (document.getElementById('password') as HTMLInputElement)?.value;
    const confirmPassword = (document.getElementById('confirmPassword') as HTMLInputElement)?.value;
    
    this.passwordsMatch = password === confirmPassword;
    
    // Clear confirm password validation error if passwords now match
    if (this.passwordsMatch) {
      delete this.validationErrors['confirmPassword'];
    }
  }


}
