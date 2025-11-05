export interface UserCreateDto {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
}

export interface UserLoginDto {
  email: string;
  password: string;
}

export interface UserResponseDto {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  createdAt: string;
  updatedAt: string;
}

export interface TokenResponseDto {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
}

export interface CalendarCreateDto {
  name: string;
  description?: string;
  isPublic?: boolean;
}

export interface CalendarResponseDto {
  id: string;
  name: string;
  description?: string;
  ownerId: string;
  ownerName: string;
  isPublic: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface EventCreateDto {
  title: string;
  description?: string;
  startDateTime: string;
  endDateTime: string;
  location?: string;
  isAllDay?: boolean;
  calendarId: string;
  recurrenceRule?: RecurrenceRuleDto;
  attendeeIds?: string[];
}

export interface EventResponseDto {
  id: string;
  title: string;
  description?: string;
  startDateTime: string;
  endDateTime: string;
  location?: string;
  isAllDay: boolean;
  calendarId: string;
  calendarName: string;
  createdById?: string;
  createdByName?: string;
  createdAt: string;
  updatedAt: string;
  recurrenceRule?: RecurrenceRuleDto;
  attendees: AttendeeResponseDto[];
}

export interface EventUpdateDto {
  title: string;
  description?: string;
  startDateTime: string;
  endDateTime: string;
  location?: string;
  isAllDay?: boolean;
  recurrenceRule?: RecurrenceRuleDto;
  attendeeIds?: string[];
}

export interface AttendeeCreateDto {
  eventId: string;
  userEmail: string;
}

export interface AttendeeResponseDto {
  id: string;
  eventId: string;
  userId: string;
  userEmail: string;
  userName: string;
  status: AttendeeStatusType;
  responseMessage?: string;
  invitedAt: string;
  respondedAt?: string;
}

export interface RecurrenceRuleDto {
  frequency: FrequencyType;
  interval?: number;
  endDate?: string;
  count?: number;
}

export interface RsvpUpdateDto {
  status: AttendeeStatusType;
  responseMessage?: string;
}

export interface CalendarShareDto {
  calendarId: string;
  sharedWithEmail: string;
  permission?: string;
}

export const AttendeeStatus = {
  Pending: 'Pending',
  Accepted: 'Accepted',
  Declined: 'Declined'
} as const;

export type AttendeeStatusType = typeof AttendeeStatus[keyof typeof AttendeeStatus];

export const Frequency = {
  Daily: 'Daily',
  Weekly: 'Weekly',
  Monthly: 'Monthly'
} as const;

export type FrequencyType = typeof Frequency[keyof typeof Frequency];

// FullCalendar event interface
export interface CalendarEvent {
  id: string;
  title: string;
  start: string;
  end: string;
  allDay?: boolean;
  extendedProps?: {
    description?: string;
    location?: string;
    calendarId: string;
    calendarName: string;
    attendees?: AttendeeResponseDto[];
  };
}