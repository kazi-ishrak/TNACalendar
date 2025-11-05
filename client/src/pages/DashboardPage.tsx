import React, { useState } from 'react';
import {
  Box,
  AppBar,
  Toolbar,
  Typography,
  Button,
  Drawer,
  List,
  ListItem,
  ListItemButton,
  ListItemText,
  useMediaQuery,
  useTheme,
  IconButton,
} from '@mui/material';
import { Menu, Logout } from '@mui/icons-material';
import { useAuth } from '../hooks/useAuth';
import { useCalendar } from '../hooks/useCalendar';
import { apiService } from '../services/api';
import Calendar from '../components/Calendar';
import CalendarList from '../components/CalendarList';
import EventForm from '../components/EventForm';
import EventDetailsModal from '../components/EventDetailsModal';
import ExportButton from '../components/ExportButton';
import ReminderNotification from '../components/ReminderNotification';
import type { EventResponseDto } from '../types/api';

const drawerWidth = 300;

const DashboardPage: React.FC = () => {
  const { user, logout } = useAuth();
  const {
    calendars,
    selectedCalendar,
    events,
    calendarEvents,
    selectCalendar,
    createCalendar,
    updateCalendar,
    deleteCalendar,
    refreshCalendars,
    refreshEvents,
    updateEventOptimistic,
    revertEventUpdate,
  } = useCalendar();

  const [mobileOpen, setMobileOpen] = useState(false);
  const [eventFormOpen, setEventFormOpen] = useState(false);
  const [eventDetailsOpen, setEventDetailsOpen] = useState(false);
  const [selectedEvent, setSelectedEvent] = useState<EventResponseDto | null>(null);
  const [selectedDate, setSelectedDate] = useState<Date | undefined>();
  const [reminders, setReminders] = useState<any[]>([]);

  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));

  const handleDrawerToggle = () => {
    setMobileOpen(!mobileOpen);
  };

  const handleEventClick = (eventId: string) => {
    // Find the full event from the events array
    const event = calendarEvents.find(e => e.id === eventId);
    if (event) {
      // Convert calendar event back to full event response
      const fullEvent: EventResponseDto = {
        id: event.id,
        title: event.title,
        description: event.extendedProps?.description || '',
        startDateTime: event.start,
        endDateTime: event.end || event.start,
        location: event.extendedProps?.location || '',
        isAllDay: event.allDay || false,
        calendarId: event.extendedProps?.calendarId || '',
        calendarName: event.extendedProps?.calendarName || '',
        createdById: '', // Not available in calendar event
        createdByName: '',
        createdAt: '',
        updatedAt: '',
        recurrenceRule: undefined,
        attendees: event.extendedProps?.attendees || [],
      };
      setSelectedEvent(fullEvent);
      setEventDetailsOpen(true);
    }
  };

  const handleDateClick = (date: Date) => {
    setSelectedDate(date);
    setSelectedEvent(null);
    setEventFormOpen(true);
  };

  const handleEventSave = (event: EventResponseDto) => {
    refreshEvents();
    setEventFormOpen(false);
    setSelectedEvent(null);
    setSelectedDate(undefined);
  };

  const handleEventEdit = (event: EventResponseDto) => {
    setSelectedEvent(event);
    setEventFormOpen(true);
    setEventDetailsOpen(false);
  };

  const handleEventDelete = async (eventId: string) => {
    try {
      await apiService.deleteEvent(eventId);
      refreshEvents();
      setEventDetailsOpen(false);
    } catch (error) {
      console.error('Failed to delete event:', error);
    }
  };

  const handleDismissReminder = (reminderId: string) => {
    setReminders(prev => prev.filter(r => r.id !== reminderId));
  };

  const handleSnoozeReminder = (reminderId: string) => {
    // In a real implementation, this would update the reminder time
    // For now, just dismiss it
    handleDismissReminder(reminderId);
  };

  const handleEventDrop = async (eventId: string, newStart: Date, newEnd?: Date) => {
    // Optimistic update
    updateEventOptimistic(eventId, {
      startDateTime: newStart.toISOString(),
      endDateTime: (newEnd || new Date(newStart.getTime() + 60 * 60 * 1000)).toISOString(),
    });

    try {
      const event = events.find(e => e.id === eventId);
      if (event) {
        await apiService.updateEvent(eventId, {
          title: event.title,
          description: event.description,
          startDateTime: newStart.toISOString(),
          endDateTime: (newEnd || new Date(newStart.getTime() + 60 * 60 * 1000)).toISOString(),
          location: event.location,
          isAllDay: event.isAllDay,
          attendeeIds: event.attendees.map(a => a.userId),
          recurrenceRule: event.recurrenceRule,
        });
      }
    } catch (error) {
      console.error('Failed to update event:', error);
      // Revert on error
      revertEventUpdate(eventId);
    }
  };

  const handleEventResize = async (eventId: string, newStart: Date, newEnd: Date) => {
    // Optimistic update
    updateEventOptimistic(eventId, {
      startDateTime: newStart.toISOString(),
      endDateTime: newEnd.toISOString(),
    });

    try {
      const event = events.find(e => e.id === eventId);
      if (event) {
        await apiService.updateEvent(eventId, {
          title: event.title,
          description: event.description,
          startDateTime: newStart.toISOString(),
          endDateTime: newEnd.toISOString(),
          location: event.location,
          isAllDay: event.isAllDay,
          attendeeIds: event.attendees.map(a => a.userId),
          recurrenceRule: event.recurrenceRule,
        });
      }
    } catch (error) {
      console.error('Failed to resize event:', error);
      // Revert on error
      revertEventUpdate(eventId);
    }
  };

  const handleLogout = () => {
    logout();
  };

  const drawer = (
    <Box sx={{ p: 2 }}>
      <Typography variant="h6" sx={{ mb: 2 }}>
        Welcome, {user?.firstName}
      </Typography>
      <CalendarList
        calendars={calendars}
        selectedCalendar={selectedCalendar}
        onSelectCalendar={selectCalendar}
        onCreateCalendar={createCalendar}
        onUpdateCalendar={updateCalendar}
        onDeleteCalendar={deleteCalendar}
      />
    </Box>
  );

  return (
    <Box sx={{ display: 'flex' }}>
      {/* App Bar */}
      <AppBar position="fixed" sx={{ zIndex: theme.zIndex.drawer + 1 }}>
        <Toolbar>
          {isMobile && (
            <IconButton
              color="inherit"
              edge="start"
              onClick={handleDrawerToggle}
              sx={{ mr: 2 }}
            >
              <Menu />
            </IconButton>
          )}
          <Typography variant="h6" noWrap component="div" sx={{ flexGrow: 1 }}>
            Calendar App
          </Typography>
          <Button color="inherit" onClick={handleLogout} startIcon={<Logout />}>
            Logout
          </Button>
        </Toolbar>
      </AppBar>

      {/* Sidebar */}
      <Box
        component="nav"
        sx={{ width: { md: drawerWidth }, flexShrink: { md: 0 } }}
      >
        <Drawer
          variant={isMobile ? 'temporary' : 'permanent'}
          open={isMobile ? mobileOpen : true}
          onClose={handleDrawerToggle}
          ModalProps={{
            keepMounted: true, // Better open performance on mobile.
          }}
          sx={{
            '& .MuiDrawer-paper': {
              boxSizing: 'border-box',
              width: drawerWidth,
              top: '64px', // AppBar height
              height: 'calc(100% - 64px)',
            },
          }}
        >
          {drawer}
        </Drawer>
      </Box>

      {/* Main content */}
      <Box
        component="main"
        sx={{
          flexGrow: 1,
          p: 3,
          width: { md: `calc(100% - ${drawerWidth}px)` },
          mt: '64px', // AppBar height
        }}
      >
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
          <Typography variant="h5">
            {selectedCalendar ? selectedCalendar.name : 'Select a Calendar'}
          </Typography>
          {selectedCalendar && (
            <ExportButton calendarId={selectedCalendar.id} />
          )}
        </Box>

        {selectedCalendar && (
          <Calendar
            events={calendarEvents}
            onEventClick={handleEventClick}
            onDateClick={handleDateClick}
            onEventDrop={handleEventDrop}
            onEventResize={handleEventResize}
          />
        )}

        {!selectedCalendar && (
          <Box
            sx={{
              display: 'flex',
              justifyContent: 'center',
              alignItems: 'center',
              height: '60vh',
            }}
          >
            <Typography variant="h6" color="text.secondary">
              Please select or create a calendar to view events
            </Typography>
          </Box>
        )}
      </Box>

      {/* Event Form Dialog */}
      <EventForm
        open={eventFormOpen}
        onClose={() => {
          setEventFormOpen(false);
          setSelectedEvent(null);
          setSelectedDate(undefined);
        }}
        onSave={handleEventSave}
        event={selectedEvent}
        selectedDate={selectedDate}
        calendars={calendars}
        selectedCalendarId={selectedCalendar?.id}
      />

      {/* Event Details Modal */}
      <EventDetailsModal
        open={eventDetailsOpen}
        onClose={() => setEventDetailsOpen(false)}
        event={selectedEvent}
        onEdit={handleEventEdit}
        onDelete={handleEventDelete}
        currentUserId={user?.id}
      />

      {/* Reminder Notifications */}
      <ReminderNotification
        reminders={reminders}
        onDismiss={handleDismissReminder}
        onSnooze={handleSnoozeReminder}
      />
    </Box>
  );
};

export default DashboardPage;