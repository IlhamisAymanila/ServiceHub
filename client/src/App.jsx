import { Suspense, lazy } from 'react';
import { Routes, Route, Navigate } from 'react-router-dom';
import PublicLayout from './layouts/PublicLayout';
import AuthenticatedLayout from './layouts/AuthenticatedLayout';
import AdminLayout from './layouts/AdminLayout';

// Public pages (loaded immediately)
import HomePage from './pages/HomePage';
import ServicesPage from './pages/ServicesPage';
import ServiceDetailPage from './pages/ServiceDetailPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';
import ForgotPasswordPage from './pages/ForgotPasswordPage';
import ResetPasswordPage from './pages/ResetPasswordPage';

// Customer pages (loaded immediately - core customer experience)
import CustomerDashboard from './pages/customer/CustomerDashboard';
import MyBookingsPage from './pages/customer/MyBookingsPage';
// import CreateBookingPage from './pages/customer/CreateBookingPage'; // TODO: Create this file
import BookingDetailPage from './pages/customer/BookingDetailPage';
import CustomerProfilePage from './pages/customer/CustomerProfilePage';

// Lazy-loaded provider pages (code-split by route)
const ProviderDashboard = lazy(() => import('./pages/provider/ProviderDashboard'));
const MyServicesPage = lazy(() => import('./pages/provider/MyServicesPage'));
const CreateEditServicePage = lazy(() => import('./pages/provider/CreateEditServicePage'));
const AvailabilityPage = lazy(() => import('./pages/provider/AvailabilityPage'));
const ProviderBookingsPage = lazy(() => import('./pages/provider/ProviderBookingsPage'));

// Lazy-loaded admin pages (code-split by route)
const AdminDashboard = lazy(() => import('./pages/admin/AdminDashboard'));
const AdminUsersPage = lazy(() => import('./pages/admin/AdminUsersPage'));
const AdminProvidersPage = lazy(() => import('./pages/admin/AdminProvidersPage'));
const AdminServicesPage = lazy(() => import('./pages/admin/AdminServicesPage'));
const AdminBookingsPage = lazy(() => import('./pages/admin/AdminBookingsPage'));

function App() {
  return (
    <Suspense fallback={null}>
      <Routes>
        {/* Public routes */}
        <Route element={<PublicLayout />}>
          <Route path="/" element={<HomePage />} />
          <Route path="/services" element={<ServicesPage />} />
          <Route path="/services/:id" element={<ServiceDetailPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route path="/register" element={<RegisterPage />} />
          <Route path="/forgot-password" element={<ForgotPasswordPage />} />
          <Route path="/reset-password" element={<ResetPasswordPage />} />
        </Route>

        {/* Customer routes */}
        <Route element={<AuthenticatedLayout allowedRoles={['Customer']} />}>
          <Route path="/dashboard" element={<CustomerDashboard />} />
          <Route path="/bookings" element={<MyBookingsPage />} />
          {/* <Route path="/bookings/create/:serviceId" element={<CreateBookingPage />} /> */} {/* TODO: Create this file */}
          <Route path="/bookings/:id" element={<BookingDetailPage />} />
          <Route path="/profile" element={<CustomerProfilePage />} />
        </Route>

        {/* Provider routes */}
        <Route element={<AuthenticatedLayout allowedRoles={['Provider']} />}>
          <Route path="/provider/dashboard" element={<ProviderDashboard />} />
          <Route path="/provider/services" element={<MyServicesPage />} />
          <Route path="/provider/services/create" element={<CreateEditServicePage />} />
          <Route path="/provider/services/edit/:id" element={<CreateEditServicePage />} />
          <Route path="/provider/availability" element={<AvailabilityPage />} />
          <Route path="/provider/bookings" element={<ProviderBookingsPage />} />
          <Route path="/provider/profile" element={<CustomerProfilePage />} />
        </Route>

        {/* Admin routes */}
        <Route element={<AdminLayout />}>
          <Route path="/admin" element={<AdminDashboard />} />
          <Route path="/admin/users" element={<AdminUsersPage />} />
          <Route path="/admin/providers" element={<AdminProvidersPage />} />
          <Route path="/admin/services" element={<AdminServicesPage />} />
          <Route path="/admin/bookings" element={<AdminBookingsPage />} />
        </Route>

        {/* Fallback */}
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </Suspense>
  );
}

export default App;