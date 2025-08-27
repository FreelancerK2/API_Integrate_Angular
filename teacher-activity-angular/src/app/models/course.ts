import { Student, Department } from './student';
import { Examination } from './examination';
import { Attendance } from './attendance';
import { Announcement } from './announcement';

export interface Course {
  id: number;
  name: string;
  description?: string;
  instructorId: number;
  instructor?: Instructor;
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
  enrolledStudents?: Student[];
  examinations?: Examination[];
  attendances?: Attendance[];
}

export interface Instructor {
  id: number;
  name: string;
  email: string;
  departmentId: number;
  department?: Department;
  createdAt: string;
  courses?: Course[];
  announcements?: Announcement[];
}
