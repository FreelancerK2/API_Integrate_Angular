import { Component, signal, OnInit, OnDestroy } from '@angular/core';
import { RouterOutlet, RouterModule } from '@angular/router';
import { NgIf } from '@angular/common';
import { Router, NavigationEnd } from '@angular/router';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterModule, NgIf],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App implements OnInit, OnDestroy {
  protected readonly title = signal('teacher-activity-angular');
  
  // Sidebar state
  sidebarCollapsed = false;
  sidebarOpen = false;
  sidebarVisible = false;
  
  // Authentication state
  isAuthenticated = false;
  user: any = null;

  // Dynamic breadcrumb
  currentPageTitle = 'Dashboard';

  // Window reference for template
  window = window;

  // Track previous window size for responsive behavior
  private previousWindowWidth = window.innerWidth;
  private resizeTimeout: any;

  constructor(private router: Router) {}

  ngOnInit() {
    // Force clear any existing auth data on startup
    this.forceClearAuthData();
    
    // Check authentication on startup
    this.checkAuthentication();
    console.log('App initialized - isAuthenticated:', this.isAuthenticated);

    // Listen for route changes to re-check authentication and update breadcrumb
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).subscribe((event: any) => {
      this.checkAuthentication();
      this.updateBreadcrumb(event.url);
      console.log('Route changed - isAuthenticated:', this.isAuthenticated, 'URL:', event.url);
      
      // Redirect to login if not authenticated and trying to access protected routes
      if (!this.isAuthenticated && !this.isPublicRoute(event.url)) {
        this.router.navigate(['/login']);
      }
    });

    // Enhanced window resize handling
    this.setupWindowResizeHandler();

    // Initial sidebar visibility update
    this.updateSidebarVisibility();

    // Add global method for debugging
    (window as any).clearAuthData = () => {
      this.forceClearAuthData();
      this.checkAuthentication();
      console.log('Auth data cleared manually');
    };
    
    (window as any).checkAuthState = () => {
      console.log('Current auth state:', {
        isAuthenticated: this.isAuthenticated,
        sidebarVisible: this.sidebarVisible,
        sidebarCollapsed: this.sidebarCollapsed,
        sidebarOpen: this.sidebarOpen,
        windowWidth: window.innerWidth,
        token: localStorage.getItem('authToken'),
        user: localStorage.getItem('user')
      });
    };

    // Add global methods for testing sidebar functionality
    (window as any).toggleSidebarCollapse = () => {
      this.toggleSidebarCollapse();
    };

    (window as any).toggleMobileMenu = () => {
      this.toggleSidebar();
    };

    // Add method to simulate window resize for testing
    (window as any).simulateResize = (width: number) => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: width
      });
      this.handleWindowResize();
    };
  }

  ngOnDestroy() {
    // Clean up resize listener
    window.removeEventListener('resize', this.handleWindowResize.bind(this));
    if (this.resizeTimeout) {
      clearTimeout(this.resizeTimeout);
    }
  }

  private setupWindowResizeHandler() {
    // Use debounced resize handler for better performance
    window.addEventListener('resize', this.handleWindowResize.bind(this));
  }

  private handleWindowResize() {
    // Clear existing timeout
    if (this.resizeTimeout) {
      clearTimeout(this.resizeTimeout);
    }

    // Debounce resize events
    this.resizeTimeout = setTimeout(() => {
      const currentWidth = window.innerWidth;
      const wasDesktop = this.previousWindowWidth > 1024;
      const isDesktop = currentWidth > 1024;
      
      console.log(`Window resized: ${this.previousWindowWidth}px → ${currentWidth}px`);
      console.log(`Desktop mode: ${wasDesktop} → ${isDesktop}`);

      // Handle transition from desktop to mobile
      if (wasDesktop && !isDesktop) {
        console.log('Transitioning from desktop to mobile');
        this.handleDesktopToMobileTransition();
      }
      // Handle transition from mobile to desktop
      else if (!wasDesktop && isDesktop) {
        console.log('Transitioning from mobile to desktop');
        this.handleMobileToDesktopTransition();
      }

      // Update sidebar visibility
      this.updateSidebarVisibility();
      
      // Update previous width
      this.previousWindowWidth = currentWidth;
    }, 150); // 150ms debounce
  }

  private handleDesktopToMobileTransition() {
    // When transitioning from desktop to mobile
    if (this.isAuthenticated) {
      // Close sidebar on mobile
      this.sidebarOpen = false;
      this.sidebarCollapsed = false; // Reset collapse state on mobile
      console.log('Sidebar closed for mobile view');
    }
  }

  private handleMobileToDesktopTransition() {
    // When transitioning from mobile to desktop
    if (this.isAuthenticated) {
      // Show sidebar on desktop
      this.sidebarOpen = true;
      console.log('Sidebar opened for desktop view');
    }
  }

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

    private updateBreadcrumb(url: string) {
    // Extract the path from the URL and update the breadcrumb
    const path = url.split('?')[0]; // Remove query parameters

    switch (path) {
      case '/dashboard':
        this.currentPageTitle = 'Dashboard';
        break;
      case '/courses':
        this.currentPageTitle = 'Course Management';
        break;
      case '/instructors':
        this.currentPageTitle = 'Instructor Management';
        break;
      case '/students':
        this.currentPageTitle = 'Student Management';
        break;
      case '/examinations':
        this.currentPageTitle = 'Examination Management';
        break;
      case '/attendance':
        this.currentPageTitle = 'Attendance Management';
        break;
      case '/announcements':
        this.currentPageTitle = 'Announcement Management';
        break;
      default:
        this.currentPageTitle = 'Dashboard';
        break;
    }

    console.log('Breadcrumb updated to:', this.currentPageTitle);
  }

  private isPublicRoute(url: string): boolean {
    const publicRoutes = ['/login', '/register'];
    return publicRoutes.some(route => url.startsWith(route));
  }

  private forceClearAuthData() {
    // Clear all possible authentication-related data
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    localStorage.removeItem('token');
    localStorage.removeItem('currentUser');
    localStorage.removeItem('isLoggedIn');
    sessionStorage.removeItem('authToken');
    sessionStorage.removeItem('user');
    
    // Clear cookies
    this.clearCookie('authToken');
    this.clearCookie('user');
    
    // Reset state
    this.isAuthenticated = false;
    this.user = null;
    this.hideSidebar();
    
    console.log('Forced clear of all authentication data (localStorage + cookies)');
  }

  checkAuthentication() {
    // Check both localStorage and cookies for authentication data
    const localStorageToken = localStorage.getItem('authToken');
    const localStorageUser = localStorage.getItem('user');
    const cookieToken = this.getCookie('authToken');
    const cookieUser = this.getCookie('user');
    
    console.log('Checking authentication:');
    console.log('- localStorage Token:', !!localStorageToken);
    console.log('- localStorage User:', !!localStorageUser);
    console.log('- Cookie Token:', !!cookieToken);
    console.log('- Cookie User:', !!cookieUser);
    
    // Use localStorage first, fallback to cookies
    let token = localStorageToken || cookieToken;
    let userData = localStorageUser || cookieUser;
    
    if (token && userData && token.length > 0) {
      try {
        const user = JSON.parse(userData);
        if (user && user.email) {
          this.isAuthenticated = true;
          this.user = user;
          this.updateSidebarVisibility();
          console.log('User authenticated:', user.email);
          
          // If we found data in cookies but not localStorage, sync it
          if (!localStorageToken && cookieToken) {
            localStorage.setItem('authToken', cookieToken);
            console.log('Synced token from cookie to localStorage');
          }
          if (!localStorageUser && cookieUser) {
            localStorage.setItem('user', cookieUser);
            console.log('Synced user data from cookie to localStorage');
          }
        } else {
          console.log('User data invalid, clearing auth');
          this.clearAuthData();
        }
      } catch (error) {
        console.error('Error parsing user data:', error);
        this.clearAuthData();
      }
    } else {
      console.log('No valid authentication data found');
      this.isAuthenticated = false;
      this.user = null;
      this.hideSidebar();
    }
  }

  private updateSidebarVisibility() {
    if (!this.isAuthenticated) {
      this.hideSidebar();
      console.log('Not authenticated - hiding sidebar');
      return;
    }

    const isDesktop = window.innerWidth > 1024;
    console.log(`Updating sidebar visibility - Desktop: ${isDesktop}, Width: ${window.innerWidth}px`);

    if (isDesktop) {
      // Desktop: Always show sidebar
      this.sidebarVisible = true;
      this.sidebarOpen = true;
      console.log('Desktop - showing sidebar, collapsed:', this.sidebarCollapsed);
    } else {
      // Mobile: Only show if toggled
        this.sidebarVisible = this.sidebarOpen;
      console.log('Mobile - sidebar visible:', this.sidebarVisible);
    }
  }

  private hideSidebar() {
    this.sidebarVisible = false;
    this.sidebarOpen = false;
    this.sidebarCollapsed = false;
    console.log('Sidebar hidden');
  }

  private clearAuthData() {
    // Clear localStorage
    localStorage.removeItem('authToken');
    localStorage.removeItem('user');
    localStorage.removeItem('token');
    localStorage.removeItem('currentUser');
    localStorage.removeItem('isLoggedIn');
    sessionStorage.removeItem('authToken');
    sessionStorage.removeItem('user');
    
    // Clear cookies
    this.clearCookie('authToken');
    this.clearCookie('user');
    
    // Reset state
    this.isAuthenticated = false;
    this.user = null;
    this.hideSidebar();
    
    console.log('Authentication data cleared (localStorage + cookies)');
  }

  // Toggle sidebar collapse/expand (desktop)
  toggleSidebarCollapse() {
    if (!this.isAuthenticated) {
      console.log('Cannot toggle sidebar collapse - not authenticated');
      return;
    }

    // Only allow collapse on desktop
    if (window.innerWidth <= 1024) {
      console.log('Cannot collapse sidebar on mobile');
      return;
    }

    this.sidebarCollapsed = !this.sidebarCollapsed;
    console.log('Sidebar collapsed:', this.sidebarCollapsed);
  }

  // Toggle mobile menu (mobile)
  toggleSidebar() {
    if (!this.isAuthenticated) {
      console.log('Cannot toggle sidebar - not authenticated');
      return;
    }

    const isDesktop = window.innerWidth > 1024;
    console.log(`Toggle sidebar - Desktop: ${isDesktop}`);

    if (isDesktop) {
      // On desktop, toggle collapse/expand
      this.toggleSidebarCollapse();
    } else {
      // On mobile, toggle the open/close state
    this.sidebarOpen = !this.sidebarOpen;
    this.updateSidebarVisibility();
      console.log('Mobile sidebar toggled:', this.sidebarOpen);
    }
  }

  closeSidebar() {
    this.sidebarOpen = false;
    this.updateSidebarVisibility();
    console.log('Sidebar closed');
  }

  // Event handlers for better interaction
  onNavItemClick() {
    // Close mobile sidebar when navigation item is clicked
    if (window.innerWidth <= 1024) {
      this.closeSidebar();
    }
    console.log('Navigation item clicked');
  }

  onQuickActionClick(event: Event, action: string) {
    event.preventDefault();
    console.log('Quick action clicked:', action);
    
    // Close mobile sidebar when quick action is clicked
    if (window.innerWidth <= 1024) {
      this.closeSidebar();
    }
    
    // Handle different quick actions
    switch (action) {
      case 'add-student':
        console.log('Add Student action triggered');
        // Add your logic here
        break;
      case 'schedule-class':
        console.log('Schedule Class action triggered');
        // Add your logic here
        break;
    }
  }

  onNotificationClick() {
    console.log('Notifications clicked');
    // Add your notification logic here
  }

  onSettingsClick() {
    console.log('Settings clicked');
    // Add your settings logic here
  }

  logout() {
    this.clearAuthData();
    this.router.navigate(['/login']);
  }
}
