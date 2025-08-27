import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TeacherActivityService } from '../../services/teacher-activity';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.scss']
})
export class DashboardComponent implements OnInit {
  dashboardData: any = null;
  loading = true;
  error: string | null = null;

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.loading = true;
    this.error = null;

    console.log('Loading dashboard data...');
    this.teacherActivityService.getDashboard().subscribe({
      next: (data) => {
        console.log('Dashboard data received:', data);
        this.dashboardData = data;
        this.loading = false;
      },
      error: (error) => {
        console.error('Error loading dashboard data:', error);
        this.error = `Failed to load dashboard data: ${error.message || error.statusText || 'Unknown error'}`;
        this.loading = false;
      }
    });
  }

  retry(): void {
    this.loadDashboardData();
  }

  loadDashboard(): void {
    this.loadDashboardData();
  }
}
