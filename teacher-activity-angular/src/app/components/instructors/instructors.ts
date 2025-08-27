import { Component, OnInit } from '@angular/core';
import { NgForm, FormsModule } from '@angular/forms';
import { NgIf, NgFor } from '@angular/common';
import { InstructorService, Instructor, Department, CreateInstructorRequest } from '../../services/instructor.service';

@Component({
  selector: 'app-instructors',
  templateUrl: './instructors.html',
  styleUrls: ['./instructors.scss'],
  imports: [NgIf, NgFor, FormsModule],
  standalone: true
})
export class InstructorsComponent implements OnInit {
  instructors: Instructor[] = [];
  departments: Department[] = [];
  selectedDepartmentId: number | null = null;
  loading = false;
  error = '';
  showAddModal = false;
  
  newInstructor: Partial<CreateInstructorRequest> = {
    name: '',
    email: '',
    departmentId: 0,
    phoneNumber: '',
    createUserAccount: false,
    password: ''
  };

  constructor(private instructorService: InstructorService) {}

  ngOnInit() {
    this.loadInstructors();
    this.loadDepartments();
  }

  async loadInstructors() {
    this.loading = true;
    this.error = '';
    
    try {
      this.instructorService.getInstructors().subscribe({
        next: (data) => {
          this.instructors = data;
          this.loading = false;
        },
        error: (error) => {
          console.error('Error loading instructors:', error);
          this.error = 'Failed to load instructors. Please try again.';
          this.loading = false;
        }
      });
    } catch (error) {
      this.error = 'Failed to load instructors. Please try again.';
      console.error('Error loading instructors:', error);
      this.loading = false;
    }
  }

  async loadDepartments() {
    try {
      this.instructorService.getDepartments().subscribe({
        next: (data) => {
          this.departments = data;
        },
        error: (error) => {
          console.error('Error loading departments:', error);
        }
      });
    } catch (error) {
      console.error('Error loading departments:', error);
    }
  }

  onDepartmentChange() {
    this.filterInstructors();
  }

  filterInstructors() {
    // In a real application, you would filter on the server side
    // For now, we'll just reload the data
    this.loadInstructors();
  }

  addInstructor() {
    this.showAddModal = true;
    this.newInstructor = {
      name: '',
      email: '',
      departmentId: 0,
      phoneNumber: '',
      createUserAccount: false,
      password: ''
    };
  }

  closeAddModal() {
    this.showAddModal = false;
  }

  async saveNewInstructor() {
    if (!this.newInstructor.name || !this.newInstructor.email || !this.newInstructor.departmentId) {
      this.error = 'Please fill in all required fields.';
      return;
    }

    try {
      const instructorData: CreateInstructorRequest = {
        name: this.newInstructor.name,
        email: this.newInstructor.email,
        departmentId: this.newInstructor.departmentId,
        phoneNumber: this.newInstructor.phoneNumber,
        createUserAccount: this.newInstructor.createUserAccount || false,
        password: this.newInstructor.password
      };

      this.instructorService.createInstructor(instructorData).subscribe({
        next: (response) => {
          console.log('Instructor created successfully:', response);
          this.closeAddModal();
          this.loadInstructors(); // Reload the list
        },
        error: (error) => {
          console.error('Error creating instructor:', error);
          this.error = error.error?.message || 'Failed to create instructor. Please try again.';
        }
      });
    } catch (error) {
      this.error = 'Failed to create instructor. Please try again.';
      console.error('Error creating instructor:', error);
    }
  }

  viewInstructor(instructor: Instructor) {
    console.log('Viewing instructor:', instructor);
    // Implement view functionality
    alert(`Viewing instructor: ${instructor.name}\nEmail: ${instructor.email}\nDepartment: ${instructor.department?.name || 'Not Assigned'}`);
  }

  editInstructor(instructor: Instructor) {
    console.log('Editing instructor:', instructor);
    // Implement edit functionality
    alert(`Editing instructor: ${instructor.name}\nThis would open an edit modal with pre-filled data.`);
  }

  async deleteInstructor(id: number) {
    if (confirm('Are you sure you want to delete this instructor?')) {
      try {
        this.instructorService.deleteInstructor(id).subscribe({
          next: (response) => {
            console.log('Instructor deleted successfully');
            this.loadInstructors(); // Reload the list
          },
          error: (error) => {
            console.error('Error deleting instructor:', error);
            this.error = error.error?.message || 'Failed to delete instructor. Please try again.';
          }
        });
      } catch (error) {
        this.error = 'Failed to delete instructor. Please try again.';
        console.error('Error deleting instructor:', error);
      }
    }
  }

  retry() {
    this.loadInstructors();
  }
}
