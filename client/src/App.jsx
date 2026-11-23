import { Routes, Route, Navigate } from 'react-router-dom';
import { useAuth } from './context/AuthContext';
import PublicLayout from './layouts/PublicLayout';
import AuthenticatedLayout from './layouts/AuthenticatedLayout';
import AdminLayout from './layouts/AdminLayout';

// Public pages
import HomePage from './pages/HomePage';
import ServicesPage from './pages/ServicesPage';
import ServiceDetailPage from './pages/ServiceDetailPage';
import LoginPage from './pages/LoginPage';
import RegisterPage from './pages/RegisterPage';

// Customer pages
import CustomerDashboard from './pages/customer/CustomerDashboard';
import MyBookingsPage from './pages/customer/MyBookingsPage';
// import CreateBookingPage from './pages/customer/CreateBookingPage'; // TODO: Create this file
import BookingDetailPage from './pages/customer/BookingDetailPage';
import CustomerProfilePage from './pages/customer/CustomerProfilePage';

// Provider pages
import ProviderDashboard from './pages/provider/ProviderDashboard';
import MyServicesPage from './pages/provider/MyServicesPage';
import CreateEditServicePage from './pages/provider/CreateEditServicePage';
import AvailabilityPage from './pages/provider/AvailabilityPage';
import ProviderBookingsPage from './pages/provider/ProviderBookingsPage';

// Admin pages
import AdminDashboard from './pages/admin/AdminDashboard';
import AdminUsersPage from './pages/admin/AdminUsersPage';
import AdminProvidersPage from './pages/admin/AdminProvidersPage';
import AdminServicesPage from './pages/admin/AdminServicesPage';
import AdminBookingsPage from './pages/admin/AdminBookingsPage';

const ProtectedRoute = ({ children, allowedRoles }) => {
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-4 border-primary-600 border-t-transparent" />
      </div>
    );
  }

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && !allowedRoles.includes(user.role)) {
    return <Navigate to="/dashboard" replace />;
  }

  return children;
};

function App() {
  return (
    <Routes>
      {/* Public routes */}
      <Route element={<PublicLayout />}>
        <Route path="/" element={<HomePage />} />
        <Route path="/services" element={<ServicesPage />} />
        <Route path="/services/:id" element={<ServiceDetailPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />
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
        <Route path="/dashboard" element={<ProviderDashboard />} />
        <Route path="/services" element={<MyServicesPage />} />
        <Route path="/services/create" element={<CreateEditServicePage />} />
        <Route path="/services/edit/:id" element={<CreateEditServicePage />} />
        <Route path="/availability" element={<AvailabilityPage />} />
        <Route path="/bookings" element={<ProviderBookingsPage />} />
        <Route path="/profile" element={<CustomerProfilePage />} />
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
  );
}

export default App;