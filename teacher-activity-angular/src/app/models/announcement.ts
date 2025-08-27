import { Instructor } from './course';
import { Department } from './student';

export interface Announcement {
  id: number;
  title: string;
  content: string;
  authorId: number;
  author?: Instructor;
  departmentId?: number;
  department?: Department;
  createdAt: string;
  updatedAt?: string;
  isActive: boolean;
}

export enum AnnouncementType {
  General = 'General',
  Course = 'Course',
  Examination = 'Examination',
  Attendance = 'Attendance',
  Emergency = 'Emergency'
}

export enum AnnouncementPriority {
  Low = 'Low',
  Normal = 'Normal',
  High = 'High',
  Urgent = 'Urgent'
}
