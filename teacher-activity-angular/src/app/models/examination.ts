import { Course } from './course';
import { ExaminationResult } from './student';

export interface Examination {
  id: number;
  title: string;
  description?: string;
  courseId: number;
  course?: Course;
  examDate: string;
  duration: string; // TimeSpan as string
  isActive: boolean;
  createdAt: string;
  updatedAt?: string;
  results?: ExaminationResult[];
}
