import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { formatDate, formatTime, formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';
import { Link } from 'react-router-dom';

const CustomerDashboard = () => {
  const { user } = useAuth();
  const { data, loading, error } = useApi(
    () => bookingService.getUpcomingByCustomer(user?.id),
    [user?.id]
  );

  const upcomingBookings = data?.filter(b => 
    b.status === 'Pending' || b.status === 'Confirmed'
  ) || [];

  const pastBookings = data?.filter(b => 
    b.status === 'Completed' || b.status === 'Cancelled' || b.status === 'Rejected'
  ) || [];

  const stats = {
    upcoming: upcomingBookings.length,
    completed: data?.filter(b => b.status === 'Completed').length || 0,
    cancelled: data?.filter(b => b.status === 'Cancelled' || b.status === 'Rejected').length || 0,
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Welcome back, {user?.firstName}!</h1>
        <p className="page-subtitle">Here's an overview of your appointments</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-primary-600">{stats.upcoming}</p>
            <p className="text-gray-600 mt-1">Upcoming Appointments</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-green-600">{stats.completed}</p>
            <p className="text-gray-600 mt-1">Completed</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-gray-600">{stats.cancelled}</p>
            <p className="text-gray-600 mt-1">Cancelled</p>
          </Card.Body>
        </Card>
      </div>

      <Card>
        <Card.Header>
          <h2 className="text-xl font-semibold text-gray-900">Upcoming Appointments</h2>
        </Card.Header>
        <Card.Body>
          {loading ? (
            <div className="space-y-4">
              {[...Array(3)].map((_, i) => (
                <div key={i} className="animate-pulse flex items-center gap-4 p-4 bg-gray-50 rounded-lg">
                  <div className="h-12 w-12 bg-gray-200 rounded" />
                  <div className="flex-1 space-y-2">
                    <div className="h-4 bg-gray-200 rounded w-3/4" />
                    <div className="h-4 bg-gray-200 rounded w-1/2" />
                  </div>
                </div>
              ))}
            </div>
          ) : upcomingBookings.length > 0 ? (
            <div className="space-y-4">
              {upcomingBookings.map((booking) => (
                <Link key={booking.id} to={`/bookings/${booking.id}`} className="block">
                  <div className="flex items-center justify-between p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
                    <div className="flex items-center gap-4">
                      <div className="w-12 h-12 bg-primary-100 rounded-lg flex items-center justify-center">
                        <svg className="w-6 h-6 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
                        </svg>
                      </div>
                      <div>
                        <p className="font-medium text-gray-900">{booking.serviceName}</p>
                        <p className="text-sm text-gray-500">{booking.providerName}</p>
                      </div>
                    </div>
                    <div className="text-right">
                      <Badge variant={booking.status.toLowerCase()}>{booking.status}</Badge>
                      <p className="text-sm text-gray-500 mt-1">
                        {formatDate(booking.bookingDate)} at {formatTime(booking.startTime)}
                      </p>
                      <p className="font-medium text-primary-600">{formatCurrency(booking.totalPrice)}</p>
                    </div>
                  </div>
                </Link>
              ))}
            </div>
          ) : (
            <div className="text-center py-8">
              <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
              </svg>
              <p className="text-gray-500">No upcoming appointments</p>
              <Link to="/services" className="mt-4 inline-block">
                <button className="btn-primary">Browse Services</button>
              </Link>
            </div>
          )}
        </Card.Body>
      </Card>

      <Card>
        <Card.Header>
          <div className="flex items-center justify-between">
            <h2 className="text-xl font-semibold text-gray-900">Recent History</h2>
            <Link to="/bookings" className="text-sm text-primary-600 hover:text-primary-500">View all</Link>
          </div>
        </Card.Header>
        <Card.Body>
          {pastBookings.length > 0 ? (
            <div className="space-y-4">
              {pastBookings.slice(0, 5).map((booking) => (
                <Link key={booking.id} to={`/bookings/${booking.id}`} className="block">
                  <div className="flex items-center justify-between p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
                    <div className="flex items-center gap-4">
                      <div className="w-12 h-12 bg-gray-100 rounded-lg flex items-center justify-center">
                        <svg className="w-6 h-6 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
                        </svg>
                      </div>
                      <div>
                        <p className="font-medium text-gray-900">{booking.serviceName}</p>
                        <p className="text-sm text-gray-500">{booking.providerName}</p>
                      </div>
                    </div>
                    <div className="text-right">
                      <Badge variant={booking.status.toLowerCase()}>{booking.status}</Badge>
                      <p className="text-sm text-gray-500 mt-1">
                        {formatDate(booking.bookingDate)} at {formatTime(booking.startTime)}
                      </p>
                    </div>
                  </div>
                </Link>
              ))}
            </div>
          ) : (
            <div className="text-center py-8">
              <p className="text-gray-500">No past appointments</p>
            </div>
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default CustomerDashboard;