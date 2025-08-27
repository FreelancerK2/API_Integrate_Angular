import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherActivityService } from '../../services/teacher-activity';
import { Attendance, AttendanceStatus } from '../../models/attendance';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './attendance.html',
  styleUrls: ['./attendance.scss']
})
export class AttendanceComponent implements OnInit {
  attendanceRecords: any[] = [];
  instructors: any[] = [];
  students: any[] = [];
  courses: any[] = [];
  selectedInstructorId: number | null = null;
  loading = true;
  error: string | null = null;
  
  // Modal states
  showAddModal = false;
  showEditModal = false;
  selectedRecord: any = null;
  
  // Form data
  newAttendance = {
    studentId: 1,
    courseId: 1,
    date: new Date().toISOString().split('T')[0],
    status: AttendanceStatus.Present,
    remarks: ''
  };
  
  editAttendanceData = {
    id: 0,
    studentId: 1,
    courseId: 1,
    date: new Date().toISOString().split('T')[0],
    status: AttendanceStatus.Present,
    remarks: ''
  };

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadInstructors();
    this.loadStudents();
    this.loadCourses();
    this.loadAttendance();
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

  loadStudents(): void {
    this.teacherActivityService.getStudents().subscribe({
      next: (data: any) => {
        this.students = data;
      },
      error: (error: any) => {
        console.error('Error loading students:', error);
      }
    });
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

  viewAttendance(record: any): void {
    // For now, just show an alert with attendance details
    alert(`Attendance Details:\nStudent: ${record.student?.name || 'N/A'}\nCourse: ${record.course?.name || 'N/A'}\nDate: ${record.date}\nStatus: ${record.status}`);
  }

  loadAttendance(): void {
    this.loading = true;
    this.error = null;

    this.teacherActivityService.getAttendance(this.selectedInstructorId || null).subscribe({
      next: (data: any) => {
        console.log('Attendance data received:', data);
        // Handle both direct array and wrapped response
        if (data && data.value) {
          this.attendanceRecords = data.value;
          console.log('Number of records (from value):', data.value?.length || 0);
        } else {
          this.attendanceRecords = data;
          console.log('Number of records (direct):', data?.length || 0);
        }
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading attendance:', error);
        this.error = 'Failed to load attendance';
        this.loading = false;
      }
    });
  }

  onInstructorChange(): void {
    this.loadAttendance();
  }

  addAttendance(): void {
    this.showAddModal = true;
    this.newAttendance = {
      studentId: 1,
      courseId: 1,
      date: new Date().toISOString().split('T')[0],
      status: AttendanceStatus.Present,
      remarks: ''
    };
  }

  saveNewAttendance(): void {
    if (!this.newAttendance.studentId || !this.newAttendance.courseId) {
      alert('Please select student and course');
      return;
    }

    this.teacherActivityService.createAttendance(this.newAttendance).subscribe({
      next: (response: any) => {
        alert('Attendance record added successfully!');
        this.showAddModal = false;
        this.loadAttendance();
      },
      error: (error: any) => {
        console.error('Error creating attendance record:', error);
        alert('Failed to create attendance record. Please try again.');
      }
    });
  }

  editAttendance(record: Attendance): void {
    this.selectedRecord = record;
    this.editAttendanceData = {
      id: record.id,
      studentId: record.student?.id || 1,
      courseId: record.course?.id || 1,
      date: record.date ? new Date(record.date).toISOString().split('T')[0] : new Date().toISOString().split('T')[0],
      status: record.status || AttendanceStatus.Present,
      remarks: record.remarks || ''
    };
    this.showEditModal = true;
  }

  saveEditedAttendance(): void {
    if (!this.editAttendanceData.studentId || !this.editAttendanceData.courseId) {
      alert('Please select student and course');
      return;
    }

    this.teacherActivityService.updateAttendance(this.editAttendanceData.id, this.editAttendanceData).subscribe({
      next: (response: any) => {
        alert('Attendance record updated successfully!');
        this.showEditModal = false;
        this.loadAttendance();
      },
      error: (error: any) => {
        console.error('Error updating attendance record:', error);
        alert('Failed to update attendance record. Please try again.');
      }
    });
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  closeEditModal(): void {
    this.showEditModal = false;
  }

  deleteAttendance(recordId: number): void {
    if (confirm('Are you sure you want to delete this attendance record?')) {
      this.teacherActivityService.deleteAttendance(recordId).subscribe({
        next: (response: any) => {
          if (response.success) {
            this.attendanceRecords = this.attendanceRecords.filter(r => r.id !== recordId);
            alert('Attendance record deleted successfully');
          } else {
            alert(response.message || 'Failed to delete attendance record');
          }
        },
        error: (err: any) => {
          console.error('Error deleting attendance record:', err);
          alert('Failed to delete attendance record. Please try again.');
        }
      });
    }
  }

  retry(): void {
    this.loadAttendance();
  }

  getStatusText(status: number): string {
    switch (status) {
      case 1: return 'Present';
      case 2: return 'Late';
      case 3: return 'Absent';
      default: return 'Unknown';
    }
  }

  getStatusClass(status: number): string {
    switch (status) {
      case 1: return 'present';
      case 2: return 'late';
      case 3: return 'absent';
      default: return 'unknown';
    }
  }
}
