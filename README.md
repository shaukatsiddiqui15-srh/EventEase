# EventEase - Event Management Application

## Project Overview

EventEase is a comprehensive Blazor WebAssembly application designed for managing events, registrations, and attendance tracking. Built with Microsoft's latest technologies, it demonstrates modern web development practices including component-based architecture, state management, routing, and input validation.

## Features

### 1. Event Card Component (with Two-Way Data Binding)
- **Display Events**: Beautiful card-based UI showcasing event details
- **Dynamic Content**: Title, description, date, location, and capacity information
- **Progress Tracking**: Visual progress bar showing registration capacity
- **Interactive Buttons**: Register button with sold-out state management
- **Responsive Design**: Mobile-friendly layout using Bootstrap

### 2. Routing Implementation
- **Home Page** (`/`): Lists all available events
- **Registration Page** (`/register/{eventId}`): Detailed event information and registration form
- **Event Details Page** (`/events/{eventId}`): View event attendees and track attendance
- **404 Page** (`/notfound`): User-friendly error page for invalid routes
- **Navigation Menu**: Easy access to key pages

### 3. Registration Form with Validation
- **Input Validation**:
  - Full Name (required, non-empty string)
  - Email (required, valid email format)
  - Phone (required, valid phone format: 10 digits, XXX-XXX-XXXX, or (XXX) XXX-XXXX)
- **Error Handling**: Real-time validation feedback with error messages
- **User Feedback**: Success/error alerts during registration
- **Capacity Management**: Prevents registration when event is at full capacity

### 4. State Management (Session Service)
- **User Sessions**: Track logged-in user information
- **Session Events**: Notify components of session changes
- **Async Operations**: Full async/await support for non-blocking operations
- **Service Architecture**: Singleton services for application-wide state

### 5. Attendance Tracker
- **Registration List**: View all attendees for an event
- **Attendance Toggle**: Mark attendees as attended or absent
- **Attendance Summary**: 
  - Total registered attendees
  - Number who attended
  - Number who didn't show
  - Attendance rate percentage
- **Real-Time Updates**: Dynamic UI updates when attendance is toggled

## Project Structure

```
EventEase/
├── Components/
│   ├── EventCard.razor              # Event card display component
│   ├── RegistrationForm.razor       # Registration form component
│   └── AttendanceTracker.razor      # Attendance tracking component
├── Models/
│   ├── Event.cs                     # Event data model
│   ├── User.cs                      # User data model
│   └── Registration.cs              # Registration data model
├── Services/
│   ├── EventService.cs              # Event management service
│   ├── RegistrationService.cs       # Registration and attendance service
│   └── SessionService.cs            # Session state management service
├── Pages/
│   ├── Index.razor                  # Home page (list events)
│   ├── Register.razor               # Registration page
│   ├── EventDetails.razor           # Event details and attendance page
│   └── NotFound.razor               # 404 error page
├── Layout/
│   ├── MainLayout.razor             # Main layout component
│   ├── MainLayout.razor.css         # Layout styles
│   ├── NavMenu.razor                # Navigation menu
│   └── NavMenu.razor.css            # Navigation styles
├── wwwroot/                         # Static assets
├── Program.cs                       # Application entry point
├── App.razor                        # Root component with routing
├── _Imports.razor                   # Global using statements
└── EventEase.csproj                 # Project configuration
```

## Technical Stack

- **Framework**: Blazor WebAssembly (.NET 9.0)
- **Language**: C# with Razor components
- **Styling**: Bootstrap 5
- **Architecture**: Component-based with service layer
- **State Management**: Singleton services
- **Data Validation**: Custom validation logic

## Data Models

### Event Model
```csharp
public class Event
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Date { get; set; }
    public string Location { get; set; }
    public int MaxCapacity { get; set; }
    public int RegisteredCount { get; set; }
    public string ImageUrl { get; set; }
}
```

### User Model
```csharp
public class User
{
    public int Id { get; set; }
    public string Email { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public DateTime RegistrationDate { get; set; }
}
```

