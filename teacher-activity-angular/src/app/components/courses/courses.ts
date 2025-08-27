import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherActivityService } from '../../services/teacher-activity';
import { Course } from '../../models/course';

@Component({
  selector: 'app-courses',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './courses.html',
  styleUrls: ['./courses.scss']
})
export class CoursesComponent implements OnInit {
  courses: any[] = [];
  instructors: any[] = [];
  selectedInstructorId: number | null = null;
  loading = true;
  error: string | null = null;
  
  // Modal states
  showAddModal = false;
  showEditModal = false;
  selectedCourse: any = null;
  
  // Form data
  newCourse = {
    name: '',
    description: '',
    instructorId: 1
  };
  
  editCourseData = {
    id: 0,
    name: '',
    description: '',
    instructorId: 1
  };

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadInstructors();
    this.loadCourses();
  }

  loadInstructors(): void {
    this.teacherActivityService.getInstructors().subscribe({
      next: (data: any) => {
        this.instructors = data;
      },
      error: (error: any) => {
        console.error('Error loading instructors:', error);
      }
    });
  }

  loadCourses(): void {
    this.loading = true;
    this.error = null;

    console.log('Loading courses for instructor:', this.selectedInstructorId);
    this.teacherActivityService.getCourses(this.selectedInstructorId || null).subscribe({
      next: (data: any) => {
        console.log('Courses data received:', data);
        this.courses = data;
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading courses:', error);
        this.error = `Failed to load courses: ${error.message || error.statusText || 'Unknown error'}`;
        this.loading = false;
      }
    });
  }

  onInstructorChange(): void {
    this.loadCourses();
  }

  viewCourse(course: any): void {
    // For now, just show an alert with course details
    alert(`Course Details:\nName: ${course.name}\nDescription: ${course.description}\nInstructor: ${course.instructor?.name || 'N/A'}`);
  }

  addCourse(): void {
    this.showAddModal = true;
    this.newCourse = {
      name: '',
      description: '',
      instructorId: this.selectedInstructorId || 1
    };
  }

  saveNewCourse(): void {
    if (!this.newCourse.name) {
      alert('Please fill in the course name');
      return;
    }

    this.teacherActivityService.createCourse(this.newCourse).subscribe({
      next: (response: any) => {
        alert('Course added successfully!');
        this.showAddModal = false;
        this.loadCourses();
      },
      error: (error: any) => {
        console.error('Error creating course:', error);
        alert('Failed to create course. Please try again.');
      }
    });
  }

  editCourse(course: Course): void {
    this.selectedCourse = course;
    this.editCourseData = {
      id: course.id,
      name: course.name,
      description: course.description || '',
      instructorId: course.instructorId || this.selectedInstructorId || 1
    };
    this.showEditModal = true;
  }

  saveEditedCourse(): void {
    if (!this.editCourseData.name) {
      alert('Please fill in the course name');
      return;
    }

    this.teacherActivityService.updateCourse(this.editCourseData.id, this.editCourseData).subscribe({
      next: (response: any) => {
        alert('Course updated successfully!');
        this.showEditModal = false;
        this.loadCourses();
      },
      error: (error: any) => {
        console.error('Error updating course:', error);
        alert('Failed to update course. Please try again.');
      }
    });
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  closeEditModal(): void {
    this.showEditModal = false;
  }

  deleteCourse(courseId: number): void {
    if (confirm('Are you sure you want to delete this course?')) {
      this.teacherActivityService.deleteCourse(courseId).subscribe({
        next: (response: any) => {
          if (response.success) {
            this.courses = this.courses.filter(c => c.id !== courseId);
            alert('Course deleted successfully');
          } else {
            alert(response.message || 'Failed to delete course');
          }
        },
        error: (err: any) => {
          console.error('Error deleting course:', err);
          alert('Failed to delete course. Please try again.');
        }
      });
    }
  }

  retry(): void {
    this.loadCourses();
  }
}
