import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { formatDate, formatTime, formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';

const ProviderDashboard = () => {
  const { user } = useAuth();
  const { data, loading, error } = useApi(
    () => bookingService.getUpcomingByProvider(user?.id),
    [user?.id]
  );

  const todayBookings = data?.filter(b => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const bookingDate = new Date(b.bookingDate);
    bookingDate.setHours(0, 0, 0, 0);
    return bookingDate.getTime() === today.getTime() && 
           (b.status === 'Pending' || b.status === 'Confirmed');
  }) || [];

  const upcomingBookings = data?.filter(b => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    const bookingDate = new Date(b.bookingDate);
    bookingDate.setHours(0, 0, 0, 0);
    return bookingDate > today && 
           (b.status === 'Pending' || b.status === 'Confirmed');
  }) || [];

  const pendingRequests = data?.filter(b => b.status === 'Pending') || [];

  const stats = {
    today: todayBookings.length,
    upcoming: upcomingBookings.length,
    pending: pendingRequests.length,
    completed: data?.filter(b => b.status === 'Completed').length || 0,
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Welcome back, {user?.firstName}!</h1>
        <p className="page-subtitle">Here's an overview of your appointments</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6 mb-8">
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-blue-600">{stats.today}</p>
            <p className="text-gray-600 mt-1">Today's Appointments</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-primary-600">{stats.upcoming}</p>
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
            ) : todayBookings.length > 0 ? (
              <div className="space-y-4">
                {todayBookings.map((booking) => (
                  <div key={booking.id} className="flex items-center justify-between p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
                    <div className="flex items-center gap-4">
                      <div className="w-12 h-12 bg-primary-100 rounded-lg flex items-center justify-center">
                        <svg className="w-6 h-6 text-primary-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
                        </svg>
                      </div>
                      <div>
                        <p className="font-medium text-gray-900">{booking.serviceName}</p>
                        <p className="text-sm text-gray-500">{booking.customerName}</p>
                      </div>
                    </div>
                    <div className="text-right">
                      <Badge variant={booking.status.toLowerCase()}>{booking.status}</Badge>
                      <p className="text-sm text-gray-500 mt-1">
                        {formatTime(booking.startTime)} - {formatTime(booking.endTime)}
                      </p>
                      <p className="font-medium text-primary-600">{formatCurrency(booking.totalPrice)}</p>
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <div className="text-center py-8">
                <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
                </svg>
                <p className="text-gray-500">No appointments today</p>
              </div>
            )}
          </Card.Body>
        </Card>

        <Card>
          <Card.Header>
            <div className="flex items-center justify-between">
              <h2 className="text-xl font-semibold text-gray-900">Pending Requests</h2>
              <span className="text-sm text-gray-500">{pendingRequests.length} pending</span>
            </div>
          </Card.Header>
          <Card.Body>
            {pendingRequests.length > 0 ? (
              <div className="space-y-4">
                {pendingRequests.map((booking) => (
                  <div key={booking.id} className="flex items-center justify-between p-4 bg-yellow-50 rounded-lg border border-yellow-200">
                    <div className="flex items-center gap-4">
                      <div className="w-12 h-12 bg-yellow-100 rounded-lg flex items-center justify-center">
                        <svg className="w-6 h-6 text-yellow-600" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                        </svg>
                      </div>
                      <div>
                        <p className="font-medium text-gray-900">{booking.serviceName}</p>
                        <p className="text-sm text-gray-500">{booking.customerName}</p>
                      </div>
                    </div>
                    <div className="flex items-center gap-3">
                      <span className="text-sm text-gray-500">
                        {formatDate(booking.bookingDate)} at {formatTime(booking.startTime)}
                      </span>
                      <Badge variant="pending">Pending</Badge>
                    </div>
                  </div>
                ))}
              </div>
            ) : (
              <div className="text-center py-8">
                <svg className="mx-auto h-12 w-12 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z" />
                </svg>
                <p className="text-gray-500">No pending requests</p>
              </div>
            )}
          </Card.Body>
        </Card>
      </div>
    </div>
  );
};

export default ProviderDashboard;