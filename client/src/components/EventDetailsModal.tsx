import React, { useState } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  Typography,
  Box,
  Chip,
  Avatar,
  Divider,
  IconButton,
  Menu,
  MenuItem,
  List,
  ListItem,
  ListItemText,
  ListItemAvatar,
} from '@mui/material';
import { MoreVert, Edit, Delete, Person, Event, LocationOn, AccessTime } from '@mui/icons-material';
import { format } from 'date-fns';
import type { EventResponseDto } from '../types/api';
import { AttendeeStatus } from '../types/api';
import { apiService } from '../services/api';

interface EventDetailsModalProps {
  open: boolean;
  onClose: () => void;
  event: EventResponseDto | null;
  onEdit?: (event: EventResponseDto) => void;
  onDelete?: (eventId: string) => void;
  currentUserId?: string;
}

const EventDetailsModal: React.FC<EventDetailsModalProps> = ({
  open,
  onClose,
  event,
  onEdit,
  onDelete,
  currentUserId,
}) => {
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);
  const [updatingRsvp, setUpdatingRsvp] = useState<string | null>(null);

  if (!event) return null;

  const handleMenuClick = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleMenuClose = () => {
    setAnchorEl(null);
  };

  const handleEdit = () => {
    if (onEdit) {
      onEdit(event);
    }
    handleMenuClose();
  };

  const handleDelete = () => {
    if (onDelete && window.confirm('Are you sure you want to delete this event?')) {
      onDelete(event.id);
    }
    handleMenuClose();
  };

  const handleRsvpUpdate = async (attendeeId: string, status: typeof AttendeeStatus.Accepted | typeof AttendeeStatus.Declined) => {
    setUpdatingRsvp(attendeeId);
    try {
      await apiService.updateRsvp(attendeeId, { status });
      // Refresh would be handled by parent component
      window.location.reload(); // Temporary solution
    } catch (error) {
      console.error('Failed to update RSVP:', error);
    } finally {
      setUpdatingRsvp(null);
    }
  };

  const currentUserAttendee = event.attendees.find(a => a.userId === currentUserId);
  const isOwner = event.createdById === currentUserId;

  const formatDateTime = (dateString: string) => {
    const date = new Date(dateString);
    return format(date, 'PPP p');
  };

  const getStatusColor = (status: typeof AttendeeStatus.Accepted | typeof AttendeeStatus.Declined | typeof AttendeeStatus.Pending) => {
    switch (status) {
      case AttendeeStatus.Accepted:
        return 'success';
      case AttendeeStatus.Declined:
        return 'error';
      default:
        return 'default';
    }
  };

  return (
    <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
      <DialogTitle sx={{ pb: 1 }}>
        <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            {event.title}
          </Typography>
          {(isOwner || currentUserAttendee) && (
            <IconButton onClick={handleMenuClick}>
              <MoreVert />
            </IconButton>
          )}
        </Box>
      </DialogTitle>

      <Menu
        anchorEl={anchorEl}
        open={Boolean(anchorEl)}
        onClose={handleMenuClose}
      >
        {isOwner && (
          <MenuItem onClick={handleEdit}>
            <Edit sx={{ mr: 1 }} />
            Edit Event
          </MenuItem>
        )}
        {isOwner && (
          <MenuItem onClick={handleDelete}>
            <Delete sx={{ mr: 1 }} />
            Delete Event
          </MenuItem>
        )}
      </Menu>

      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
          {/* Date and Time */}
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <AccessTime color="action" />
            <Box>
              <Typography variant="body1">
                {event.isAllDay
                  ? `${format(new Date(event.startDateTime), 'PPP')} (All day)`
                  : `${formatDateTime(event.startDateTime)} - ${format(new Date(event.endDateTime), 'p')}`
                }
              </Typography>
              {event.recurrenceRule && (
                <Typography variant="body2" color="text.secondary">
                  Recurring: {event.recurrenceRule.frequency.toLowerCase()}
                  {event.recurrenceRule.interval && event.recurrenceRule.interval > 1
                    ? ` (every ${event.recurrenceRule.interval})`
                    : ''
                  }
                </Typography>
              )}
            </Box>
          </Box>

          {/* Location */}
          {event.location && (
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
              <LocationOn color="action" />
              <Typography variant="body1">{event.location}</Typography>
            </Box>
          )}

          {/* Description */}
          {event.description && (
            <Box>
              <Typography variant="body1">{event.description}</Typography>
            </Box>
          )}

          {/* Calendar */}
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            <Event color="action" />
            <Typography variant="body1">{event.calendarName}</Typography>
          </Box>

          {/* Attendees */}
          {event.attendees.length > 0 && (
            <>
              <Divider sx={{ my: 1 }} />
              <Typography variant="h6" gutterBottom>
                Attendees ({event.attendees.length})
              </Typography>
              <List dense>
                {event.attendees.map((attendee) => (
                  <ListItem key={attendee.id} sx={{ px: 0 }}>
                    <ListItemAvatar>
                      <Avatar sx={{ width: 32, height: 32 }}>
                        <Person />
                      </Avatar>
                    </ListItemAvatar>
                    <ListItemText
                      primary={attendee.userName}
                      secondary={attendee.userEmail}
                    />
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                      <Chip
                        label={attendee.status}
                        size="small"
                        color={getStatusColor(attendee.status)}
                        variant="outlined"
                      />
                      {attendee.userId === currentUserId && attendee.status === AttendeeStatus.Pending && (
                        <Box sx={{ display: 'flex', gap: 0.5 }}>
                          <Button
                            size="small"
                            variant="outlined"
                            color="success"
                            onClick={() => handleRsvpUpdate(attendee.id, AttendeeStatus.Accepted)}
                            disabled={updatingRsvp === attendee.id}
                          >
                            Accept
                          </Button>
                          <Button
                            size="small"
                            variant="outlined"
                            color="error"
                            onClick={() => handleRsvpUpdate(attendee.id, AttendeeStatus.Declined)}
                            disabled={updatingRsvp === attendee.id}
                          >
                            Decline
                          </Button>
                        </Box>
                      )}
                    </Box>
                  </ListItem>
                ))}
              </List>
            </>
          )}

          {/* Created by */}
          {event.createdByName && (
            <>
              <Divider sx={{ my: 1 }} />
              <Typography variant="body2" color="text.secondary">
                Created by {event.createdByName}
              </Typography>
            </>
          )}
        </Box>
      </DialogContent>

      <DialogActions>
        <Button onClick={onClose}>Close</Button>
      </DialogActions>
    </Dialog>
  );
};

export default EventDetailsModal;