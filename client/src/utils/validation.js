import { z } from 'zod';

export const loginSchema = z.object({
  email: z.string().email('Invalid email address'),
  password: z.string().min(1, 'Password is required'),
});

export const registerSchema = z.object({
  email: z.string().email('Invalid email address'),
  password: z
    .string()
    .min(8, 'Password must be at least 8 characters')
    .max(100, 'Password must not exceed 100 characters')
    .regex(/[A-Z]/, 'Password must contain at least one uppercase letter')
    .regex(/[a-z]/, 'Password must contain at least one lowercase letter')
    .regex(/[0-9]/, 'Password must contain at least one digit')
    .regex(/[^a-zA-Z0-9]/, 'Password must contain at least one special character'),
  confirmPassword: z.string(),
  firstName: z.string().min(1, 'First name is required').max(100, 'First name must not exceed 100 characters'),
  lastName: z.string().min(1, 'Last name is required').max(100, 'Last name must not exceed 100 characters'),
  phoneNumber: z.string().max(20, 'Phone number must not exceed 20 characters').optional().or(z.literal('')),
  role: z.enum(['Customer', 'Provider'], { required_error: 'Role is required' }),
  businessName: z.string().max(200, 'Business name must not exceed 200 characters').optional().or(z.literal('')),
  description: z.string().max(1000, 'Description must not exceed 1000 characters').optional().or(z.literal('')),
  address: z.string().max(200, 'Address must not exceed 200 characters').optional().or(z.literal('')),
  city: z.string().max(100, 'City must not exceed 100 characters').optional().or(z.literal('')),
  postalCode: z.string().max(20, 'Postal code must not exceed 20 characters').optional().or(z.literal('')),
  businessPhone: z.string().max(20, 'Business phone must not exceed 20 characters').optional().or(z.literal('')),
  websiteUrl: z.string().url('Invalid website URL format').optional().or(z.literal('')),
}).refine((data) => data.password === data.confirmPassword, {
  message: 'Passwords do not match',
  path: ['confirmPassword'],
}).refine((data) => {
  if (data.role === 'Provider') {
    return data.businessName && data.businessName.trim().length > 0;
  }
  return true;
}, {
  message: 'Business name is required for providers',
  path: ['businessName'],
});

export const createServiceSchema = z.object({
  name: z.string().min(1, 'Service name is required').max(200, 'Service name must not exceed 200 characters'),
  description: z.string().min(1, 'Description is required').max(2000, 'Description must not exceed 2000 characters'),
  category: z.string().min(1, 'Category is required').max(100, 'Category must not exceed 100 characters'),
  price: z.number().min(0.01, 'Price must be greater than zero').max(100000, 'Price must not exceed 100,000'),
  durationMinutes: z.number().min(1, 'Duration must be greater than zero').max(1440, 'Duration must not exceed 24 hours (1440 minutes)'),
  imageUrl: z.string().url('Invalid image URL format').optional().or(z.literal('')),
});

export const updateServiceSchema = createServiceSchema.extend({
  id: z.string().uuid('Invalid service ID'),
  isActive: z.boolean(),
});

// Base schema without refine - so we can extend it
const baseAvailabilitySchema = z.object({
  dayOfWeek: z.number().min(0).max(6),
  startTime: z.string().regex(/^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/, 'Invalid time format (HH:mm)'),
  endTime: z.string().regex(/^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/, 'Invalid time format (HH:mm)'),
});

// Create schema with refine
export const createAvailabilitySchema = baseAvailabilitySchema.refine((data) => data.startTime < data.endTime, {
  message: 'Start time must be before end time',
  path: ['endTime'],
});

// Extend base schema, THEN apply refine
export const updateAvailabilitySchema = baseAvailabilitySchema.extend({
  id: z.string().uuid('Invalid availability ID'),
  isActive: z.boolean(),
}).refine((data) => data.startTime < data.endTime, {
  message: 'Start time must be before end time',
  path: ['endTime'],
});

export const createBookingSchema = z.object({
  serviceId: z.string().uuid('Invalid service ID'),
  bookingDate: z.string().refine((date) => {
    const selectedDate = new Date(date);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return selectedDate >= today;
  }, 'Cannot book in the past'),
  startTime: z.string().regex(/^([0-1]?[0-9]|2[0-3]):[0-5][0-9]$/, 'Invalid time format (HH:mm)'),
  customerNotes: z.string().max(1000, 'Customer notes must not exceed 1000 characters').optional().or(z.literal('')),
});

export const rejectBookingSchema = z.object({
  id: z.string().uuid('Invalid booking ID'),
  reason: z.string().max(500, 'Reason must not exceed 500 characters').optional().or(z.literal('')),
});

export const cancelBookingSchema = z.object({
  id: z.string().uuid('Invalid booking ID'),
  reason: z.string().max(500, 'Reason must not exceed 500 characters').optional().or(z.literal('')),
});

export const bookingFilterSchema = z.object({
  status: z.string().optional(),
  fromDate: z.string().optional(),
  toDate: z.string().optional(),
  page: z.number().min(1).default(1),
  pageSize: z.number().min(1).max(100).default(10),
});

export const forgotPasswordSchema = z.object({
  email: z.string().email('Invalid email address'),
});

export const resetPasswordSchema = z.object({
  token: z.string().min(1, 'Reset token is required'),
  password: z.string()
    .min(8, 'Password must be at least 8 characters')
    .max(100, 'Password must not exceed 100 characters')
    .regex(/[A-Z]/, 'Password must contain at least one uppercase letter')
    .regex(/[a-z]/, 'Password must contain at least one lowercase letter')
    .regex(/[0-9]/, 'Password must contain at least one digit')
    .regex(/[^a-zA-Z0-9]/, 'Password must contain at least one special character'),
  confirmPassword: z.string(),
}).refine((data) => data.password === data.confirmPassword, {
  message: 'Passwords do not match',
  path: ['confirmPassword'],
});

export const serviceFilterSchema = z.object({
  category: z.string().optional(),
  minPrice: z.number().min(0).optional(),
  maxPrice: z.number().min(0).optional(),
  searchTerm: z.string().optional(),
  page: z.number().min(1).default(1),
  pageSize: z.number().min(1).max(100).default(10),
});