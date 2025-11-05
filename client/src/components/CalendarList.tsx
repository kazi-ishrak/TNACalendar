import React, { useState } from 'react';
import {
  List,
  ListItem,
  ListItemButton,
  ListItemText,
  ListItemIcon,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Button,
  Box,
  Typography,
  Alert,
  FormControlLabel,
  Switch,
  Chip,
  Divider,
} from '@mui/material';
import { CalendarToday, Add, Edit, Delete, Share, Person } from '@mui/icons-material';
import type { CalendarResponseDto, CalendarCreateDto, CalendarShareDto } from '../types/api';
import { apiService } from '../services/api';

interface CalendarListProps {
  calendars: CalendarResponseDto[];
  selectedCalendar: CalendarResponseDto | null;
  onSelectCalendar: (calendar: CalendarResponseDto | null) => void;
  onCreateCalendar: (calendarData: CalendarCreateDto) => Promise<void>;
  onUpdateCalendar: (id: string, calendarData: Partial<CalendarCreateDto>) => Promise<void>;
  onDeleteCalendar: (id: string) => Promise<void>;
}

const CalendarList: React.FC<CalendarListProps> = ({
  calendars,
  selectedCalendar,
  onSelectCalendar,
  onCreateCalendar,
  onUpdateCalendar,
  onDeleteCalendar,
}) => {
  const [createDialogOpen, setCreateDialogOpen] = useState(false);
  const [editDialogOpen, setEditDialogOpen] = useState(false);
  const [shareDialogOpen, setShareDialogOpen] = useState(false);
  const [editingCalendar, setEditingCalendar] = useState<CalendarResponseDto | null>(null);
  const [sharingCalendar, setSharingCalendar] = useState<CalendarResponseDto | null>(null);
  const [formData, setFormData] = useState<CalendarCreateDto>({
    name: '',
    description: '',
    isPublic: false,
  });
  const [shareData, setShareData] = useState<CalendarShareDto>({
    calendarId: '',
    sharedWithEmail: '',
    permission: 'read',
  });
  const [error, setError] = useState<string>('');
  const [shareError, setShareError] = useState<string>('');
  const [isLoading, setIsLoading] = useState(false);
  const [isSharing, setIsSharing] = useState(false);

  const resetForm = () => {
    setFormData({
      name: '',
      description: '',
      isPublic: false,
    });
    setError('');
  };

  const resetShareForm = () => {
    setShareData({
      calendarId: '',
      sharedWithEmail: '',
      permission: 'read',
    });
    setShareError('');
  };

  const handleCreateClick = () => {
    resetForm();
    setCreateDialogOpen(true);
  };

  const handleEditClick = (calendar: CalendarResponseDto) => {
    setEditingCalendar(calendar);
    setFormData({
      name: calendar.name,
      description: calendar.description || '',
      isPublic: calendar.isPublic,
    });
    setEditDialogOpen(true);
  };

  const handleShareClick = (calendar: CalendarResponseDto) => {
    setSharingCalendar(calendar);
    setShareData({
      calendarId: calendar.id,
      sharedWithEmail: '',
      permission: 'read',
    });
    setShareDialogOpen(true);
  };

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      await onCreateCalendar(formData);
      setCreateDialogOpen(false);
      resetForm();
    } catch (err) {
      setError('Failed to create calendar');
    } finally {
      setIsLoading(false);
    }
  };

  const handleEditSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setIsLoading(true);

    try {
      if (editingCalendar) {
        await onUpdateCalendar(editingCalendar.id, formData);
        setEditDialogOpen(false);
        setEditingCalendar(null);
        resetForm();
      }
    } catch (err) {
      setError('Failed to update calendar');
    } finally {
      setIsLoading(false);
    }
  };

  const handleShareSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setShareError('');
    setIsSharing(true);

    try {
      await apiService.shareCalendar(shareData);
      setShareDialogOpen(false);
      setSharingCalendar(null);
      resetShareForm();
    } catch (err: any) {
      if (err.response?.status === 404) {
        setShareError('User not found');
      } else if (err.response?.status === 409) {
        setShareError('Calendar is already shared with this user');
      } else {
        setShareError('Failed to share calendar');
      }
    } finally {
      setIsSharing(false);
    }
  };

  const handleDeleteClick = async (calendar: CalendarResponseDto) => {
    if (window.confirm(`Are you sure you want to delete "${calendar.name}"?`)) {
      try {
        await onDeleteCalendar(calendar.id);
      } catch (err) {
        console.error('Failed to delete calendar:', err);
      }
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value, type, checked } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value,
    }));
  };

  const handleShareChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setShareData(prev => ({
      ...prev,
      [name]: value,
    }));
  };

  return (
    <>
      <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', mb: 2 }}>
        <Typography variant="h6">Calendars</Typography>
        <IconButton onClick={handleCreateClick} color="primary">
          <Add />
        </IconButton>
      </Box>

      <List>
        {calendars.map((calendar) => (
          <ListItem key={calendar.id} disablePadding>
            <ListItemButton
              selected={selectedCalendar?.id === calendar.id}
              onClick={() => onSelectCalendar(calendar)}
            >
              <ListItemIcon>
                <CalendarToday />
              </ListItemIcon>
              <ListItemText
                primary={
                  <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                    {calendar.name}
                    {calendar.isPublic && (
                      <Chip
                        label="Public"
                        size="small"
                        color="primary"
                        variant="outlined"
                      />
                    )}
                  </Box>
                }
                secondary={calendar.description}
              />
              <Box sx={{ display: 'flex', gap: 1 }}>
                <IconButton
                  size="small"
                  onClick={(e) => {
                    e.stopPropagation();
                    handleShareClick(calendar);
                  }}
                  title="Share calendar"
                >
                  <Share fontSize="small" />
                </IconButton>
                <IconButton
                  size="small"
                  onClick={(e) => {
                    e.stopPropagation();
                    handleEditClick(calendar);
                  }}
                  title="Edit calendar"
                >
                  <Edit fontSize="small" />
                </IconButton>
                <IconButton
                  size="small"
                  onClick={(e) => {
                    e.stopPropagation();
                    handleDeleteClick(calendar);
                  }}
                  title="Delete calendar"
                >
                  <Delete fontSize="small" />
                </IconButton>
              </Box>
            </ListItemButton>
          </ListItem>
        ))}
      </List>

      {/* Create Calendar Dialog */}
      <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="sm" fullWidth>
        <form onSubmit={handleCreateSubmit}>
          <DialogTitle>Create Calendar</DialogTitle>
          <DialogContent>
            {error && (
              <Alert severity="error" sx={{ mb: 2 }}>
                {error}
              </Alert>
            )}
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
              <TextField
                label="Name"
                name="name"
                value={formData.name}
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
            </Box>
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setCreateDialogOpen(false)} disabled={isLoading}>
              Cancel
            </Button>
            <Button type="submit" variant="contained" disabled={isLoading}>
              {isLoading ? 'Creating...' : 'Create'}
            </Button>
          </DialogActions>
        </form>
      </Dialog>

      {/* Share Calendar Dialog */}
      <Dialog open={shareDialogOpen} onClose={() => setShareDialogOpen(false)} maxWidth="sm" fullWidth>
        <form onSubmit={handleShareSubmit}>
          <DialogTitle>Share Calendar</DialogTitle>
          <DialogContent>
            {shareError && (
              <Alert severity="error" sx={{ mb: 2 }}>
                {shareError}
              </Alert>
            )}
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
              <Typography variant="body2" color="text.secondary">
                Share "{sharingCalendar?.name}" with another user
              </Typography>
              <TextField
                label="Email Address"
                name="sharedWithEmail"
                type="email"
                value={shareData.sharedWithEmail}
                onChange={handleShareChange}
                required
                fullWidth
                variant="outlined"
                placeholder="user@example.com"
              />
              <TextField
                select
                label="Permission Level"
                name="permission"
                value={shareData.permission}
                onChange={handleShareChange}
                fullWidth
                variant="outlined"
                SelectProps={{
                  native: true,
                }}
              >
                <option value="read">Read Only</option>
                <option value="write">Read & Write</option>
              </TextField>
            </Box>
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setShareDialogOpen(false)} disabled={isSharing}>
              Cancel
            </Button>
            <Button type="submit" variant="contained" disabled={isSharing}>
              {isSharing ? 'Sharing...' : 'Share'}
            </Button>
          </DialogActions>
        </form>
      </Dialog>

      {/* Edit Calendar Dialog */}
      <Dialog open={editDialogOpen} onClose={() => setEditDialogOpen(false)} maxWidth="sm" fullWidth>
        <form onSubmit={handleEditSubmit}>
          <DialogTitle>Edit Calendar</DialogTitle>
          <DialogContent>
            {error && (
              <Alert severity="error" sx={{ mb: 2 }}>
                {error}
              </Alert>
            )}
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
              <TextField
                label="Name"
                name="name"
                value={formData.name}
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
            </Box>
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setEditDialogOpen(false)} disabled={isLoading}>
              Cancel
            </Button>
            <Button type="submit" variant="contained" disabled={isLoading}>
              {isLoading ? 'Updating...' : 'Update'}
            </Button>
          </DialogActions>
        </form>
      </Dialog>
    </>
  );
};

export default CalendarList;