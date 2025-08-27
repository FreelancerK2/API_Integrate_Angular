import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherActivityService } from '../../services/teacher-activity';
import { Examination } from '../../models/examination';

@Component({
  selector: 'app-examinations',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './examinations.html',
  styleUrls: ['./examinations.scss']
})
export class ExaminationsComponent implements OnInit {
  examinations: any[] = [];
  courses: any[] = [];
  loading = true;
  error: string | null = null;
  
  // Modal states
  showAddModal = false;
  showEditModal = false;
  selectedExamination: any = null;
  
  // Form data
  newExamination = {
    title: '',
    description: '',
    courseId: 1,
    examDate: new Date().toISOString().split('T')[0],
    duration: '02:00'
  };
  
  editExaminationData = {
    id: 0,
    title: '',
    description: '',
    courseId: 1,
    examDate: new Date().toISOString().split('T')[0],
    duration: '02:00'
  };

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadCourses();
    this.loadExaminations();
  }

  loadCourses(): void {
    this.teacherActivityService.getCourses().subscribe({
      next: (data: any) => {
        this.courses = data;
      },
      error: (error: any) => {
        console.error('Error loading courses:', error);
      }
    });
  }

  loadExaminations(): void {
    this.loading = true;
    this.error = null;

    this.teacherActivityService.getExaminations().subscribe({
      next: (data: any) => {
        console.log('Examinations data received:', data);
        // Handle both direct array and wrapped response
        if (data && data.value) {
          this.examinations = data.value;
          console.log('Number of records (from value):', data.value?.length || 0);
        } else {
          this.examinations = data;
          console.log('Number of records (direct):', data?.length || 0);
        }
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading examinations:', error);
        this.error = 'Failed to load examinations';
        this.loading = false;
      }
    });
  }

  viewExamination(examination: any): void {
    // For now, just show an alert with examination details
    alert(`Examination Details:\nTitle: ${examination.title}\nDescription: ${examination.description}\nCourse: ${examination.course?.name || 'N/A'}\nDate: ${examination.examDate}`);
  }

  addExamination(): void {
    this.showAddModal = true;
    this.newExamination = {
      title: '',
      description: '',
      courseId: 1,
      examDate: new Date().toISOString().split('T')[0],
      duration: '02:00'
    };
  }

  saveNewExamination(): void {
    if (!this.newExamination.title || !this.newExamination.courseId) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.createExamination(this.newExamination).subscribe({
      next: (response: any) => {
        alert('Examination scheduled successfully!');
        this.showAddModal = false;
        this.loadExaminations();
      },
      error: (error: any) => {
        console.error('Error creating examination:', error);
        alert('Failed to schedule examination. Please try again.');
      }
    });
  }

  editExamination(examination: Examination): void {
    this.selectedExamination = examination;
    this.editExaminationData = {
      id: examination.id,
      title: examination.title,
      description: examination.description || '',
      courseId: examination.courseId || 1,
      examDate: examination.examDate ? new Date(examination.examDate).toISOString().split('T')[0] : new Date().toISOString().split('T')[0],
      duration: examination.duration || '02:00'
    };
    this.showEditModal = true;
  }

  saveEditedExamination(): void {
    if (!this.editExaminationData.title || !this.editExaminationData.courseId) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.updateExamination(this.editExaminationData.id, this.editExaminationData).subscribe({
      next: (response: any) => {
        alert('Examination updated successfully!');
        this.showEditModal = false;
        this.loadExaminations();
      },
      error: (error: any) => {
        console.error('Error updating examination:', error);
        alert('Failed to update examination. Please try again.');
      }
    });
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  closeEditModal(): void {
    this.showEditModal = false;
  }

  deleteExamination(examinationId: number): void {
    if (confirm('Are you sure you want to delete this examination?')) {
      this.teacherActivityService.deleteExamination(examinationId).subscribe({
        next: (response: any) => {
          if (response.success) {
            this.examinations = this.examinations.filter(e => e.id !== examinationId);
            alert('Examination deleted successfully');
          } else {
            alert(response.message || 'Failed to delete examination');
          }
        },
        error: (err: any) => {
          console.error('Error deleting examination:', err);
          alert('Failed to delete examination. Please try again.');
        }
      });
    }
  }

  retry(): void {
    this.loadExaminations();
  }

  getStatusText(isActive: boolean): string {
    return isActive ? 'Active' : 'Inactive';
  }

  getStatusClass(isActive: boolean): string {
    return isActive ? 'active' : 'inactive';
  }
}
