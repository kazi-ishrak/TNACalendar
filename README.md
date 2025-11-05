# Test Calendar Application

A comprehensive full-stack calendar service MVP built with .NET 8 Web API, React, and SQL Server, featuring real-time updates, multi-calendar support, event management with attendees and RSVP, recurrence patterns, free/busy queries, ICS export, and calendar sharing capabilities.

## Table of Contents

- [Project Overview](#project-overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Quick Start](#quick-start)
- [Manual Setup](#manual-setup)
- [Architecture](#architecture)
- [API Documentation](#api-documentation)
- [Development](#development)
- [Deployment](#deployment)
- [Troubleshooting](#troubleshooting)
- [License and Credits](#license-and-credits)

## Project Overview

This calendar service provides a robust platform for managing personal and shared calendars with advanced features like real-time notifications, attendee management, and export functionality. The application follows SOLID principles, DRY, KISS, and YAGNI design philosophies to ensure maintainable and scalable code.

### Key Technologies

- **Backend**: ASP.NET Core 8 Web API with C#
- **Frontend**: React 19 with TypeScript and Material-UI
- **Database**: SQL Server with Entity Framework Core
- **Real-time**: SignalR for live updates
- **Authentication**: JWT with refresh tokens
- **Containerization**: Docker and Docker Compose
- **Validation**: FluentValidation
- **Logging**: Serilog

### Architecture Overview

The application follows a layered architecture with clear separation of concerns:

```
┌─────────────────┐
│   React Frontend│
│   (TypeScript)  │
└─────────────────┘
         │
    HTTP/REST API
         │
┌─────────────────┐
│ ASP.NET Core API│
│   Controllers   │◄── SignalR Hub
│   Services      │
│   Repositories  │
└─────────────────┘
         │
    Entity Framework
         │
┌─────────────────┐
│   SQL Server    │
│   Database      │
└─────────────────┘
```

## Features

### Core Functionality

- **Multi-Calendar Support**: Users can create and manage multiple calendars
- **Event CRUD Operations**: Full create, read, update, delete functionality for events
- **Attendee Management**: Add attendees to events with RSVP status tracking
- **Recurrence Patterns**: Basic recurring events (daily, weekly, monthly)
- **Free/Busy Queries**: Check availability across calendars
- **ICS Export**: Export events in standard calendar format
- **Calendar Sharing**: Share calendars with other users with configurable permissions

### Advanced Features

- **Real-time Notifications**: Live updates via SignalR for event changes and RSVPs
- **JWT Authentication**: Secure authentication with refresh token support
- **Reminder System**: Automated reminders for upcoming events
- **Responsive Design**: Mobile-friendly React interface with Material-UI
- **Docker Containerization**: Easy deployment and development environment

### User Workflows

1. **Registration/Login**: Secure user authentication
2. **Calendar Management**: Create personal or shared calendars
3. **Event Creation**: Schedule events with attendees and recurrence
4. **Collaboration**: Share calendars and manage RSVPs
5. **Export**: Download calendar data in ICS format

## Prerequisites

### System Requirements

- **Operating System**: Windows 10/11, macOS, or Linux
- **Memory**: Minimum 4GB RAM (8GB recommended for development)
- **Storage**: 2GB free space for application and database

### Development Tools

- **.NET 8 SDK**: [Download from Microsoft](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Node.js 18+**: [Download from nodejs.org](https://nodejs.org/)
- **Docker Desktop**: [Download from docker.com](https://www.docker.com/products/docker-desktop)
- **SQL Server**: LocalDB (Windows) or Docker container
- **Git**: For version control

### Optional Tools

- **Visual Studio 2022** or **VS Code** with C# extensions
- **Postman** or **Insomnia** for API testing
- **SQL Server Management Studio** for database management

## Quick Start

Get the application running in minutes with Docker Compose.

### 1. Clone the Repository

```bash
git clone <repository-url>
cd test-calendar
```

### 2. Configure Environment Variables

Create a `.env` file in the root directory:

```env
# Database Configuration
DB_SA_PASSWORD=YourStrong!Passw0rd

# JWT Configuration
JWT_KEY=YourSuperSecretKeyHere12345678901234567890
JWT_ISSUER=TestCalendar
JWT_AUDIENCE=TestCalendarUsers
JWT_EXPIRY_MINUTES=30
JWT_REFRESH_EXPIRY_DAYS=7

# API Configuration
API_PORT=5000
API_URL=http://localhost:5000

# Frontend Configuration
FRONTEND_PORT=3000
VITE_API_URL=http://localhost:5000/api
```

### 3. Start with Docker Compose

```bash
# Build and start all services
docker-compose up --build
```

### 4. Access the Application

- **Frontend**: http://localhost:3000
- **API**: http://localhost:5000
- **API Documentation**: http://localhost:5000/swagger
- **Database**: localhost:1433 (sa/YourStrong!Passw0rd)

### 5. Database Setup

The application automatically runs EF Core migrations on startup. To manually seed initial data:

```bash
# Connect to database container
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong!Passw0rd

# Run migrations (if needed)
dotnet ef database update
```

## Manual Setup

For development without Docker or custom configurations.

### Backend Setup (.NET 8 Web API)

1. **Navigate to project root**:

   ```bash
   cd test-calendar
   ```

2. **Restore dependencies**:

   ```bash
   dotnet restore
   ```

3. **Configure database**:

   - Update `appsettings.json` with your SQL Server connection string
   - For LocalDB (Windows): Use the default connection string
   - For Docker SQL Server: Update to match container settings

4. **Run migrations**:

   ```bash
   dotnet ef database update
   ```

5. **Start the API**:
   ```bash
   dotnet run
   ```

### Frontend Setup (React + TypeScript)

1. **Navigate to client directory**:

   ```bash
   cd client
   ```

2. **Install dependencies**:

   ```bash
   npm install
   ```

3. **Configure API URL**:
   Update `VITE_API_URL` in `.env` or directly in code

4. **Start development server**:
   ```bash
   npm run dev
   ```

### Environment Variables

Create `.env` file with the following variables:

```env
# Database
ConnectionStrings__DefaultConnection=Server=(localdb)\\mssqllocaldb;Database=TestCalendarDb;Trusted_Connection=True;MultipleActiveResultSets=true

# JWT
Jwt__Key=YourSuperSecretKeyHere12345678901234567890
Jwt__Issuer=TestCalendar
Jwt__Audience=TestCalendarUsers
Jwt__ExpiryInMinutes=30
Jwt__RefreshTokenExpiryInDays=7

# Reminder Settings
ReminderSettings__CheckIntervalMinutes=5
```

## Architecture

### System Architecture

The application follows a clean architecture pattern with clear separation of concerns:

#### Backend Layers

- **Controllers**: Handle HTTP requests and responses
- **Services**: Business logic and orchestration
- **Repositories**: Data access abstraction
- **Models**: Entity definitions and database schema
- **DTOs**: Data transfer objects for API communication

#### Database Schema

```sql
-- Core Tables
Users (Id, Email, PasswordHash, FirstName, LastName, CreatedAt, UpdatedAt)
Calendars (Id, Name, Description, OwnerId, IsPublic, CreatedAt, UpdatedAt)
Events (Id, Title, Description, StartDateTime, EndDateTime, Location, IsAllDay, CalendarId, CreatedById, CreatedAt, UpdatedAt)
Attendees (Id, Email, Name, RSVPStatus)
RecurrenceRules (Id, Frequency, Interval, EndDate, Count)
CalendarShares (CalendarId, UserId, PermissionLevel)

-- Junction Tables
EventAttendees (EventId, AttendeeId)
```

#### Key Relationships

- User → Calendars (1:N, ownership)
- Calendar → Events (1:N)
- Event → Attendees (N:M via EventAttendees)
- Event → RecurrenceRule (1:1, optional)

### Design Principles

#### SOLID Principles

- **Single Responsibility**: Each class has one reason to change
- **Open/Closed**: Open for extension, closed for modification
- **Liskov Substitution**: Subtypes are substitutable for base types
- **Interface Segregation**: Clients depend only on methods they use
- **Dependency Inversion**: Depend on abstractions, not concretions

#### Other Principles

- **DRY (Don't Repeat Yourself)**: Shared logic in base classes and services
- **KISS (Keep It Simple, Stupid)**: Minimal complexity for MVP features
- **YAGNI (You Aren't Gonna Need It)**: Only implement required features

### Component Relationships

```
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│ Controllers │───▶│  Services  │───▶│Repositories│
└─────────────┘    └─────────────┘    └─────────────┘
       │                   │                   │
       ▼                   ▼                   ▼
┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│    DTOs     │    │ Validation │    │   Models   │
└─────────────┘    └─────────────┘    └─────────────┘
```

### Data Flow

1. **Request** → Controller → Service → Repository → Database
2. **Response** ← Controller ← Service ← Repository ← Database
3. **Real-time** ← SignalR Hub ← Services (on data changes)

## API Documentation

### Authentication Flow

#### JWT Authentication

1. **Register**: `POST /api/auth/register`
2. **Login**: `POST /api/auth/login`
3. **Refresh**: `POST /api/auth/refresh`
4. **Logout**: `POST /api/auth/logout`

#### Token Structure

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "refresh_token_here",
  "expiresIn": 1800,
  "tokenType": "Bearer"
}
```

### Core Endpoints

#### Authentication

- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh access token

#### Calendars

- `GET /api/calendars` - List user's calendars
- `POST /api/calendars` - Create calendar
- `GET /api/calendars/{id}` - Get calendar details
- `PUT /api/calendars/{id}` - Update calendar
- `DELETE /api/calendars/{id}` - Delete calendar
- `POST /api/calendars/{id}/share` - Share calendar

#### Events

- `GET /api/calendars/{calendarId}/events` - List calendar events
- `POST /api/calendars/{calendarId}/events` - Create event
- `GET /api/events/{id}` - Get event details
- `PUT /api/events/{id}` - Update event
- `DELETE /api/events/{id}` - Delete event
- `GET /api/events/{id}/export` - Export event as ICS

#### Attendees

- `POST /api/events/{eventId}/attendees` - Add attendee
- `PUT /api/events/{eventId}/attendees/{attendeeId}/rsvp` - Update RSVP
- `DELETE /api/events/{eventId}/attendees/{attendeeId}` - Remove attendee

#### Free/Busy

- `GET /api/freebusy?start={date}&end={date}&calendars={ids}` - Get free/busy slots

### SignalR Real-Time Features

#### Hub Connection

- **URL**: `/notificationHub`
- **Authentication**: JWT token required

#### Client Methods

- `JoinCalendarGroup(string calendarId)` - Subscribe to calendar updates
- `LeaveCalendarGroup(string calendarId)` - Unsubscribe from calendar

#### Server Events

- `EventUpdate` - Event created/updated/deleted
- `AttendeeUpdate` - RSVP status changed
- `CalendarUpdate` - Calendar modified
- `CalendarShared` - Calendar shared with user
- `UserNotification` - Personal notifications

#### Example Client Code

```javascript
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
  .withUrl("/notificationHub", {
    accessTokenFactory: () => localStorage.getItem("jwtToken"),
  })
  .withAutomaticReconnect()
  .build();

await connection.start();
await connection.invoke("JoinCalendarGroup", calendarId);

connection.on("EventUpdate", (event) => {
  console.log("Event updated:", event);
  // Update UI
});
```

### OpenAPI/Swagger

Interactive API documentation available at `http://localhost:5000/swagger` when running.

### Postman Collection

Import the provided Postman collection for testing:

- Authentication flows
- CRUD operations
- Real-time testing with SignalR

## Development

### Project Structure

```
test-calendar/
├── Controllers/           # API Controllers
│   ├── AuthController.cs
│   ├── CalendarsController.cs
│   ├── EventsController.cs
│   ├── AttendeesController.cs
│   ├── FreeBusyController.cs
│   └── ExportController.cs
├── Models/               # Entity Models
│   ├── User.cs
│   ├── Calendar.cs
│   ├── Event.cs
│   ├── Attendee.cs
│   ├── RecurrenceRule.cs
│   └── CalendarShare.cs
├── DTOs/                 # Data Transfer Objects
├── Services/             # Business Logic
├── Repositories/         # Data Access
├── Hubs/                 # SignalR Hubs
├── Mappings/             # AutoMapper Profiles
├── Validators/           # FluentValidation Rules
├── BackgroundServices/   # Hosted Services
├── client/               # React Frontend
│   ├── src/
│   │   ├── components/
│   │   ├── pages/
│   │   ├── hooks/
│   │   └── types/
│   ├── public/
│   └── package.json
├── Dockerfile            # API Container
├── docker-compose.yml    # Production Setup
├── docker-compose.override.yml  # Development Setup
├── appsettings.json      # Configuration
├── Program.cs            # Application Entry Point
└── Test-Calendar.csproj  # Project File
```

### Testing

#### Unit Tests

```bash
# Run backend unit tests
dotnet test

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

#### Integration Tests

```bash
# Run integration tests
dotnet test --filter Category=Integration
```

#### Frontend Tests

```bash
cd client
npm test
```

### Code Quality Guidelines

#### Backend (C#)

- Follow C# coding standards and naming conventions
- Use async/await for I/O operations
- Implement proper error handling and logging
- Write XML documentation for public APIs
- Use dependency injection for testability

#### Frontend (TypeScript/React)

- Use TypeScript for type safety
- Follow React best practices and hooks
- Implement proper error boundaries
- Use ESLint and Prettier for code formatting
- Write meaningful component and function names

#### General

- Write self-documenting code
- Add comments for complex business logic
- Use meaningful commit messages
- Follow GitFlow branching strategy

### Contributing Guidelines

1. **Fork** the repository
2. **Create** a feature branch: `git checkout -b feature/your-feature`
3. **Make** your changes with tests
4. **Test** thoroughly with Docker Compose
5. **Commit** with clear messages: `git commit -m "Add: feature description"`
6. **Push** to your fork: `git push origin feature/your-feature`
7. **Create** a Pull Request with description

#### Pull Request Requirements

- [ ] Tests pass
- [ ] Code follows style guidelines
- [ ] Documentation updated
- [ ] No breaking changes without discussion

## Deployment

### Docker Production Build

1. **Build production images**:

   ```bash
   docker-compose -f docker-compose.yml build
   ```

2. **Deploy**:
   ```bash
   docker-compose -f docker-compose.yml up -d
   ```

### Environment Configuration for Production

Create production `.env` file:

```env
# Production Database
DB_SA_PASSWORD=YourProductionStrongPassword!

# JWT (use strong, unique keys)
JWT_KEY=YourProductionSuperSecretKeyHere12345678901234567890
JWT_ISSUER=YourDomain.com
JWT_AUDIENCE=YourAppUsers

# Production URLs
API_URL=https://api.yourdomain.com
VITE_API_URL=https://api.yourdomain.com/api

# SSL/HTTPS
ASPNETCORE_URLS=https://+:443;http://+:80
ASPNETCORE_Kestrel__Certificates__Default__Path=/path/to/certificate.pfx
```

### Database Considerations

#### Production Database Setup

- Use managed SQL Server (Azure SQL, AWS RDS)
- Configure connection pooling
- Set up automated backups
- Monitor performance and usage

#### Migration Strategy

```bash
# Apply migrations in production
dotnet ef database update --connection "ProductionConnectionString"
```

### Scaling Considerations

#### Horizontal Scaling

- Deploy multiple API instances behind load balancer
- Use Redis for session storage and caching
- Configure sticky sessions for SignalR

#### Database Scaling

- Read replicas for query-heavy operations
- Database sharding by tenant/user if needed
- Connection pooling optimization

#### Performance Optimization

- Implement caching (Redis/In-memory)
- Database query optimization
- CDN for static assets
- Compression and minification

## Troubleshooting

### Common Issues

#### 1. Port Conflicts

**Symptoms**: Services fail to start with "port already in use"
**Solutions**:

- Check running processes: `netstat -ano | findstr :5000`
- Change ports in `docker-compose.override.yml`
- Stop conflicting services

#### 2. Database Connection Issues

**Symptoms**: "Cannot connect to SQL Server"
**Solutions**:

- Verify `DB_SA_PASSWORD` in `.env`
- Wait for SQL Server container to initialize (check logs)
- Test connection: `docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P password`

#### 3. Permission Issues (Windows)

**Symptoms**: Docker errors with permission denied
**Solutions**:

- Run Docker Desktop as administrator
- Check file sharing settings in Docker Desktop
- Ensure project folder is shared with Docker

#### 4. Memory Issues

**Symptoms**: Containers crash with out-of-memory errors
**Solutions**:

- Increase Docker Desktop memory allocation (4-8GB)
- Close other memory-intensive applications
- Use `docker system prune` to clean up

#### 5. Hot Reloading Not Working

**Symptoms**: Changes not reflected in running containers
**Solutions**:

- Ensure source code is mounted in volumes
- Check that `dotnet watch` is running
- Rebuild containers: `docker-compose up --build`

#### 6. CORS Issues

**Symptoms**: Frontend cannot connect to API
**Solutions**:

- Verify `VITE_API_URL` matches API URL
- Check CORS policy in `Program.cs`
- Ensure API is running and accessible

#### 7. JWT Authentication Issues

**Symptoms**: API returns 401 Unauthorized
**Solutions**:

- Verify JWT configuration in `appsettings.json`
- Check token expiration
- Validate token format and claims

#### 8. SignalR Connection Issues

**Symptoms**: Real-time updates not working
**Solutions**:

- Verify JWT token is sent with SignalR connection
- Check browser network tab for connection errors
- Ensure user is joined to calendar groups

### Debug Tips

#### Logging

```bash
# View all service logs
docker-compose logs -f

# View specific service logs
docker-compose logs -f api
docker-compose logs -f frontend
docker-compose logs -f sqlserver
```

#### Database Debugging

```bash
# Connect to database
docker-compose exec sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P password

# Query data
SELECT * FROM Users;
SELECT * FROM Calendars;
SELECT * FROM Events;
```

#### API Debugging

- Use Swagger UI for testing endpoints
- Check `/health` endpoint for service status
- Enable detailed error pages in development

#### Frontend Debugging

```bash
cd client
npm run dev -- --host 0.0.0.0
```

### Log Locations

#### Docker Logs

- Container logs: `docker-compose logs`
- Application logs: Inside containers at `/app/logs/`

#### Local Development

- API logs: Console output or `logs/log-.txt`
- Frontend logs: Browser developer tools

### Database Connection Issues

#### LocalDB (Windows)

- Ensure SQL Server LocalDB is installed
- Check connection string in `appsettings.json`

#### Docker SQL Server

- Wait for health check to pass
- Verify password matches `.env`
- Check container logs for initialization errors

#### Production Database

- Verify firewall rules
- Check connection string format
- Test connectivity with database tools

### Resetting Development Environment

```bash
# Stop all services
docker-compose down

# Remove volumes (deletes database data)
docker-compose down -v

# Clean up Docker resources
docker system prune -a --volumes

# Restart fresh
docker-compose up --build
```

## License and Credits

### License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

### Acknowledgments

- **ASP.NET Core**: For the robust web framework
- **Entity Framework Core**: For ORM and data access
- **SignalR**: For real-time web functionality
- **React**: For the frontend framework
- **Material-UI**: For UI components
- **Docker**: For containerization
- **SQL Server**: For the database engine

### Contributing

Contributions are welcome! Please read the contributing guidelines above.

### Support

For support, please open an issue on GitHub or contact the development team.

---

**Last Updated**: November 2025
**Version**: 1.0.0
