import { Routes } from '@angular/router';
import { DashboardComponent } from './components/dashboard/dashboard';
import { StudentsComponent } from './components/students/students';
import { CoursesComponent } from './components/courses/courses';
import { AnnouncementsComponent } from './components/announcements/announcements';
import { AttendanceComponent } from './components/attendance/attendance';
import { ExaminationsComponent } from './components/examinations/examinations';
import { InstructorsComponent } from './components/instructors/instructors';
import { Login } from './login/login';
import { Register } from './register/register';
import { AuthGuard } from './guards/auth.guard';
import { NoAuthGuard } from './guards/no-auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: Login, canActivate: [NoAuthGuard] },
  { path: 'register', component: Register, canActivate: [NoAuthGuard] },
  { path: 'dashboard', component: DashboardComponent, canActivate: [AuthGuard] },
  { path: 'students', component: StudentsComponent, canActivate: [AuthGuard] },
  { path: 'courses', component: CoursesComponent, canActivate: [AuthGuard] },
  { path: 'instructors', component: InstructorsComponent, canActivate: [AuthGuard] },
  { path: 'announcements', component: AnnouncementsComponent, canActivate: [AuthGuard] },
  { path: 'attendance', component: AttendanceComponent, canActivate: [AuthGuard] },
  { path: 'examinations', component: ExaminationsComponent, canActivate: [AuthGuard] },
  { path: '**', redirectTo: '/login' }
];
