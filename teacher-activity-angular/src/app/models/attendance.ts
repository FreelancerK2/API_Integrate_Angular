import { Student } from './student';
import { Course } from './course';

export interface Attendance {
  id: number;
  studentId: number;
  student?: Student;
  courseId: number;
  course?: Course;
  date: string;
  status: AttendanceStatus;
  remarks?: string;
  createdAt: string;
  updatedAt?: string;
}

export enum AttendanceStatus {
  Present = 'Present',
  Absent = 'Absent',
  Late = 'Late',
  Excused = 'Excused'
}
