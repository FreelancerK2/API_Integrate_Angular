# Teacher Activity Management - Angular Frontend

A modern Angular application for managing teacher activities, including students, courses, announcements, attendance, and examinations. This frontend connects to the RtcWebApi TeacherActivity backend API.

## 🚀 Features

- **Dashboard**: Overview with statistics and recent data
- **Students Management**: CRUD operations for student records
- **Courses Management**: Manage course information and assignments
- **Announcements**: Post and manage announcements
- **Attendance Tracking**: Record and manage student attendance
- **Examinations**: Schedule and manage examinations
- **Modern UI**: Responsive design with beautiful styling
- **Real-time Data**: Live connection to backend API

## 📋 Prerequisites

- Node.js (v18 or higher)
- npm or yarn package manager
- Angular CLI (v17 or higher)
- .NET Core API running (RtcWebApi TeacherActivity)

## 🛠️ Installation

1. **Clone or navigate to the project directory:**

   ```bash
   cd teacher-activity-angular
   ```

2. **Install dependencies:**

   ```bash
   npm install
   ```

3. **Configure API connection:**
   - Open `src/environments/environment.ts`
   - Update the `apiUrl` to match your backend API URL:
   ```typescript
   export const environment = {
     production: false,
     apiUrl: 'https://localhost:7001/api/teacher-activity', // Update this URL
   };
   ```

## 🚀 Running the Application

1. **Start the development server:**

   ```bash
   npm start
   # or
   ng serve
   ```

2. **Open your browser and navigate to:**
   ```
   http://localhost:4200
   ```

## 📁 Project Structure

```
teacher-activity-angular/
├── src/
│   ├── app/
│   │   ├── components/
│   │   │   ├── dashboard/          # Dashboard component
│   │   │   ├── students/           # Students management
│   │   │   ├── courses/            # Courses management
│   │   │   ├── announcements/      # Announcements management
│   │   │   ├── attendance/         # Attendance tracking
│   │   │   └── examinations/       # Examinations management
│   │   ├── models/                 # TypeScript interfaces
│   │   │   ├── student.ts
│   │   │   ├── course.ts
│   │   │   ├── announcement.ts
│   │   │   ├── attendance.ts
│   │   │   └── examination.ts
│   │   ├── services/
│   │   │   └── teacher-activity.ts # API service
│   │   ├── app.component.ts        # Main app component
│   │   ├── app.routes.ts           # Routing configuration
│   │   └── app.config.ts           # App configuration
│   ├── environments/
│   │   ├── environment.ts          # Production environment
│   │   └── environment.development.ts # Development environment
│   └── styles.scss                 # Global styles
├── package.json
└── README.md
```

## 🔌 API Connection

The application connects to the TeacherActivity API with the following endpoints:

### Base URL

```
https://localhost:7001/api/teacher-activity
```

### Available Endpoints

#### Dashboard

- `GET /dashboard` - Get dashboard overview data

#### Students

- `GET /students` - Get all students
- `GET /students/{id}` - Get student by ID
- `POST /students` - Create new student
- `PUT /students/{id}` - Update student
- `DELETE /students/{id}` - Delete student

#### Courses

- `GET /courses` - Get all courses
- `GET /courses/{id}` - Get course by ID
- `POST /courses` - Create new course
- `PUT /courses/{id}` - Update course
- `DELETE /courses/{id}` - Delete course

#### Announcements

- `GET /announcements` - Get all announcements
- `GET /announcements/{id}` - Get announcement by ID
- `POST /announcements` - Create new announcement
- `PUT /announcements/{id}` - Update announcement
- `DELETE /announcements/{id}` - Delete announcement

#### Attendance

- `GET /attendance` - Get all attendance records
- `GET /attendance/{id}` - Get attendance by ID
- `POST /attendance` - Create new attendance record
- `PUT /attendance/{id}` - Update attendance record
- `DELETE /attendance/{id}` - Delete attendance record

#### Examinations

- `GET /examinations` - Get all examinations
- `GET /examinations/{id}` - Get examination by ID
- `POST /examinations` - Create new examination
- `PUT /examinations/{id}` - Update examination
- `DELETE /examinations/{id}` - Delete examination

## 🎨 UI Components

### Navigation

- Modern header with gradient background
- Responsive navigation menu
- Active state indicators

### Dashboard

- Statistics cards with icons
- Recent data sections
- Quick action buttons

### Data Tables

- Sortable columns
- Action buttons for CRUD operations
- Status badges
- Loading states

### Forms (Planned)

- Modal dialogs for add/edit operations
- Form validation
- Error handling

## 🔧 Configuration

### Environment Variables

Update the environment files to match your backend configuration:

```typescript
// src/environments/environment.ts
export const environment = {
  production: false,
  apiUrl: 'https://localhost:7001/api/teacher-activity',
};
```

### CORS Configuration

Ensure your backend API has CORS configured to allow requests from the Angular application:

```csharp
// In your .NET API Startup.cs or Program.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});
```

## 🚀 Deployment

### Build for Production

```bash
npm run build
```

### Build Output

The build output will be in the `dist/` folder, ready for deployment to any static hosting service.

## 🐛 Troubleshooting

### Common Issues

1. **CORS Errors**

   - Ensure your backend API has CORS configured
   - Check that the API URL is correct in environment files

2. **API Connection Failed**

   - Verify the backend API is running
   - Check the API URL in environment configuration
   - Ensure the API endpoints are accessible

3. **Build Errors**
   - Clear node_modules and reinstall: `rm -rf node_modules && npm install`
   - Update Angular CLI: `npm install -g @angular/cli@latest`

## 📝 Development Notes

### Adding New Features

1. Create new components using Angular CLI
2. Add routes in `app.routes.ts`
3. Create corresponding API methods in the service
4. Add TypeScript interfaces in the models folder

### Styling

- Global styles are in `src/styles.scss`
- Component-specific styles use SCSS
- Responsive design with CSS Grid and Flexbox

### State Management

- Currently using simple component state
- Consider adding NgRx for complex state management

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is part of the RtcWebApi TeacherActivity management system.

## 🆘 Support

For support and questions:

- Check the troubleshooting section
- Review the API documentation
- Contact the development team

---

**Happy Coding! 🎉**
