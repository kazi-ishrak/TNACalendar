import React, { useRef } from 'react';
import FullCalendar from '@fullcalendar/react';
import dayGridPlugin from '@fullcalendar/daygrid';
import timeGridPlugin from '@fullcalendar/timegrid';
import interactionPlugin from '@fullcalendar/interaction';
import type { CalendarEvent } from '../types/api';
import styles from './Calendar.module.css';

interface CalendarProps {
  events: CalendarEvent[];
  onEventClick: (eventId: string) => void;
  onDateClick: (date: Date) => void;
  onEventDrop?: (eventId: string, newStart: Date, newEnd?: Date) => void;
  onEventResize?: (eventId: string, newStart: Date, newEnd: Date) => void;
}

const Calendar: React.FC<CalendarProps> = ({
  events,
  onEventClick,
  onDateClick,
  onEventDrop,
  onEventResize
}) => {
  const calendarRef = useRef<FullCalendar>(null);

  const handleEventClick = (info: any) => {
    onEventClick(info.event.id);
  };

  const handleDateClick = (info: any) => {
    onDateClick(info.date);
  };

  const handleEventDrop = (info: any) => {
    if (onEventDrop) {
      const eventId = info.event.id;
      const newStart = info.event.start;
      const newEnd = info.event.end;
      onEventDrop(eventId, newStart, newEnd);
    }
  };

  const handleEventResize = (info: any) => {
    if (onEventResize) {
      const eventId = info.event.id;
      const newStart = info.event.start;
      const newEnd = info.event.end;
      onEventResize(eventId, newStart, newEnd);
    }
  };

  return (
    <div className={styles.calendarContainer}>
      <FullCalendar
        ref={calendarRef}
        plugins={[dayGridPlugin, timeGridPlugin, interactionPlugin]}
        headerToolbar={{
          left: 'prev,next today',
          center: 'title',
          right: 'dayGridMonth,timeGridWeek,timeGridDay'
        }}
        initialView="dayGridMonth"
        editable={true}
        selectable={true}
        selectMirror={true}
        dayMaxEvents={true}
        weekends={true}
        events={events}
        eventClick={handleEventClick}
        dateClick={handleDateClick}
        eventDrop={handleEventDrop}
        eventResize={handleEventResize}
        height="auto"
        aspectRatio={1.35}
        eventDisplay="block"
        eventTimeFormat={{
          hour: 'numeric',
          minute: '2-digit',
          meridiem: 'short'
        }}
      />
    </div>
  );
};

export default Calendar;