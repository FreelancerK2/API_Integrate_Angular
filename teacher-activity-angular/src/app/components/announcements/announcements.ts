import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TeacherActivityService } from '../../services/teacher-activity';
import { Announcement } from '../../models/announcement';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './announcements.html',
  styleUrls: ['./announcements.scss']
})
export class AnnouncementsComponent implements OnInit {
  announcements: any[] = [];
  instructors: any[] = [];
  selectedInstructorId: number | null = null;
  loading = true;
  error: string | null = null;
  
  // Modal states
  showAddModal = false;
  showEditModal = false;
  selectedAnnouncement: any = null;
  
  // Form data
  newAnnouncement = {
    title: '',
    content: '',
    instructorId: 1,
    courseId: null as number | null
  };
  
  editAnnouncementData = {
    id: 0,
    title: '',
    content: '',
    instructorId: 1,
    courseId: null as number | null
  };

  constructor(private teacherActivityService: TeacherActivityService) {}

  ngOnInit(): void {
    this.loadInstructors();
    this.loadAnnouncements();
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

  loadAnnouncements(): void {
    this.loading = true;
    this.error = null;

    console.log('Loading announcements for instructor:', this.selectedInstructorId);
    this.teacherActivityService.getAnnouncements(this.selectedInstructorId || null).subscribe({
      next: (data: any) => {
        console.log('Announcements data received:', data);
        this.announcements = data;
        this.loading = false;
      },
      error: (error: any) => {
        console.error('Error loading announcements:', error);
        this.error = `Failed to load announcements: ${error.message || error.statusText || 'Unknown error'}`;
        this.loading = false;
      }
    });
  }

  onInstructorChange(): void {
    this.loadAnnouncements();
  }

  viewAnnouncement(announcement: any): void {
    // For now, just show an alert with announcement details
    alert(`Announcement Details:\nTitle: ${announcement.title}\nContent: ${announcement.content}\nAuthor: ${announcement.author?.name || 'N/A'}`);
  }

  addAnnouncement(): void {
    this.showAddModal = true;
    this.newAnnouncement = {
      title: '',
      content: '',
      instructorId: this.selectedInstructorId || 1,
      courseId: null
    };
  }

  saveNewAnnouncement(): void {
    if (!this.newAnnouncement.title || !this.newAnnouncement.content) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.createAnnouncement(this.newAnnouncement).subscribe({
      next: (response: any) => {
        alert('Announcement added successfully!');
        this.showAddModal = false;
        this.loadAnnouncements();
      },
      error: (error: any) => {
        console.error('Error creating announcement:', error);
        alert('Failed to create announcement. Please try again.');
      }
    });
  }

  editAnnouncement(announcement: Announcement): void {
    this.selectedAnnouncement = announcement;
    this.editAnnouncementData = {
      id: announcement.id,
      title: announcement.title,
      content: announcement.content,
      instructorId: announcement.authorId || this.selectedInstructorId || 1,
      courseId: announcement.departmentId || null
    };
    this.showEditModal = true;
  }

  saveEditedAnnouncement(): void {
    if (!this.editAnnouncementData.title || !this.editAnnouncementData.content) {
      alert('Please fill in all required fields');
      return;
    }

    this.teacherActivityService.updateAnnouncement(this.editAnnouncementData.id, this.editAnnouncementData).subscribe({
      next: (response: any) => {
        alert('Announcement updated successfully!');
        this.showEditModal = false;
        this.loadAnnouncements();
      },
      error: (error: any) => {
        console.error('Error updating announcement:', error);
        alert('Failed to update announcement. Please try again.');
      }
    });
  }

  closeAddModal(): void {
    this.showAddModal = false;
  }

  closeEditModal(): void {
    this.showEditModal = false;
  }

  deleteAnnouncement(announcementId: number): void {
    if (confirm('Are you sure you want to delete this announcement?')) {
      this.teacherActivityService.deleteAnnouncement(announcementId).subscribe({
        next: (response: any) => {
          if (response.success) {
            this.announcements = this.announcements.filter(a => a.id !== announcementId);
            alert('Announcement deleted successfully');
          } else {
            alert(response.message || 'Failed to delete announcement');
          }
        },
        error: (err: any) => {
          console.error('Error deleting announcement:', err);
          alert('Failed to delete announcement. Please try again.');
        }
      });
    }
  }

  retry(): void {
    this.loadAnnouncements();
  }
}
