import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherActivityService } from '../../services/teacher-activity';
import { Student } from '../../models/student';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './students.html',
  styleUrls: ['./students.scss']
})
export class StudentsComponent implements OnInit {
  students: any[] = [];
  loading = true;
  error: string | null = null;
  
  // Modal states
  showAddModal = false;
  showEditModal = false;
  selectedStudent: any = null;
  
  // Form data
  newStudent = {
    name: '',
    email: '',
    idCard: '',
    departmentId: 1
  };
  
  editStudentData = {
    id: 0,
    name: '',
    email: '',
    idCard: '',
    departmentId: 1
  };

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.loading = true;
    this.error = null;

    this.teacherActivityService.getStudents().subscribe({
      next: (data: any) => {
        this.students = data;
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading students:', error);
        this.error = 'Failed to load students';
        this.loading = false;
      }
    });
  }

  addStudent(): void {
    this.showAddModal = true;
    this.newStudent = {
      name: '',
      email: '',
      idCard: '',
      departmentId: 1
    };
  }

  saveNewStudent(): void {
    if (!this.newStudent.name || !this.newStudent.email) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.createStudent(this.newStudent).subscribe({
      next: (response: any) => {
        alert('Student added successfully!');
        this.showAddModal = false;
        this.loadStudents();
      },
      error: (error: any) => {
        console.error('Error creating student:', error);
        alert('Failed to create student. Please try again.');
      }
    });
  }

  viewStudent(student: any): void {
    // For now, just show an alert with student details
    alert(`Student Details:\nName: ${student.name}\nEmail: ${student.email}\nID Card: ${student.idCard}`);
  }

  editStudent(student: any): void {
    this.selectedStudent = student;
    this.editStudentData = {
      id: student.id,
      name: student.name,
      email: student.email,
      idCard: student.idCard,
      departmentId: student.departmentId || 1
    };
    this.showEditModal = true;
  }

  saveEditedStudent(): void {
    if (!this.editStudentData.name || !this.editStudentData.email) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.updateStudent(this.editStudentData.id, this.editStudentData).subscribe({
      next: (response: any) => {
        alert('Student updated successfully!');
        this.showEditModal = false;
        this.loadStudents();
      },
      error: (error: any) => {
        console.error('Error updating student:', error);
        alert('Failed to update student. Please try again.');
      }
    });
  }

  deleteStudent(studentId: number): void {
    if (confirm('Are you sure you want to delete this student?')) {
      this.teacherActivityService.deleteStudent(studentId).subscribe({
        next: (response: any) => {
          alert('Student deleted successfully!');
          this.students = this.students.filter(s => s.id !== studentId);
        },
        error: (error: any) => {
          console.error('Error deleting student:', error);
          alert('Failed to delete student. Please try again.');
        }
      });
    }
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  closeEditModal(): void {
    this.showEditModal = false;
  }

  retry(): void {
    this.loadStudents();
  }
}
