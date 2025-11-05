import { useState, useEffect, useCallback } from 'react';
import { apiService } from '../services/api';
import type { CalendarResponseDto, EventResponseDto, CalendarEvent, CalendarCreateDto } from '../types/api';

interface UseCalendarReturn {
  calendars: CalendarResponseDto[];
  selectedCalendar: CalendarResponseDto | null;
  events: EventResponseDto[];
  calendarEvents: CalendarEvent[];
  isLoading: boolean;
  error: string | null;
  selectCalendar: (calendar: CalendarResponseDto | null) => void;
  createCalendar: (calendarData: CalendarCreateDto) => Promise<void>;
  updateCalendar: (id: string, calendarData: Partial<CalendarCreateDto>) => Promise<void>;
  deleteCalendar: (id: string) => Promise<void>;
  refreshCalendars: () => Promise<void>;
  refreshEvents: () => Promise<void>;
  updateEventOptimistic: (eventId: string, updates: Partial<EventResponseDto>) => void;
  revertEventUpdate: (eventId: string) => void;
}

export const useCalendar = (): UseCalendarReturn => {
  const [calendars, setCalendars] = useState<CalendarResponseDto[]>([]);
  const [selectedCalendar, setSelectedCalendar] = useState<CalendarResponseDto | null>(null);
  const [events, setEvents] = useState<EventResponseDto[]>([]);
  const [calendarEvents, setCalendarEvents] = useState<CalendarEvent[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const refreshCalendars = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const calendarsData = await apiService.getCalendars();
      setCalendars(calendarsData);

      // If no calendar is selected and we have calendars, select the first one
      if (!selectedCalendar && calendarsData.length > 0) {
        setSelectedCalendar(calendarsData[0]);
      }
    } catch (err) {
      setError('Failed to load calendars');
      console.error('Error loading calendars:', err);
    } finally {
      setIsLoading(false);
    }
  }, [selectedCalendar]);

  const refreshEvents = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const eventsData = await apiService.getEvents(selectedCalendar?.id);
      setEvents(eventsData);
      setCalendarEvents(apiService.convertToCalendarEvents(eventsData));
    } catch (err) {
      setError('Failed to load events');
      console.error('Error loading events:', err);
    } finally {
      setIsLoading(false);
    }
  }, [selectedCalendar]);

  const selectCalendar = useCallback((calendar: CalendarResponseDto | null) => {
    setSelectedCalendar(calendar);
  }, []);

  const createCalendar = useCallback(async (calendarData: CalendarCreateDto) => {
    try {
      setError(null);
      const newCalendar = await apiService.createCalendar(calendarData);
      setCalendars(prev => [...prev, newCalendar]);
      if (!selectedCalendar) {
        setSelectedCalendar(newCalendar);
      }
    } catch (err) {
      setError('Failed to create calendar');
      throw err;
    }
  }, [selectedCalendar]);

  const updateCalendar = useCallback(async (id: string, calendarData: Partial<CalendarCreateDto>) => {
    try {
      setError(null);
      const updatedCalendar = await apiService.updateCalendar(id, calendarData);
      setCalendars(prev => prev.map(cal =>
        cal.id === id ? updatedCalendar : cal
      ));
      if (selectedCalendar?.id === id) {
        setSelectedCalendar(updatedCalendar);
      }
    } catch (err) {
      setError('Failed to update calendar');
      throw err;
    }
  }, [selectedCalendar]);

  const deleteCalendar = useCallback(async (id: string) => {
    try {
      setError(null);
      await apiService.deleteCalendar(id);
      setCalendars(prev => prev.filter(cal => cal.id !== id));
      if (selectedCalendar?.id === id) {
        const remainingCalendars = calendars.filter(cal => cal.id !== id);
        setSelectedCalendar(remainingCalendars.length > 0 ? remainingCalendars[0] : null);
      }
    } catch (err) {
      setError('Failed to delete calendar');
      throw err;
    }
  }, [selectedCalendar, calendars]);

  useEffect(() => {
    refreshCalendars();
  }, [refreshCalendars]);

  useEffect(() => {
    if (selectedCalendar) {
      refreshEvents();
    } else {
      setEvents([]);
      setCalendarEvents([]);
    }
  }, [selectedCalendar, refreshEvents]);

  const updateEventOptimistic = (eventId: string, updates: Partial<EventResponseDto>) => {
    setEvents(prev => prev.map(event =>
      event.id === eventId ? { ...event, ...updates } : event
    ));
    setCalendarEvents(prev => prev.map(event =>
      event.id === eventId ? {
        ...event,
        start: updates.startDateTime || event.start,
        end: updates.endDateTime || event.end,
        title: updates.title || event.title,
        extendedProps: event.extendedProps ? {
          ...event.extendedProps,
          description: updates.description !== undefined ? updates.description : event.extendedProps.description,
          location: updates.location !== undefined ? updates.location : event.extendedProps.location,
        } : undefined
      } : event
    ));
  };

  const revertEventUpdate = (eventId: string) => {
    // In a real implementation, you'd store the original state and revert to it
    // For now, just refresh from the server
    refreshEvents();
  };

  return {
    calendars,
    selectedCalendar,
    events,
    calendarEvents,
    isLoading,
    error,
    selectCalendar,
    createCalendar,
    updateCalendar,
    deleteCalendar,
    refreshCalendars,
    refreshEvents,
    updateEventOptimistic,
    revertEventUpdate,
  };
};