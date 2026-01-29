# EventEase - Quick Start Guide

## Project Location
```
D:\Workspace\EventEase
```

## Prerequisites
- .NET 9.0 SDK or higher
- Windows PowerShell or Command Prompt

## Quick Start Commands

### 1. Navigate to Project
```powershell
cd D:\Workspace\EventEase
```

### 2. Build the Project
```powershell
dotnet build
```

**Expected Result**: 0 errors, 19 warnings (all non-critical)

### 3. Run Development Server
```powershell
dotnet watch run
```

**Expected Result**: Server runs on `https://localhost:7XXX`

### 4. Access Application
Open your browser and navigate to:
- **Home**: `https://localhost:7XXX/`
- **Register**: `https://localhost:7XXX/register/1`
- **Event Details**: `https://localhost:7XXX/events/1`

## Project Features

### Pages Available
- `/` - Home page with event listing
- `/register/{eventId}` - Registration page
- `/events/{eventId}` - Event details with attendance tracking
- `/notfound` - 404 error page

### Components
- **EventCard**: Displays event information with register button
- **RegistrationForm**: User registration form with validation
- **AttendanceTracker**: Attendance management and statistics

### Key Features
1. **Event Listing**: Browse available events
2. **User Registration**: Register for events with validation
3. **Attendance Tracking**: Mark attendees and view statistics
4. **Session Management**: Track user state
5. **Input Validation**: Email, phone, and name validation
6. **Error Handling**: User-friendly error messages

## Git Repository

### Initialize Remote (GitHub)
```powershell
git remote add origin https://github.com/yourusername/EventEase.git
git push -u origin master
```

### View Commits
```powershell
git log --oneline
```

## Testing the Application

### Test Registration
1. Go to home page: `/`
2. Click "Register" button on any event card
3. Fill in the form:
   - Full Name: John Doe
   - Email: john@example.com
   - Phone: 555-123-4567
4. Click "Complete Registration"
5. Should redirect to home page with success message

### Test Validation
1. Try to register with invalid data:
   - Empty Full Name → Error message
   - Invalid email format → Error message
   - Invalid phone format → Error message
2. Form prevents submission until all fields are valid

### Test Attendance Tracking
1. Go to `/events/1`
2. See list of registered attendees
3. Click "Mark Attended" to toggle attendance
4. Watch statistics update in real-time

### Test Routing
- Navigate to `/` → Shows home page
- Navigate to `/register/1` → Shows registration for event 1
- Navigate to `/events/1` → Shows event details
- Navigate to `/invalid` → Shows 404 page

## Documentation Files

- **README.md** - Comprehensive project documentation
- **COPILOT_SUMMARY.md** - Detailed Copilot assistance breakdown
- **ASSIGNMENT_SUBMISSION.md** - Assignment requirements mapping
- **VERIFICATION_CHECKLIST.md** - Complete verification checklist
- **QUICKSTART.md** - This file

## Troubleshooting

### Build Fails
```powershell
# Clean and rebuild
dotnet clean
dotnet build
```

### Port Already in Use
The app will use the next available port. Check the console for the actual URL.

### Bootstrap Not Loading
Ensure wwwroot/lib/bootstrap files are present. The template includes them by default.

### Validation Not Working
Check that email and phone inputs match the expected formats:
- Email: Valid email address (standard format)
- Phone: 10 digits, XXX-XXX-XXXX, or (XXX) XXX-XXXX

## Project Structure

```
EventEase/
├── Components/           # Reusable UI components
│   ├── EventCard.razor
│   ├── RegistrationForm.razor
│   └── AttendanceTracker.razor
├── Pages/               # Page components
│   ├── Index.razor
│   ├── Register.razor
│   ├── EventDetails.razor
│   └── NotFound.razor
├── Services/            # Business logic
│   ├── EventService.cs
│   ├── RegistrationService.cs
│   └── SessionService.cs
├── Models/              # Data models
│   ├── Event.cs
│   ├── User.cs
│   └── Registration.cs
├── Layout/              # Layout components
│   ├── MainLayout.razor
│   └── NavMenu.razor
├── README.md            # Project documentation
├── COPILOT_SUMMARY.md   # Copilot assistance details
└── Program.cs           # Application entry point
```

## API/Service Methods

### EventService
- `GetAllEventsAsync()` - Get all events
- `GetEventByIdAsync(id)` - Get specific event
- `CreateEventAsync(event)` - Create new event
- `UpdateEventAsync(event)` - Update event
- `DeleteEventAsync(id)` - Delete event

### RegistrationService
- `RegisterUserAsync(user)` - Register new user
- `RegisterUserToEventAsync(userId, eventId)` - Register for event
- `GetUserRegistrationsAsync(userId)` - Get user's registrations
- `MarkAttendanceAsync(registrationId, attended)` - Mark attendance
- `GetEventAttendanceAsync(eventId)` - Get event attendees

### SessionService
- `LoginAsync(user)` - Log in user
- `LogoutAsync()` - Log out user
- `GetCurrentUserAsync()` - Get current user
- `IsUserLoggedInAsync()` - Check if logged in

## Sample Data

Three sample events are pre-loaded:
1. **Tech Conference 2026** - March 15, San Francisco (245/500 registered)
2. **Web Development Workshop** - February 20, New York (48/50 registered)
3. **Networking Mixer** - February 28, Seattle (67/100 registered)

## Performance Notes

- Singleton services for efficient state management
- Async/await for non-blocking operations
- Bootstrap progress bars for visual feedback
- Efficient LINQ queries for data filtering
- Component parameter caching

## Browser Compatibility

- Chrome 90+
- Firefox 88+
- Edge 90+
- Safari 14+

## Support

For issues or questions:
1. Check README.md for detailed documentation
2. Review COPILOT_SUMMARY.md for development details
3. Check build output for specific error messages

## Next Steps

1. Create GitHub repository
2. Push code: `git push -u origin master`
3. Run application locally
4. Test all features
5. Submit GitHub link to instructor

---

**Project Status**: ✅ Complete and Ready  
**Last Updated**: January 29, 2026  
**Framework**: Blazor WebAssembly (.NET 9.0)
