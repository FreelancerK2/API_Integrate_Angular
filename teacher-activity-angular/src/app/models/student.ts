import { Course } from './course';
import { Attendance } from './attendance';
import { Examination } from './examination';

export interface Student {
  id: number;
  name: string;
  email: string;
  idCard: string;
  departmentId: number;
  department?: Department;
  createdAt: string;
  enrolledCourses?: Course[];
  attendances?: Attendance[];
  examinationResults?: ExaminationResult[];
}

export interface Department {
  id: number;
  name: string;
  description?: string;
  students?: Student[];
}

export interface ExaminationResult {
  id: number;
  studentId: number;
  examinationId: number;
  score: number;
  remarks?: string;
  createdAt: string;
  student?: Student;
  examination?: Examination;
}
