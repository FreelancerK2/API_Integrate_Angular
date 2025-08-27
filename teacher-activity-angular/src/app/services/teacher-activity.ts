import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Student, Department, ExaminationResult } from '../models/student';
import { Course, Instructor } from '../models/course';
import { Announcement } from '../models/announcement';
import { Attendance, AttendanceStatus } from '../models/attendance';
import { Examination } from '../models/examination';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TeacherActivityService {
  private baseUrl = environment.apiUrl;
  private defaultInstructorId = 1; // Default instructor ID for testing

  constructor(private http: HttpClient) { }

  // Dashboard
  getDashboard(instructorId?: number | null): Observable<any> {
    // Since dashboard endpoint doesn't exist, we'll create a combined dashboard from existing endpoints
    return new Observable(observer => {
      // Get data from multiple endpoints to create dashboard
      Promise.all([
        this.getStudents().toPromise(),
        this.getCourses().toPromise(),
        this.getAnnouncements().toPromise(),
        this.getAttendance().toPromise()
      ]).then(([students, courses, announcements, attendance]) => {
        const dashboardData = {
          students: {
            count: students?.length || 0,
            data: students?.slice(0, 5) || [] // Show only first 5 students
          },
          courses: {
            count: courses?.length || 0,
            data: courses?.slice(0, 5) || [] // Show only first 5 courses
          },
          announcements: {
            count: announcements?.length || 0,
            data: announcements?.slice(0, 5) || [] // Show only first 5 announcements
          },
          attendance: {
            count: attendance?.length || 0,
            data: attendance?.slice(0, 5) || [] // Show only first 5 attendance records
          }
        };
        observer.next(dashboardData);
        observer.complete();
      }).catch(error => {
        observer.error(error);
      });
    });
  }

  // Students
  getStudents(instructorId?: number | null): Observable<any> {
    if (instructorId) {
      return this.http.get(`${this.baseUrl}/students?instructorId=${instructorId}`);
    } else {
      // Get all students (no instructor filter)
      return this.http.get(`${this.baseUrl}/students`);
    }
  }

  getStudentById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/students/${id}`);
  }

  createStudent(student: Partial<Student>): Observable<any> {
    return this.http.post(`${this.baseUrl}/students`, student);
  }

  updateStudent(id: number, student: Partial<Student>): Observable<any> {
    return this.http.put(`${this.baseUrl}/students/${id}`, student);
  }

  deleteStudent(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/students/${id}`);
  }

  // Courses
  getCourses(instructorId?: number | null): Observable<any> {
    if (instructorId) {
      return this.http.get(`${this.baseUrl}/courses?instructorId=${instructorId}`);
    } else {
      // Get all courses (no instructor filter)
      return this.http.get(`${this.baseUrl}/courses`);
    }
  }

  getCourseById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/courses/${id}`);
  }

  createCourse(course: Partial<Course>): Observable<any> {
    return this.http.post(`${this.baseUrl}/courses`, course);
  }

  updateCourse(id: number, course: Partial<Course>): Observable<any> {
    return this.http.put(`${this.baseUrl}/courses/${id}`, course);
  }

  deleteCourse(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/courses/${id}`);
  }

  // Announcements
  getAnnouncements(instructorId?: number | null): Observable<any> {
    if (instructorId) {
      return this.http.get(`${this.baseUrl}/announcements?instructorId=${instructorId}`);
    } else {
      // Get all announcements (no instructor filter)
      return this.http.get(`${this.baseUrl}/announcements`);
    }
  }

  getAnnouncementById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/announcements/${id}`);
  }

  createAnnouncement(announcement: Partial<Announcement>): Observable<any> {
    return this.http.post(`${this.baseUrl}/announcements`, announcement);
  }

  updateAnnouncement(id: number, announcement: Partial<Announcement>): Observable<any> {
    return this.http.put(`${this.baseUrl}/announcements/${id}`, announcement);
  }

  deleteAnnouncement(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/announcements/${id}`);
  }

  // Attendance
  getAttendance(instructorId?: number | null): Observable<any> {
    if (instructorId) {
      return this.http.get(`${this.baseUrl}/attendance?instructorId=${instructorId}`);
    } else {
      // Get all attendance records (no instructor filter)
      return this.http.get(`${this.baseUrl}/attendance`);
    }
  }

  getAttendanceById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/attendance/${id}`);
  }

  createAttendance(attendance: Partial<Attendance>): Observable<any> {
    return this.http.post(`${this.baseUrl}/attendance`, attendance);
  }

  updateAttendance(id: number, attendance: Partial<Attendance>): Observable<any> {
    return this.http.put(`${this.baseUrl}/attendance/${id}`, attendance);
  }

  deleteAttendance(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/attendance/${id}`);
  }

  // Examinations
  getExaminations(instructorId?: number | null): Observable<any> {
    if (instructorId) {
      return this.http.get(`${this.baseUrl}/examinations?instructorId=${instructorId}`);
    } else {
      // Get all examinations (no instructor filter)
      return this.http.get(`${this.baseUrl}/examinations`);
    }
  }

  getExaminationById(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/examinations/${id}`);
  }

  createExamination(examination: Partial<Examination>): Observable<any> {
    return this.http.post(`${this.baseUrl}/examinations`, examination);
  }

  updateExamination(id: number, examination: Partial<Examination>): Observable<any> {
    return this.http.put(`${this.baseUrl}/examinations/${id}`, examination);
  }

  deleteExamination(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/examinations/${id}`);
  }

  // Instructors
  getInstructors(): Observable<any> {
    return this.http.get(`${this.baseUrl}/instructors`);
  }

  // Departments
  getDepartments(): Observable<any> {
    return this.http.get(`${this.baseUrl}/departments`);
  }

  // Test endpoint
  testConnection(): Observable<any> {
    return this.http.get(`${this.baseUrl}/test`);
  }
}