### Registration Model
```csharp
public class Registration
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EventId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public bool HasAttended { get; set; }
    public User User { get; set; }
    public Event Event { get; set; }
}
```

## Services

### EventService
- `GetAllEventsAsync()`: Retrieve all events
- `GetEventByIdAsync(int id)`: Get specific event
- `CreateEventAsync(Event)`: Create new event
- `UpdateEventAsync(Event)`: Update event details
- `DeleteEventAsync(int id)`: Delete an event

### RegistrationService
- `RegisterUserAsync(User)`: Register a new user
- `RegisterUserToEventAsync(int userId, int eventId)`: Register user for event
- `GetUserRegistrationsAsync(int userId)`: Get user's registrations
- `MarkAttendanceAsync(int registrationId, bool attended)`: Track attendance
- `GetEventAttendanceAsync(int eventId)`: Get event attendees

### SessionService
- `LoginAsync(User)`: Log in a user
- `LogoutAsync()`: Log out current user
- `GetCurrentUserAsync()`: Get logged-in user
- `IsUserLoggedInAsync()`: Check if user is logged in
- `OnSessionChanged`: Event fired when session changes

## Building and Running

### Prerequisites
- .NET 9.0 SDK or higher
- A code editor (VS Code, Visual Studio, or similar)

### Build the Project
```bash
cd EventEase
dotnet build
```

### Run the Development Server
```bash
dotnet watch run
```

The application will open at `https://localhost:7XXX` (see console for exact port).

## How Copilot Assisted in Development

### 1. Component Generation
**Step**: Creating the EventCard component  
**Copilot Assistance**: Generated the foundational structure with parameter definitions, CSS styling, and event callbacks. Provided best practices for component organization and Bootstrap integration.

### 2. Service Architecture
**Step**: Designing EventService and RegistrationService  
**Copilot Assistance**: Suggested singleton pattern for services, provided async/await patterns, and helped implement in-memory data persistence with initializations for testing.

### 3. Form Validation
**Step**: Implementing input validation with error messages  
**Copilot Assistance**: Provided regex patterns for phone number validation, email validation using MailAddress class, and error message dictionary management. Suggested real-time validation feedback UI patterns.

### 4. Routing Configuration
**Step**: Setting up multi-page routing  
**Copilot Assistance**: Generated route parameters, page redirects using NavigationManager, and 404 error handling. Provided Router and RouteView configuration patterns.

### 5. Attendance Tracking
**Step**: Building the attendance tracker with statistics  
**Copilot Assistance**: Suggested table layout with Bootstrap styling, provided attendance toggle logic, and calculated attendance rate percentage with progress bar visualization.

### 6. State Management
**Step**: Creating SessionService for user state  
**Copilot Assistance**: Recommended event-based notifications (OnSessionChanged), provided async task patterns, and suggested singleton lifetime for consistent application state.

### 7. Error Handling and Debugging
**Step**: Fixing nullable reference warnings and routing issues  
**Copilot Assistance**: Identified null check patterns, suggested conditional rendering for loading states, and provided proper async task handling in event callbacks.

### 8. Performance Optimization
**Step**: Implementing best practices  
**Copilot Assistance**: Recommended component parameter caching, suggested StateHasChanged() for UI updates, provided efficient LINQ queries for data filtering, and advised on async operation timeouts.

## Key Features Implemented

✅ Event Card component with two-way data binding  
✅ Multi-page routing with parameter passing  
✅ Form validation with real-time error feedback  
✅ User registration with capacity management  
✅ Attendance tracking with statistics  
✅ Session state management  
✅ Responsive Bootstrap-based UI  
✅ Error handling and 404 pages  
✅ Loading states and user feedback  
✅ Service-based architecture  

## Future Enhancements

- Database integration (Entity Framework Core)
- Authentication and authorization
- Real-time notifications (SignalR)
- Event search and filtering
- User profiles and history
- Event creation by administrators
- Export attendance reports
- Email notifications for registrations

## License

This project is created for educational purposes as part of a Blazor development assignment.

## Contact

For questions or feedback about this EventEase application, please refer to the project documentation or contact the development team.
