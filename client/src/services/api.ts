import axios, { type AxiosInstance, type AxiosResponse } from 'axios';
import type {
  UserCreateDto,
  UserLoginDto,
  UserResponseDto,
  TokenResponseDto,
  CalendarCreateDto,
  CalendarResponseDto,
  EventCreateDto,
  EventResponseDto,
  EventUpdateDto,
  AttendeeCreateDto,
  AttendeeResponseDto,
  RsvpUpdateDto,
  CalendarShareDto,
  CalendarEvent
} from '../types/api';

class ApiService {
  private api: AxiosInstance;
  private refreshPromise: Promise<TokenResponseDto> | null = null;

  constructor() {
    this.api = axios.create({
      baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api',
      headers: {
        'Content-Type': 'application/json',
      },
    });

    this.setupInterceptors();
  }

  private setupInterceptors() {
    // Request interceptor to add auth token
    this.api.interceptors.request.use(
      (config) => {
        const token = localStorage.getItem('accessToken');
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
      },
      (error) => Promise.reject(error)
    );

    // Response interceptor to handle token refresh
    this.api.interceptors.response.use(
      (response) => response,
      async (error) => {
        const originalRequest = error.config;

        if (error.response?.status === 401 && !originalRequest._retry) {
          originalRequest._retry = true;

          try {
            const newTokens = await this.refreshToken();
            localStorage.setItem('accessToken', newTokens.accessToken);
            localStorage.setItem('refreshToken', newTokens.refreshToken);
            originalRequest.headers.Authorization = `Bearer ${newTokens.accessToken}`;
            return this.api(originalRequest);
          } catch (refreshError) {
            // Refresh failed, redirect to login
            localStorage.removeItem('accessToken');
            localStorage.removeItem('refreshToken');
            window.location.href = '/login';
            return Promise.reject(refreshError);
          }
        }

        return Promise.reject(error);
      }
    );
  }

  private async refreshToken(): Promise<TokenResponseDto> {
    if (this.refreshPromise) {
      return this.refreshPromise;
    }

    this.refreshPromise = this.api.post<TokenResponseDto>('/auth/refresh', {
      refreshToken: localStorage.getItem('refreshToken'),
    }).then(response => response.data);

    try {
      const result = await this.refreshPromise;
      return result;
    } finally {
      this.refreshPromise = null;
    }
  }

  // Auth endpoints
  async register(userData: UserCreateDto): Promise<UserResponseDto> {
    const response = await this.api.post<UserResponseDto>('/auth/register', userData);
    return response.data;
  }

  async login(credentials: UserLoginDto): Promise<TokenResponseDto> {
    const response = await this.api.post<TokenResponseDto>('/auth/login', credentials);
    return response.data;
  }

  async getCurrentUser(): Promise<UserResponseDto> {
    const response = await this.api.get<UserResponseDto>('/auth/me');
    return response.data;
  }

  // Calendar endpoints
  async getCalendars(): Promise<CalendarResponseDto[]> {
    const response = await this.api.get<CalendarResponseDto[]>('/calendars');
    return response.data;
  }

  async createCalendar(calendarData: CalendarCreateDto): Promise<CalendarResponseDto> {
    const response = await this.api.post<CalendarResponseDto>('/calendars', calendarData);
    return response.data;
  }

  async updateCalendar(id: string, calendarData: Partial<CalendarCreateDto>): Promise<CalendarResponseDto> {
    const response = await this.api.put<CalendarResponseDto>(`/calendars/${id}`, calendarData);
    return response.data;
  }

  async deleteCalendar(id: string): Promise<void> {
    await this.api.delete(`/calendars/${id}`);
  }

  async shareCalendar(shareData: CalendarShareDto): Promise<void> {
    await this.api.post('/calendars/share', shareData);
  }

  // Event endpoints
  async getEvents(calendarId?: string): Promise<EventResponseDto[]> {
    const params = calendarId ? { calendarId } : {};
    const response = await this.api.get<EventResponseDto[]>('/events', { params });
    return response.data;
  }

  async createEvent(eventData: EventCreateDto): Promise<EventResponseDto> {
    const response = await this.api.post<EventResponseDto>('/events', eventData);
    return response.data;
  }

  async updateEvent(id: string, eventData: EventUpdateDto): Promise<EventResponseDto> {
    const response = await this.api.put<EventResponseDto>(`/events/${id}`, eventData);
    return response.data;
  }

  async deleteEvent(id: string): Promise<void> {
    await this.api.delete(`/events/${id}`);
  }

  // Attendee endpoints
  async addAttendee(attendeeData: AttendeeCreateDto): Promise<AttendeeResponseDto> {
    const response = await this.api.post<AttendeeResponseDto>('/attendees', attendeeData);
    return response.data;
  }

  async updateRsvp(attendeeId: string, rsvpData: RsvpUpdateDto): Promise<AttendeeResponseDto> {
    const response = await this.api.put<AttendeeResponseDto>(`/attendees/${attendeeId}/rsvp`, rsvpData);
    return response.data;
  }

  async removeAttendee(attendeeId: string): Promise<void> {
    await this.api.delete(`/attendees/${attendeeId}`);
  }

  // Utility method to convert events to FullCalendar format
  convertToCalendarEvents(events: EventResponseDto[]): CalendarEvent[] {
    return events.map(event => ({
      id: event.id,
      title: event.title,
      start: event.startDateTime,
      end: event.endDateTime,
      allDay: event.isAllDay,
      extendedProps: {
        description: event.description,
        location: event.location,
        calendarId: event.calendarId,
        calendarName: event.calendarName,
        attendees: event.attendees,
      },
    }));
  }
}

export const apiService = new ApiService();