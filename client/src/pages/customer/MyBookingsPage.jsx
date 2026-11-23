import { useState } from 'react';
import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { formatDate, formatTime, formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';
import { Link } from 'react-router-dom';

const MyBookingsPage = () => {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState('upcoming');
  const [filters, setFilters] = useState({ status: '', page: 1, pageSize: 10 });

  const { data, loading, error, refetch } = useApi(
    () => bookingService.getAll(filters),
    [filters, user?.id]
  );

  const myBookings = data?.items?.filter(b => b.customerId === user?.id) || [];

  const tabs = [
    { id: 'upcoming', label: 'Upcoming', icon: 'M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 002 2z' },
    { id: 'completed', label: 'Completed', icon: 'M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z' },
    { id: 'cancelled', label: 'Cancelled', icon: 'M6 18L18 6M6 6l12 12' },
  ];

  const renderContent = () => {
    if (loading) {
      return (
        <div className="space-y-4">
          {[...Array(5)].map((_, i) => (
            <div key={i} className="animate-pulse p-4 bg-gray-50 rounded-lg flex items-center justify-between">
              <div className="flex items-center gap-4">
                <div className="h-12 w-12 bg-gray-200 rounded" />
                <div className="space-y-2">
                  <div className="h-4 bg-gray-200 rounded w-3/4" />
                  <div className="h-4 bg-gray-200 rounded w-1/2" />
                </div>
              </div>
              <div className="h-6 bg-gray-200 rounded w-24" />
            </div>
          ))}
        </div>
      );
    }

    return (
      <>
        {myBookings.length === 0 && (
          <div className="text-center py-12">
            <svg className="mx-auto h-16 w-16 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 002 2z" />
            </svg>
            <h3 className="text-lg font-medium text-gray-900 mb-2">No bookings found</h3>
            <p className="text-gray-500 mb-6">Start by browsing services and booking your first appointment.</p>
            <Link to="/services">
              <button className="btn-primary">Browse Services</button>
            </Link>
          </div>
        )}

        <div className="overflow-x-auto">
          <table className="table">
            <thead>
              <tr>
                <th>Service</th>
                <th>Provider</th>
                <th>Date & Time</th>
                <th>Status</th>
                <th>Price</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-200">
              {myBookings
                .filter(b => {
                  if (activeTab === 'upcoming') return b.status === 'Pending' || b.status === 'Confirmed';
                  if (activeTab === 'completed') return b.status === 'Completed';
                  if (activeTab === 'cancelled') return b.status === 'Cancelled' || b.status === 'Rejected';
                  return true;
                })
                .map((booking) => (
                  <tr key={booking.id} className="hover:bg-gray-50">
                    <td className="px-6 py-4">
                      <div>
                        <p className="font-medium text-gray-900">{booking.serviceName}</p>
                        <p className="text-sm text-gray-500">{booking.providerName}</p>
                      </div>
                    </td>
                    <td className="px-6 py-4 text-gray-900">{booking.providerName}</td>
                    <td className="px-6 py-4">
                      <p className="font-medium">{formatDate(booking.bookingDate)}</p>
                      <p className="text-sm text-gray-500">{formatTime(booking.startTime)} - {formatTime(booking.endTime)}</p>
                    </td>
                    <td className="px-6 py-4">
                      <Badge variant={booking.status.toLowerCase()}>{booking.status}</Badge>
                    </td>
                    <td className="px-6 py-4 font-medium text-primary-600">{formatCurrency(booking.totalPrice)}</td>
                    <td className="px-6 py-4">
                      <Link to={`/bookings/${booking.id}`} className="text-primary-600 hover:text-primary-500 text-sm font-medium">
                        View Details
                      </Link>
                    </td>
                  </tr>
                ))}
            </tbody>
          </table>
        </div>
      </>
    );
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">My Bookings</h1>
        <p className="page-subtitle">Manage and view all your appointments</p>
      </div>

      <div className="mb-6 border-b border-gray-200">
        <nav className="flex gap-8" aria-label="Booking tabs">
          {tabs.map((tab) => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id)}
              className={`flex items-center gap-2 py-4 px-1 border-b-2 font-medium text-sm transition-colors ${
                activeTab === tab.id
                  ? 'border-primary-500 text-primary-600'
                  : 'border-transparent text-gray-500 hover:text-gray-700'
              }`}
            >
              <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d={tab.icon} />
              </svg>
              {tab.label}
            </button>
          ))}
        </nav>
      </div>

      {error && <Alert variant="danger">{error}</Alert>}

      <Card>
        <Card.Body>
          {renderContent()}
        </Card.Body>
      </Card>
    </div>
  );
};

export default MyBookingsPage;