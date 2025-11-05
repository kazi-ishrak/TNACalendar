# SignalR Real-Time Integration for Calendar Service

This document outlines the SignalR integration implemented for real-time updates in the calendar service.

## Overview

The SignalR integration provides real-time notifications for calendar events, attendee updates, and calendar sharing. It uses JWT authentication and supports multiple calendar subscriptions per user.

## Hub Configuration

### NotificationHub

Located at `/notificationHub`, the hub handles real-time communication with the following features:

- **Authentication**: Requires JWT token authentication
- **Connection Management**: Tracks user connections and handles disconnections
- **Group Management**: Supports calendar-specific groups for targeted notifications

## Hub Methods

### Group Management

- `JoinCalendarGroup(string calendarId)` - Join a calendar-specific group for notifications
- `LeaveCalendarGroup(string calendarId)` - Leave a calendar group

### Broadcasting Methods

- `SendEventUpdate(string calendarId, EventResponseDto event)` - Broadcast event changes
- `SendAttendeeUpdate(string calendarId, AttendeeResponseDto attendee)` - Broadcast RSVP changes
- `SendCalendarUpdate(string calendarId, CalendarResponseDto calendar)` - Broadcast calendar changes
- `SendUserNotification(string userId, string type, string message, object data)` - Send user-specific notifications

## Real-Time Events

Clients will receive the following events:

### Event Updates

- `EventUpdate` - Fired when events are created or updated
- `EventDeleted` - Fired when events are deleted

### Attendee Updates

- `AttendeeUpdate` - Fired when attendee RSVP status changes

### Calendar Updates

- `CalendarUpdate` - Fired when calendar details are modified
- `CalendarShared` - Fired when calendar is shared with another user

### User Notifications

- `UserNotification` - Personal notifications (reminders, invitations, etc.)

## Frontend Integration

### Connection Setup

```javascript
import * as signalR from "@microsoft/signalr";

// Create connection with JWT token
const connection = new signalR.HubConnectionBuilder()
  .withUrl("/notificationHub", {
    accessTokenFactory: () => localStorage.getItem("jwtToken"),
  })
  .withAutomaticReconnect()
  .build();

// Start connection
await connection.start();

// Join calendar group
await connection.invoke("JoinCalendarGroup", calendarId);
```

### Event Handlers

```javascript
// Event updates
connection.on("EventUpdate", (event) => {
  console.log("Event updated:", event);
  // Update UI accordingly
});

// Attendee updates
connection.on("AttendeeUpdate", (attendee) => {
  console.log("Attendee RSVP changed:", attendee);
  // Update attendee status in UI
});

// Calendar updates
connection.on("CalendarUpdate", (calendar) => {
  console.log("Calendar updated:", calendar);
  // Update calendar details in UI
});

// Calendar sharing
connection.on("CalendarShared", (calendar, sharedWithEmail) => {
  console.log("Calendar shared:", calendar, "with:", sharedWithEmail);
  // Show sharing notification
});

// User notifications
connection.on("UserNotification", (type, message, data) => {
  console.log("Notification:", type, message, data);
  // Show user notification
});
```

### Managing Subscriptions

```javascript
// Join multiple calendars
const calendarIds = ["calendar1", "calendar2"];
calendarIds.forEach(async (id) => {
  await connection.invoke("JoinCalendarGroup", id);
});

// Leave calendar when no longer needed
await connection.invoke("LeaveCalendarGroup", calendarId);
```

## Security

- All hub methods require authentication via JWT tokens
- Group joining validates user permissions for calendar access
- User-specific notifications can only be sent by the authenticated user

## Service Integration

The following services automatically broadcast updates:

- **EventService**: Broadcasts on create, update, delete operations
- **AttendeeService**: Broadcasts on RSVP status changes
- **CalendarService**: Broadcasts on calendar updates and sharing

## Best Practices

1. **Connection Management**: Always handle connection drops and reconnections
2. **Group Management**: Join/leave groups as users navigate between calendars
3. **Error Handling**: Implement proper error handling for hub method calls
4. **Performance**: Avoid sending large objects; use IDs for references when possible
5. **Authentication**: Ensure JWT tokens are refreshed before expiration

## Troubleshooting

- **Connection Issues**: Check JWT token validity and network connectivity
- **Missing Notifications**: Verify user is joined to appropriate calendar groups
- **Authentication Errors**: Ensure proper JWT token format and validity
- **Group Access**: Confirm user has permissions for calendar access
