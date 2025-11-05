import React, { useState, useEffect } from 'react';
import {
  TextField,
  Button,
  Paper,
  Typography,
  Box,
  Alert,
  FormControlLabel,
  Switch,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Chip,
  IconButton,
  Divider,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
} from '@mui/material';
import { DateTimePicker } from '@mui/x-date-pickers/DateTimePicker';
import { LocalizationProvider } from '@mui/x-date-pickers/LocalizationProvider';
import { AdapterDateFns } from '@mui/x-date-pickers/AdapterDateFns';
import { Add, Delete } from '@mui/icons-material';
import { apiService } from '../services/api';
import type { EventCreateDto, EventResponseDto, EventUpdateDto, CalendarResponseDto, RecurrenceRuleDto, AttendeeCreateDto } from '../types/api';
import { Frequency } from '../types/api';

interface EventFormProps {
  open: boolean;
  onClose: () => void;
  onSave: (event: EventResponseDto) => void;
  event?: EventResponseDto | null;
  selectedDate?: Date;
  calendars: CalendarResponseDto[];
  selectedCalendarId?: string;
}

const EventForm: React.FC<EventFormProps> = ({
  open,
  onClose,
  onSave,
  event,
  selectedDate,
  calendars,
  selectedCalendarId,
}) => {
  const [formData, setFormData] = useState<EventCreateDto>({
    title: '',
    description: '',
    startDateTime: selectedDate ? selectedDate.toISOString() : '',
    endDateTime: selectedDate ? new Date(selectedDate.getTime() + 60 * 60 * 1000).toISOString() : '',
    location: '',
    isAllDay: false,
    calendarId: selectedCalendarId || '',
    attendeeIds: [],
    recurrenceRule: undefined,
  });
  const [attendees, setAttendees] = useState<string[]>([]);
  const [newAttendeeEmail, setNewAttendeeEmail] = useState('');
  const [recurrenceEnabled, setRecurrenceEnabled] = useState(false);
  const [recurrenceData, setRecurrenceData] = useState<RecurrenceRuleDto>({
    frequency: Frequency.Weekly,
    interval: 1,
  });
  const [error, setError] = useState<string>('');
  const [isLoading, setIsLoading] = useState(false);

  useEffect(() => {
    if (event) {
      setFormData({
        title: event.title,
        description: event.description || '',
        startDateTime: event.startDateTime,
        endDateTime: event.endDateTime,
        location: event.location || '',
        isAllDay: event.isAllDay,
        calendarId: event.calendarId,
        attendeeIds: event.attendees.map(a => a.userId),
        recurrenceRule: event.recurrenceRule,
      });
      setAttendees(event.attendees.map(a => a.userEmail));
      setRecurrenceEnabled(!!event.recurrenceRule);
      if (event.recurrenceRule) {
        setRecurrenceData(event.recurrenceRule);
      }
    } else if (selectedDate) {
      setFormData(prev => ({
        ...prev,
        startDateTime: selectedDate.toISOString(),
        endDateTime: new Date(selectedDate.getTime() + 60 * 60 * 1000).toISOString(),
        calendarId: selectedCalendarId || prev.calendarId,
      }));
    }
  }, [event, selectedDate, selectedCalendarId]);

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSwitchChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, checked } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: checked,
    }));
  };

  const handleDateChange = (field: 'startDateTime' | 'endDateTime') => (date: Date | null) => {
    if (date) {
      setFormData(prev => ({
        ...prev,
        [field]: date.toISOString(),
      }));
    }
  };

  const handleAddAttendee = () => {
    if (newAttendeeEmail && !attendees.includes(newAttendeeEmail)) {
      setAttendees(prev => [...prev, newAttendeeEmail]);
      setNewAttendeeEmail('');
    }
  };

  const handleRemoveAttendee = (email: string) => {
    setAttendees(prev => prev.filter(a => a !== email));
  };

  const handleRecurrenceChange = (e: any) => {
    const { name, value } = e.target;
    setRecurrenceData(prev => ({
      ...prev,
      [name]: name === 'interval' ? parseInt(value) : value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      const finalFormData = {
        ...formData,
        attendeeIds: attendees,
        recurrenceRule: recurrenceEnabled ? recurrenceData : undefined,
      };

      let savedEvent: EventResponseDto;
      if (event) {
        const updateData: EventUpdateDto = {
          title: finalFormData.title,
          description: finalFormData.description,
          startDateTime: finalFormData.startDateTime,
          endDateTime: finalFormData.endDateTime,
          location: finalFormData.location,
          isAllDay: finalFormData.isAllDay,
          attendeeIds: finalFormData.attendeeIds,
          recurrenceRule: finalFormData.recurrenceRule,
        };
        savedEvent = await apiService.updateEvent(event.id, updateData);
      } else {
        savedEvent = await apiService.createEvent(finalFormData);
      }
      onSave(savedEvent);
      onClose();
    } catch (err: any) {
      if (err.response?.status === 400) {
        setError('Please check your input and try again');
      } else {
        setError('Failed to save event');
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle>
        {event ? 'Edit Event' : 'Create Event'}
      </DialogTitle>

      <form onSubmit={handleSubmit}>
        <DialogContent>
          {error && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {error}
            </Alert>
          )}

          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
            <TextField
              label="Title"
              name="title"
              value={formData.title}
              onChange={handleChange}
              required
              fullWidth
              variant="outlined"
            />

            <TextField
              label="Description"
              name="description"
              value={formData.description}
              onChange={handleChange}
              multiline
              rows={3}
              fullWidth
              variant="outlined"
            />

            <TextField
              select
              label="Calendar"
              name="calendarId"
              value={formData.calendarId}
              onChange={handleChange}
              required
              fullWidth
              variant="outlined"
              SelectProps={{
                native: true,
              }}
            >
              <option value="">Select a calendar</option>
              {calendars.map((calendar) => (
                <option key={calendar.id} value={calendar.id}>
                  {calendar.name}
                </option>
              ))}
            </TextField>

            <FormControlLabel
              control={
                <Switch
                  checked={formData.isAllDay}
                  onChange={handleSwitchChange}
                  name="isAllDay"
                />
              }
              label="All day event"
            />

            <LocalizationProvider dateAdapter={AdapterDateFns}>
              <DateTimePicker
                label="Start Date & Time"
                value={formData.startDateTime ? new Date(formData.startDateTime) : null}
                onChange={handleDateChange('startDateTime')}
                slotProps={{ textField: { fullWidth: true } }}
              />

              <DateTimePicker
                label="End Date & Time"
                value={formData.endDateTime ? new Date(formData.endDateTime) : null}
                onChange={handleDateChange('endDateTime')}
                slotProps={{ textField: { fullWidth: true } }}
              />
            </LocalizationProvider>

            <TextField
              label="Location"
              name="location"
              value={formData.location}
              onChange={handleChange}
              fullWidth
              variant="outlined"
              placeholder="e.g., Conference Room A, Online"
            />

            {/* Attendees Section */}
            <Divider sx={{ my: 2 }} />
            <Typography variant="h6" gutterBottom>
              Attendees
            </Typography>
            <Box sx={{ display: 'flex', gap: 1, mb: 2 }}>
              <TextField
                label="Add attendee email"
                type="email"
                value={newAttendeeEmail}
                onChange={(e) => setNewAttendeeEmail(e.target.value)}
                fullWidth
                variant="outlined"
                size="small"
                placeholder="user@example.com"
              />
              <Button
                variant="outlined"
                onClick={handleAddAttendee}
                disabled={!newAttendeeEmail}
                startIcon={<Add />}
              >
                Add
              </Button>
            </Box>
            <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 1, mb: 2 }}>
              {attendees.map((email) => (
                <Chip
                  key={email}
                  label={email}
                  onDelete={() => handleRemoveAttendee(email)}
                  size="small"
                  variant="outlined"
                />
              ))}
            </Box>

            {/* Recurrence Section */}
            <Divider sx={{ my: 2 }} />
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <FormControlLabel
                control={
                  <Switch
                    checked={recurrenceEnabled}
                    onChange={(e) => setRecurrenceEnabled(e.target.checked)}
                  />
                }
                label="Recurring Event"
              />
            </Box>

            {recurrenceEnabled && (
              <Box sx={{ display: 'flex', gap: 2, flexWrap: 'wrap' }}>
                <FormControl size="small" sx={{ minWidth: 120 }}>
                  <InputLabel>Frequency</InputLabel>
                  <Select
                    name="frequency"
                    value={recurrenceData.frequency}
                    onChange={handleRecurrenceChange}
                    label="Frequency"
                  >
                    <MenuItem value={Frequency.Daily}>Daily</MenuItem>
                    <MenuItem value={Frequency.Weekly}>Weekly</MenuItem>
                    <MenuItem value={Frequency.Monthly}>Monthly</MenuItem>
                  </Select>
                </FormControl>
                <TextField
                  label="Interval"
                  name="interval"
                  type="number"
                  value={recurrenceData.interval || 1}
                  onChange={handleRecurrenceChange}
                  size="small"
                  sx={{ minWidth: 100 }}
                  inputProps={{ min: 1 }}
                />
                <TextField
                  label="End Date (optional)"
                  name="endDate"
                  type="date"
                  value={recurrenceData.endDate ? recurrenceData.endDate.split('T')[0] : ''}
                  onChange={(e) => setRecurrenceData(prev => ({
                    ...prev,
                    endDate: e.target.value ? new Date(e.target.value).toISOString() : undefined
                  }))}
                  size="small"
                  InputLabelProps={{ shrink: true }}
                />
              </Box>
            )}
          </Box>
        </DialogContent>

        <DialogActions>
          <Button onClick={onClose} disabled={isLoading}>
            Cancel
          </Button>
          <Button type="submit" variant="contained" disabled={isLoading}>
            {isLoading ? 'Saving...' : (event ? 'Update' : 'Create')}
          </Button>
        </DialogActions>
      </form>
    </Dialog>
  );
};

export default EventForm;