import React, { useState, useEffect } from 'react';
import {
  Snackbar,
  Alert,
  IconButton,
  Box,
  Typography,
  Chip,
} from '@mui/material';
import { Close, Event, AccessTime } from '@mui/icons-material';
import { format, isToday, isTomorrow } from 'date-fns';

interface Reminder {
  id: string;
  eventId: string;
  eventTitle: string;
  eventStartTime: string;
  reminderTime: string;
  message: string;
}

interface ReminderNotificationProps {
  reminders: Reminder[];
  onDismiss: (reminderId: string) => void;
  onSnooze?: (reminderId: string) => void;
}

const ReminderNotification: React.FC<ReminderNotificationProps> = ({
  reminders,
  onDismiss,
  onSnooze,
}) => {
  const [currentReminder, setCurrentReminder] = useState<Reminder | null>(null);
  const [open, setOpen] = useState(false);

  useEffect(() => {
    if (reminders.length > 0 && !currentReminder) {
      setCurrentReminder(reminders[0]);
      setOpen(true);
    }
  }, [reminders, currentReminder]);

  const handleClose = () => {
    setOpen(false);
    if (currentReminder) {
      onDismiss(currentReminder.id);
      setCurrentReminder(null);
    }
  };

  const handleSnooze = () => {
    if (currentReminder && onSnooze) {
      onSnooze(currentReminder.id);
      setOpen(false);
      setCurrentReminder(null);
    }
  };

  const formatReminderTime = (dateString: string) => {
    const date = new Date(dateString);
    if (isToday(date)) {
      return `Today at ${format(date, 'h:mm a')}`;
    } else if (isTomorrow(date)) {
      return `Tomorrow at ${format(date, 'h:mm a')}`;
    } else {
      return format(date, 'MMM d, h:mm a');
    }
  };

  if (!currentReminder) return null;

  return (
    <Snackbar
      open={open}
      anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
      sx={{ maxWidth: 400 }}
    >
      <Alert
        severity="info"
        variant="filled"
        sx={{
          width: '100%',
          '& .MuiAlert-message': {
            width: '100%',
          },
        }}
        action={
          <Box sx={{ display: 'flex', gap: 1 }}>
            {onSnooze && (
              <Chip
                label="Snooze 5min"
                size="small"
                onClick={handleSnooze}
                sx={{
                  backgroundColor: 'rgba(255, 255, 255, 0.2)',
                  color: 'white',
                  '&:hover': {
                    backgroundColor: 'rgba(255, 255, 255, 0.3)',
                  },
                }}
              />
            )}
            <IconButton
              size="small"
              onClick={handleClose}
              sx={{ color: 'white' }}
            >
              <Close fontSize="small" />
            </IconButton>
          </Box>
        }
      >
        <Box>
          <Typography variant="subtitle2" sx={{ fontWeight: 'bold', mb: 1 }}>
            Event Reminder
          </Typography>

          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, mb: 1 }}>
            <Event fontSize="small" />
            <Typography variant="body2" sx={{ fontWeight: 'medium' }}>
              {currentReminder.eventTitle}
            </Typography>
          </Box>

          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <AccessTime fontSize="small" />
            <Typography variant="body2">
              {formatReminderTime(currentReminder.eventStartTime)}
            </Typography>
          </Box>

          {currentReminder.message && (
            <Typography variant="body2" sx={{ mt: 1, fontStyle: 'italic' }}>
              {currentReminder.message}
            </Typography>
          )}
        </Box>
      </Alert>
    </Snackbar>
  );
};

export default ReminderNotification;