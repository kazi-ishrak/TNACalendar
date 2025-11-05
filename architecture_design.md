# Calendar Service MVP Architecture Design

## Overview

This document outlines the system architecture for a full-stack calendar service MVP. The design follows OOP principles, SOLID (Single Responsibility, Open-Closed, Liskov Substitution, Interface Segregation, Dependency Inversion), DRY (Don't Repeat Yourself), KISS (Keep It Simple, Stupid), and YAGNI (You Aren't Gonna Need It). The architecture supports multi-calendars, event CRUD, attendees & RSVP, basic recurrence, free/busy, ICS export, and calendar sharing.

The backend is built with ASP.NET Core (C#), using Entity Framework Core for data access, JWT for authentication, SignalR for real-time updates, and a HostedService for reminders. The frontend uses React. The system is containerized with Docker Compose, using SQL Server as the database.

## Database Models

Using Entity Framework Core with Code-First approach. Models are simple POCOs adhering to SRP.

- **User**: Represents a user account.

  - Properties: Id (Guid), Email (string), PasswordHash (string), FirstName (string), LastName (string), CreatedAt (DateTime), UpdatedAt (DateTime).
  - Relationships: One-to-many with Calendar (owned calendars), many-to-many with Event (as attendee).

- **Calendar**: Represents a calendar owned by a user, can be shared.

  - Properties: Id (Guid), Name (string), Description (string), OwnerId (Guid, FK to User), IsPublic (bool), CreatedAt (DateTime), UpdatedAt (DateTime).
  - Relationships: One-to-many with Event.

- **Event**: Core entity for calendar events.

  - Properties: Id (Guid), Title (string), Description (string), StartTime (DateTime), EndTime (DateTime), Location (string), IsAllDay (bool), CalendarId (Guid, FK to Calendar), RecurrenceRuleId (Guid?, FK to RecurrenceRule), CreatedAt (DateTime), UpdatedAt (DateTime).
  - Relationships: Many-to-many with Attendee (via EventAttendee junction), one-to-one with RecurrenceRule.

- **Attendee**: Represents an event attendee (could be a user or external email).

  - Properties: Id (Guid), Email (string), Name (string), RSVPStatus (enum: Pending, Accepted, Declined, Tentative).
  - Relationships: Many-to-many with Event (via EventAttendee).

- **RecurrenceRule**: For basic recurrence (e.g., daily, weekly).

  - Properties: Id (Guid), Frequency (enum: Daily, Weekly, Monthly), Interval (int), EndDate (DateTime?), Count (int?).
  - Relationships: One-to-one with Event.

- **EventAttendee**: Junction table for Event-Attendee many-to-many.
  - Properties: EventId (Guid), AttendeeId (Guid).

Additional models can be added later (e.g., for sharing permissions) following YAGNI.

## DTOs for Requests/Responses

DTOs separate data transfer from domain models, adhering to ISP and DIP.

- **EventCreateDto**: For creating events.

  - Properties: Title, Description, StartTime, EndTime, Location, IsAllDay, AttendeeEmails (List<string>), RecurrenceRule (RecurrenceRuleDto?).

- **EventUpdateDto**: Similar to CreateDto, for updates.

- **EventResponseDto**: For responses.

  - Properties: Id, Title, Description, StartTime, EndTime, Location, IsAllDay, Attendees (List<AttendeeDto>), RecurrenceRule (RecurrenceRuleDto?), CalendarName.

- **AttendeeDto**: Subset of Attendee.

  - Properties: Email, Name, RSVPStatus.

- **RecurrenceRuleDto**: Mirrors RecurrenceRule.

- **UserLoginDto**: Email, Password.

- **UserRegisterDto**: Email, Password, FirstName, LastName.

- **CalendarCreateDto**: Name, Description, IsPublic.

- **CalendarResponseDto**: Id, Name, Description, IsPublic, Events (List<EventSummaryDto>).

Other DTOs as needed for auth, sharing, etc.

## Repository Interfaces and Implementations

Repositories abstract data access, following DIP and SRP. Using EF Core for implementations.

- **IUserRepository**: Methods like GetByIdAsync, GetByEmailAsync, AddAsync, UpdateAsync, DeleteAsync.

- **ICalendarRepository**: GetByIdAsync, GetByOwnerIdAsync, AddAsync, etc. Includes methods for sharing (e.g., GetSharedCalendarsForUserAsync).

- **IEventRepository**: GetByIdAsync, GetByCalendarIdAsync, GetEventsInRangeAsync (for free/busy), AddAsync, UpdateAsync, DeleteAsync. Supports recurrence expansion.

- **IAttendeeRepository**: Basic CRUD.

- **IRecurrenceRuleRepository**: Basic CRUD.

Implementations (e.g., UserRepository) inherit from EfRepositoryBase and use DbContext.

## Service Interfaces and Implementations

Services contain business logic, following SRP and OCP. Thin services delegate to repositories.

- **IAuthService**: RegisterAsync, LoginAsync, ValidateTokenAsync. Handles JWT generation/validation.

- **ICalendarService**: CreateCalendarAsync, GetCalendarsForUserAsync, ShareCalendarAsync, etc. Manages sharing logic.

- **IEventService**: CreateEventAsync, UpdateEventAsync, DeleteEventAsync, GetEventsAsync, AddAttendeeAsync, UpdateRSVPAsync, ExportToICSAsync. Handles recurrence logic, attendee notifications.

- **IReminderService**: SendReminderAsync (for HostedService).

- **IFreeBusyService**: GetFreeBusySlotsAsync (queries events in range).

Implementations (e.g., EventService) inject repositories and handle validation, notifications.

## Controller Structure

Thin controllers following SRP, delegating to services. Use ASP.NET Core API controllers.

- **AuthController**: POST /api/auth/register, /login. Returns JWT.

- **CalendarsController**: CRUD for calendars, GET /api/calendars/{id}/events.

- **EventsController**: CRUD for events, POST /api/events/{id}/attendees, PUT /api/events/{id}/rsvp.

- **FreeBusyController**: GET /api/freebusy?start=...&end=....

Controllers use [Authorize] for protected routes, validate DTOs with FluentValidation.

## Authentication/Authorization Flow with JWT

- Users register/login via AuthController.
- JWT issued with claims (userId, email).
- Middleware validates JWT on protected routes.
- Authorization: Users can access their own calendars/events; shared calendars via permissions (basic: read/write based on sharing).

## SignalR Hubs for Real-Time Updates

- **CalendarHub**: Clients join groups by calendarId.
- Methods: OnEventCreated, OnEventUpdated, OnAttendeeRSVPChanged.
- Services notify hub on changes (e.g., via IHubContext).

## HostedService for Reminders

- **ReminderHostedService**: Background service querying upcoming events, sending emails (via SMTP) or notifications.
- Configurable reminder times (e.g., 15 min before).

## Frontend Structure

React app with TypeScript.

- **Components**: CalendarView (full calendar), EventForm, AttendeeList, etc.
- **Pages**: Dashboard (list calendars), CalendarPage (events), EventDetails.
- **Services**: ApiService (axios for API calls), AuthService (token management).
- State: Redux or Context for user/calendars/events.

## Docker Compose Setup

- Services: web (ASP.NET Core), db (SQL Server), frontend (React dev server).
- Volumes for db persistence.
- Networks for isolation.

```yaml
version: "3.8"
services:
  db:
    image: mcr.microsoft.com/mssql/server
    environment:
      SA_PASSWORD: YourStrong!Passw0rd
      ACCEPT_EULA: Y
  web:
    build: .
    depends_on:
      - db
  frontend:
    build: ./frontend
    ports:
      - "3000:3000"
```

## High-Level Architecture Diagram

```mermaid
graph TB
    subgraph Frontend
        React[React App]
        ApiSvc[ApiService]
    end

    subgraph Backend
        Controllers[ASP.NET Controllers]
        Services[Business Services]
        Repos[Repositories]
        AuthSvc[AuthService]
        SignalRHub[SignalR Hub]
        ReminderSvc[ReminderHostedService]
    end

    subgraph Data
        DB[(SQL Server)]
    end

    React --> ApiSvc --> Controllers
    Controllers --> Services --> Repos --> DB
    Controllers --> AuthSvc
    Services --> SignalRHub --> React
    ReminderSvc --> DB
    ReminderSvc --> Email[(SMTP)]
```

## Design Decisions and Feature Support

- **OOP/SOLID**: Interfaces for repositories/services enable DIP. SRP ensures each class has one reason to change.
- **DRY/KISS**: Shared base classes (e.g., EfRepositoryBase). Minimal features for MVP.
- **YAGNI**: Only basic recurrence; no complex rules yet.
- **Multi-calendars**: User owns multiple calendars; sharing via permissions.
- **Event CRUD**: Full via EventService/Controller.
- **Attendees & RSVP**: Many-to-many with status updates; real-time via SignalR.
- **Recurrence**: Basic rules; expansion in queries.
- **Free/Busy**: Query events in time range.
- **ICS Export**: Service generates ICS from event data.
- **Calendar Sharing**: Basic read/write permissions on calendars.
- **Maintainability**: Layered architecture; dependency injection; unit testable.

This design is scalable and follows best practices for a maintainable MVP.
