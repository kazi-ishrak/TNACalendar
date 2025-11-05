import React, { useState } from 'react';
import {
  Button,
  Menu,
  MenuItem,
  ListItemIcon,
  ListItemText,
  CircularProgress,
} from '@mui/material';
import { Download, CalendarToday } from '@mui/icons-material';
import { apiService } from '../services/api';

interface ExportButtonProps {
  calendarId?: string;
  variant?: 'contained' | 'outlined' | 'text';
  size?: 'small' | 'medium' | 'large';
}

const ExportButton: React.FC<ExportButtonProps> = ({
  calendarId,
  variant = 'outlined',
  size = 'medium'
}) => {
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null);
  const [exporting, setExporting] = useState<string | null>(null);

  const handleClick = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleClose = () => {
    setAnchorEl(null);
  };

  const handleExport = async (format: 'ics' | 'json') => {
    setExporting(format);
    handleClose();

    try {
      // Use the existing API service method or create a direct call
      const baseURL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api';
      const url = `${baseURL}/export/${format}${calendarId ? `?calendarId=${calendarId}` : ''}`;

      const response = await fetch(url, {
        method: 'GET',
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('accessToken')}`,
        },
      });

      if (!response.ok) {
        throw new Error('Export failed');
      }

      const blob = await response.blob();
      const downloadUrl = window.URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = downloadUrl;
      a.download = `calendar-export.${format}`;
      document.body.appendChild(a);
      a.click();
      window.URL.revokeObjectURL(downloadUrl);
      document.body.removeChild(a);
    } catch (error) {
      console.error('Export failed:', error);
      // You could show a toast notification here
    } finally {
      setExporting(null);
    }
  };

  return (
    <>
      <Button
        variant={variant}
        size={size}
        onClick={handleClick}
        startIcon={<Download />}
        disabled={!!exporting}
      >
        {exporting ? <CircularProgress size={20} /> : 'Export'}
      </Button>

      <Menu
        anchorEl={anchorEl}
        open={Boolean(anchorEl)}
        onClose={handleClose}
      >
        <MenuItem
          onClick={() => handleExport('ics')}
          disabled={!!exporting}
        >
          <ListItemIcon>
            <CalendarToday fontSize="small" />
          </ListItemIcon>
          <ListItemText primary="Export as ICS" secondary="Import into other calendar apps" />
        </MenuItem>

        <MenuItem
          onClick={() => handleExport('json')}
          disabled={!!exporting}
        >
          <ListItemIcon>
            <Download fontSize="small" />
          </ListItemIcon>
          <ListItemText primary="Export as JSON" secondary="Raw calendar data" />
        </MenuItem>
      </Menu>
    </>
  );
};

export default ExportButton;