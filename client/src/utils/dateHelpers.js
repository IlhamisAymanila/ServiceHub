import { format, parseISO, isBefore, isAfter, startOfDay, endOfDay, addMinutes, isEqual } from 'date-fns';

export const formatDate = (date, pattern = 'MMM d, yyyy') => {
  if (!date) return '';
  return format(new Date(date), pattern);
};

export const formatTime = (time) => {
  if (!time) return '';
  // Handle both "HH:mm:ss" and "HH:mm" formats
  const [hours, minutes] = time.split(':').map(Number);
  const date = new Date();
  date.setHours(hours, minutes, 0, 0);
  return format(date, 'h:mm a');
};

export const formatDateTime = (date, time) => {
  if (!date) return '';
  const dateObj = new Date(date);
  if (time) {
    const [hours, minutes] = time.split(':').map(Number);
    dateObj.setHours(hours, minutes, 0, 0);
  }
  return format(dateObj, 'MMM d, yyyy \'at\' h:mm a');
};

export const isPastDate = (date) => {
  if (!date) return false;
  return isBefore(startOfDay(new Date(date)), startOfDay(new Date()));
};

export const isToday = (date) => {
  if (!date) return false;
  const today = startOfDay(new Date());
  const checkDate = startOfDay(new Date(date));
  return isEqual(checkDate, today);
};

export const getAvailableTimeSlots = (startTime, endTime, durationMinutes) => {
  const slots = [];
  const [startHour, startMinute] = startTime.split(':').map(Number);
  const [endHour, endMinute] = endTime.split(':').map(Number);
  
  const start = new Date();
  start.setHours(startHour, startMinute, 0, 0);
  
  const end = new Date();
  end.setHours(endHour, endMinute, 0, 0);
  
  let current = new Date(start);
  while (isBefore(addMinutes(current, durationMinutes), end) || isEqual(addMinutes(current, durationMinutes), end)) {
    slots.push(format(current, 'HH:mm'));
    current = addMinutes(current, durationMinutes);
  }
  
  return slots;
};

export const generateTimeSlots = (startTime, endTime, intervalMinutes) => {
  const slots = [];
  const [startHour, startMinute] = startTime.split(':').map(Number);
  const [endHour, endMinute] = endTime.split(':').map(Number);
  
  const start = new Date();
  start.setHours(startHour, startMinute, 0, 0);
  
  const end = new Date();
  end.setHours(endHour, endMinute, 0, 0);
  
  let current = new Date(start);
  while (isBefore(current, end) || isEqual(current, end)) {
    slots.push({
      value: format(current, 'HH:mm'),
      label: format(current, 'h:mm a'),
    });
    current = addMinutes(current, intervalMinutes);
  }
  
  return slots;
};

export const daysOfWeek = [
  { value: 0, label: 'Sunday', short: 'Sun' },
  { value: 1, label: 'Monday', short: 'Mon' },
  { value: 2, label: 'Tuesday', short: 'Tue' },
  { value: 3, label: 'Wednesday', short: 'Wed' },
  { value: 4, label: 'Thursday', short: 'Thu' },
  { value: 5, label: 'Friday', short: 'Fri' },
  { value: 6, label: 'Saturday', short: 'Sat' },
];

export const getDayLabel = (dayIndex) => {
  const day = daysOfWeek.find(d => d.value === dayIndex);
  return day ? day.label : '';
};

export const getDayShortLabel = (dayIndex) => {
  const day = daysOfWeek.find(d => d.value === dayIndex);
  return day ? day.short : '';
};