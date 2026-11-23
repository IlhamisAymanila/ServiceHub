import { useState } from 'react';
import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import { formatDate, formatTime, formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';

const ProviderBookingsPage = () => {
  const { user } = useAuth();
  const [activeTab, setActiveTab] = useState('pending');
  const [filters, setFilters] = useState({ status: '', page: 1, pageSize: 10 });

  const { data, loading, error, refetch } = useApi(
    () => bookingService.getAll(filters),
    [filters, user?.id]
  );

  const myBookings = data?.items?.filter(b => b.providerId === user?.id) || [];

  const { execute: confirmBooking } = useMutation(bookingService.confirm);
  const { execute: rejectBooking } = useMutation(bookingService.reject);
  const { execute: cancelBooking } = useMutation(bookingService.cancel);
  const { execute: completeBooking } = useMutation(bookingService.complete);

  const handleConfirm = async (id) => {
    try {
      await confirmBooking(id);
      toast.success('Booking confirmed');
      refetch();
    } catch (err) { /* handled */ }
  };

  const handleReject = async (id) => {
    const reason = window.prompt('Reason for rejection (optional):');
    if (reason === null) return;
    try {
      await rejectBooking(id, reason);
      toast.success('Booking rejected');
      refetch();
    } catch (err) { /* handled */ }
  };

  const handleCancel = async (id) => {
    const reason = window.prompt('Reason for cancellation (optional):');
    if (reason === null) return;
    try {
      await cancelBooking(id, reason);
      toast.success('Booking cancelled');
      refetch();
    } catch (err) { /* handled */ }
  };

  const handleComplete = async (id) => {
    try {
      await completeBooking(id);
      toast.success('Booking marked as completed');
      refetch();
    } catch (err) { /* handled */ }
  };

  const tabs = [
    { id: 'pending', label: 'Pending' },
    { id: 'confirmed', label: 'Confirmed' },
    { id: 'completed', label: 'Completed' },
    { id: 'cancelled', label: 'Cancelled' },
  ];

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Bookings</h1>
        <p className="page-subtitle">Manage your appointments</p>
      </div>

      <div className="mb-6 border-b border-gray-200">
        <nav className="flex gap-8" aria-label="Booking tabs">
          {tabs.map((tab) => (
            <button
              key={tab.id}
              onClick={() => setActiveTab(tab.id)}
              className={`py-4 px-1 border-b-2 font-medium text-sm transition-colors ${activeTab === tab.id ? 'border-primary-500 text-primary-600' : 'border-transparent text-gray-500 hover:text-gray-700'}`}
            >
              {tab.label}
            </button>
          ))}
        </nav>
      </div>

      {error && <Alert variant="danger">{error}</Alert>}

      <Card>
        <Card.Body>
          {loading ? (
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
          ) : (
            <>
              {myBookings.length === 0 && (
                <div className="text-center py-12">
                  <svg className="mx-auto h-16 w-16 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 002 2z" />
                  </svg>
                  <h3 className="text-lg font-medium text-gray-900 mb-2">No bookings found</h3>
                  <p className="text-gray-500 mb-6">No bookings match the current filter.</p>
                </div>
              )}

              <div className="overflow-x-auto">
                <table className="table">
                  <thead>
                    <tr>
                      <th>Customer</th>
                      <th>Service</th>
                      <th>Date & Time</th>
                      <th>Status</th>
                      <th>Price</th>
                      <th>Actions</th>
                    </tr>
                  </thead>
                  <tbody className="divide-y divide-gray-200">
                    {myBookings
                      .filter(b => {
                        if (activeTab === 'pending') return b.status === 'Pending';
                        if (activeTab === 'confirmed') return b.status === 'Confirmed';
                        if (activeTab === 'completed') return b.status === 'Completed';
                        if (activeTab === 'cancelled') return b.status === 'Cancelled' || b.status === 'Rejected';
                        return true;
                      })
                      .map((booking) => (
                        <tr key={booking.id} className="hover:bg-gray-50">
                          <td className="px-6 py-4">
                            <p className="font-medium text-gray-900">{booking.customerName}</p>
                          </td>
                          <td className="px-6 py-4">
                            <p className="font-medium text-gray-900">{booking.serviceName}</p>
                          </td>
                          <td className="px-6 py-4">
                            <p className="font-medium">{formatDate(booking.bookingDate)}</p>
                            <p className="text-sm text-gray-500">{formatTime(booking.startTime)} - {formatTime(booking.endTime)}</p>
                          </td>
                          <td className="px-6 py-4">
                            <Badge variant={booking.status.toLowerCase()}>{booking.status}</Badge>
                          </td>
                          <td className="px-6 py-4 font-medium text-primary-600">{formatCurrency(booking.totalPrice)}</td>
                          <td className="px-6 py-4">
                            <div className="flex items-center gap-2">
                              {booking.status === 'Pending' && (
                                <>
                                  <Button size="sm" variant="primary" onClick={() => handleConfirm(booking.id)}>Confirm</Button>
                                  <Button size="sm" variant="danger" onClick={() => handleReject(booking.id)}>Reject</Button>
                                </>
                              )}
                              {(booking.status === 'Pending' || booking.status === 'Confirmed') && (
                                <Button size="sm" variant="secondary" onClick={() => handleCancel(booking.id)}>Cancel</Button>
                              )}
                              {booking.status === 'Confirmed' && (
                                <Button size="sm" variant="primary" onClick={() => handleComplete(booking.id)}>Complete</Button>
                              )}
                            </div>
                          </td>
                        </tr>
                      ))}
                  </tbody>
                </table>
              </div>
            </>
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default ProviderBookingsPage;