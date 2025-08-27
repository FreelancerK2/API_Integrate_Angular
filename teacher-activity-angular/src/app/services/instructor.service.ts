import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Instructor {
  id: number;
  name: string;
  email: string;
  departmentId?: number;
  department?: Department;
  specialization?: string;
  phone?: string;
  isActive?: boolean;
  createdAt?: string;
  courseCount?: number;
  announcementCount?: number;
}

export interface Department {
  id: number;
  name: string;
}

export interface CreateInstructorRequest {
  name: string;
  email: string;
  departmentId: number;
  phoneNumber?: string;
  createUserAccount?: boolean;
  password?: string;
}

export interface UpdateInstructorRequest {
  name: string;
  email: string;
  departmentId?: number;
}

@Injectable({
  providedIn: 'root'
})
export class InstructorService {
  private apiUrl = 'http://172.104.190.114/api/instructor/instructors';

  constructor(private http: HttpClient) { }

  // Get all instructors
  getInstructors(): Observable<Instructor[]> {
    return this.http.get<Instructor[]>(this.apiUrl);
  }

  // Get instructor by ID
  getInstructor(id: number): Observable<Instructor> {
    return this.http.get<Instructor>(`${this.apiUrl}/${id}`);
  }

  // Create new instructor
  createInstructor(instructor: CreateInstructorRequest): Observable<any> {
    return this.http.post(this.apiUrl, instructor);
  }

  // Update instructor
  updateInstructor(id: number, instructor: UpdateInstructorRequest): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, instructor);
  }

  // Delete instructor
  deleteInstructor(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  // Get departments
  getDepartments(): Observable<Department[]> {
    return this.http.get<Department[]>(`${this.apiUrl}/departments`);
  }
}
