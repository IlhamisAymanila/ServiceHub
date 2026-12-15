import api from './api';

export const authService = {
  login: (email, password) => api.post('/auth/login', { email, password }),
  register: (userData) => api.post('/auth/register', userData),
  getMe: () => api.get('/auth/me'),
  forgotPassword: (email) => api.post('/auth/forgot-password', { email }),
  resetPassword: (token, newPassword) => api.post('/auth/reset-password', { token, newPassword }),
};

export const serviceService = {
  getAll: (params) => api.get('/services', { params }),
  getById: (id) => api.get(`/services/${id}`),
  getByProvider: (providerId) => api.get(`/services/provider/${providerId}`),
  create: (data) => api.post('/services', data),
  update: (id, data) => api.put(`/services/${id}`, data),
  delete: (id) => api.delete(`/services/${id}`),
};

export const availabilityService = {
  getByProvider: (providerId) => api.get(`/availability/provider/${providerId}`),
  getSlots: (serviceId, date) => api.get('/availability/slots', { params: { serviceId, date } }),
  create: (data) => api.post('/availability', data),
  update: (id, data) => api.put(`/availability/${id}`, data),
  delete: (id) => api.delete(`/availability/${id}`),
};

// The bookings API returns a paged result ({ items: [...] }); dashboards expect a plain array.
const listBookings = (params) =>
  api.get('/bookings', { params }).then((response) => ({
    ...response,
    data: response.data?.items ?? [],
  }));

export const bookingService = {
  getAll: (params) => api.get('/bookings', { params }),
  getUpcomingByCustomer: () => listBookings({ page: 1, pageSize: 100 }),
  getUpcomingByProvider: () => listBookings({ page: 1, pageSize: 100 }),
  getById: (id) => api.get(`/bookings/${id}`),
  create: (data) => api.post('/bookings', data),
  confirm: (id) => api.put(`/bookings/${id}/confirm`),
  reject: (id, reason) => api.put(`/bookings/${id}/reject`, { id, reason }),
  cancel: (id, reason) => api.put(`/bookings/${id}/cancel`, { id, reason }),
  complete: (id) => api.put(`/bookings/${id}/complete`),
};