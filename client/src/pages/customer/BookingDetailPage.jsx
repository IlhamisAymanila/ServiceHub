import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import { formatDate, formatTime, formatCurrency } from '@/utils/formatters';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Card from '@/components/ui/Card';
import Badge from '@/components/ui/Badge';
import Alert from '@/components/ui/Alert';
import { Link, useParams, useNavigate } from 'react-router-dom';

const BookingDetailPage = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const { user } = useAuth();

  const { data: booking, loading, error } = useApi(
    () => bookingService.getById(id),
    [id]
  );

  const { execute: cancelBooking, loading: cancelLoading } = useMutation(bookingService.cancel);

  const handleCancel = async () => {
    const reason = window.prompt('Please enter a reason for cancellation (optional):');
    if (reason === null) return; // User cancelled the prompt

    try {
      await cancelBooking(id, reason);
      toast.success('Booking cancelled successfully');
      navigate('/bookings');
    } catch (err) {
      // Error handled by useMutation
    }
  };

  if (loading) {
    return (
      <div className="page-container">
        <div className="animate-pulse space-y-8 max-w-2xl mx-auto">
          <div className="h-8 bg-gray-200 rounded w-1/4" />
          <div className="h-64 bg-gray-200 rounded-xl" />
          <div className="space-y-4">
            <div className="h-4 bg-gray-200 rounded" />
            <div className="h-4 bg-gray-200 rounded" />
            <div className="h-4 bg-gray-200 rounded" />
          </div>
        </div>
      </div>
    );
  }

  if (error || !booking) {
    return (
      <div className="page-container text-center py-16">
        <h1 className="text-2xl font-bold text-gray-900 mb-2">Booking not found</h1>
        <Link to="/bookings">
          <Button variant="primary">Back to Bookings</Button>
        </Link>
      </div>
    );
  }

  const isUpcoming = booking.status === 'Pending' || booking.status === 'Confirmed';
  const isPast = booking.status === 'Completed' || booking.status === 'Cancelled' || booking.status === 'Rejected';
  const canCancel = booking.status === 'Pending' || booking.status === 'Confirmed';

  return (
    <div className="page-container max-w-2xl mx-auto">
      <div className="mb-8">
        <Link to="/bookings" className="text-primary-600 hover:text-primary-700 text-sm font-medium flex items-center">
          <svg className="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
          </svg>
          Back to Bookings
        </Link>
      </div>

      <Card>
        <Card.Header>
          <div className="flex items-start justify-between">
            <div>
              <Badge variant={booking.status.toLowerCase()} className="mb-2">{booking.status}</Badge>
              <h1 className="text-2xl font-bold text-gray-900">{booking.serviceName}</h1>
              <p className="text-gray-600 mt-1">with {booking.providerName}</p>
            </div>
            <div className="text-right">
              <p className="text-2xl font-bold text-primary-600">{formatCurrency(booking.totalPrice)}</p>
              <p className="text-gray-500">total</p>
            </div>
          </div>
        </Card.Header>
        <Card.Body>
          <div className="grid grid-cols-1 md:grid-cols-2 gap-6 mb-8">
            <div className="p-4 bg-gray-50 rounded-xl">
              <h3 className="font-semibold text-gray-900 mb-2">Date & Time</h3>
              <p className="text-gray-600">{formatDate(booking.bookingDate)}</p>
              <p className="text-gray-600">{formatTime(booking.startTime)} - {formatTime(booking.endTime)}</p>
            </div>
            <div className="p-4 bg-gray-50 rounded-xl">
              <h3 className="font-semibold text-gray-900 mb-2">Booking Details</h3>
              <p className="text-gray-600">Provider: {booking.providerName}</p>
              <p className="text-gray-600">Service: {booking.serviceName}</p>
              <p className="text-gray-600">Booked on: {formatDate(booking.createdAt)}</p>
            </div>
          </div>

          <div>
          {(booking.customerNotes || booking.providerNotes) && (
            <div className="space-y-4 mb-8">
              {booking.customerNotes && (
                <div className="p-4 bg-blue-50 rounded-xl">
                  <h4 className="font-semibold text-blue-900 mb-1">Your Notes</h4>
                  <p className="text-blue-700">{booking.customerNotes}</p>
                </div>
              )}
              {booking.providerNotes && (
                <div className="p-4 bg-green-50 rounded-xl">
                  <h4 className="font-semibold text-green-900 mb-1">Provider Notes</h4>
                  <p className="text-green-700">{booking.providerNotes}</p>
                </div>
              )}
            </div>
            )}
          </div>

          {canCancel && (
            <div className="pt-6 border-t border-gray-200">
              <Button
                variant="danger"
                onClick={handleCancel}
                loading={cancelLoading}
                className="w-full md:w-auto"
              >
                Cancel Booking
              </Button>
            </div>
          )}

          {isPast && (
            <div className="pt-6 border-t border-gray-200 text-center text-gray-500">
              <p>This booking is {booking.status.toLowerCase()}. No further actions available.</p>
            </div>
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default BookingDetailPage;