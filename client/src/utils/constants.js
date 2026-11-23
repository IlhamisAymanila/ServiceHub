export const USER_ROLES = {
  CUSTOMER: 'Customer',
  PROVIDER: 'Provider',
  ADMIN: 'Admin',
};

export const SERVICE_CATEGORIES = [
  'Health & Wellness',
  'Beauty & Personal Care',
  'Home Services',
  'Education & Tutoring',
  'Professional Services',
  'Automotive',
  'Events & Entertainment',
  'Pet Services',
  'Fitness & Sports',
  'Technology & IT',
];

export const BOOKING_STATUS = {
  PENDING: 'Pending',
  CONFIRMED: 'Confirmed',
  REJECTED: 'Rejected',
  CANCELLED: 'Cancelled',
  COMPLETED: 'Completed',
};

export const BOOKING_STATUS_COLORS = {
  Pending: 'pending',
  Confirmed: 'confirmed',
  Rejected: 'rejected',
  Cancelled: 'cancelled',
  Completed: 'completed',
};

export const API_ENDPOINTS = {
  AUTH: {
    LOGIN: '/auth/login',
    REGISTER: '/auth/register',
    ME: '/auth/me',
  },
  SERVICES: {
    BASE: '/services',
    BY_ID: (id) => `/services/${id}`,
    BY_PROVIDER: (providerId) => `/services/provider/${providerId}`,
  },
  AVAILABILITY: {
    BASE: '/availability',
    BY_PROVIDER: (providerId) => `/availability/provider/${providerId}`,
    SLOTS: '/availability/slots',
    BY_ID: (id) => `/availability/${id}`,
  },
  BOOKINGS: {
    BASE: '/bookings',
    BY_ID: (id) => `/bookings/${id}`,
    CONFIRM: (id) => `/bookings/${id}/confirm`,
    REJECT: (id) => `/bookings/${id}/reject`,
    CANCEL: (id) => `/bookings/${id}/cancel`,
    COMPLETE: (id) => `/bookings/${id}/complete`,
  },
};

export const STORAGE_KEYS = {
  ACCESS_TOKEN: 'accessToken',
  USER: 'user',
};

export const PAGINATION_DEFAULTS = {
  PAGE: 1,
  PAGE_SIZE: 10,
  MAX_PAGE_SIZE: 100,
};

export const VALIDATION_LIMITS = {
  PASSWORD_MIN_LENGTH: 8,
  PASSWORD_MAX_LENGTH: 100,
  NAME_MAX_LENGTH: 100,
  BUSINESS_NAME_MAX_LENGTH: 200,
  DESCRIPTION_MAX_LENGTH: 2000,
  CATEGORY_MAX_LENGTH: 100,
  PHONE_MAX_LENGTH: 20,
  ADDRESS_MAX_LENGTH: 200,
  CITY_MAX_LENGTH: 100,
  POSTAL_CODE_MAX_LENGTH: 20,
  NOTES_MAX_LENGTH: 1000,
  REASON_MAX_LENGTH: 500,
  PRICE_MAX: 100000,
  DURATION_MAX_MINUTES: 1440,
};

export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  REGISTER: '/register',
  SERVICES: '/services',
  SERVICE_DETAIL: (id) => `/services/${id}`,
  DASHBOARD: '/dashboard',
  BOOKINGS: '/bookings',
  BOOKING_DETAIL: (id) => `/bookings/${id}`,
  CREATE_BOOKING: (serviceId) => `/bookings/create/${serviceId}`,
  AVAILABILITY: '/availability',
  PROFILE: '/profile',
  ADMIN: '/admin',
  ADMIN_USERS: '/admin/users',
  ADMIN_PROVIDERS: '/admin/providers',
  ADMIN_SERVICES: '/admin/services',
  ADMIN_BOOKINGS: '/admin/bookings',
};