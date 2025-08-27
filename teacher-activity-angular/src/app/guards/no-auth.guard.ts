import { Injectable } from '@angular/core';
import { CanActivate, Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class NoAuthGuard implements CanActivate {
  
  constructor(private router: Router) {}

  canActivate(): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    // Check if user is authenticated
    const isAuthenticated = this.checkAuthentication();
    
    if (isAuthenticated) {
      // User is already logged in, redirect to dashboard
      this.router.navigate(['/dashboard']);
      return false; // Prevent access to login/register pages
    } else {
      return true; // Allow access to login/register pages
    }
  }

  private checkAuthentication(): boolean {
    // Check for auth token in localStorage
    const authToken = localStorage.getItem('authToken');
    const user = localStorage.getItem('user');
    
    // Check for auth token in cookies
    const cookieToken = this.getCookie('authToken');
    
    // User is authenticated if they have either localStorage token or cookie token
    return !!(authToken || cookieToken) && !!user;
  }

  private getCookie(name: string): string | null {
    const value = `; ${document.cookie}`;
    const parts = value.split(`; ${name}=`);
    if (parts.length === 2) {
      return parts.pop()?.split(';').shift() || null;
    }
    return null;
  }
}
