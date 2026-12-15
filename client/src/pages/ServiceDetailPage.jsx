import { useState, useEffect } from 'react';
import { useParams, Link } from 'react-router-dom';
import { CalendarDaysIcon, ClockIcon, MapPinIcon, StarIcon, BuildingOfficeIcon } from '@heroicons/react/24/outline';
import { useApi } from '@/hooks/useApi';
import { serviceService, availabilityService, bookingService } from '@/services/authService';
import { formatCurrency, formatDate, formatTime } from '@/utils/formatters';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Card from '@/components/ui/Card';
import Badge from '@/components/ui/Badge';
import Alert from '@/components/ui/Alert';
import Modal from '@/components/ui/Modal';

const ServiceDetailPage = () => {
  const { id } = useParams();
  const { user } = useAuth();
  const [selectedDate, setSelectedDate] = useState(null);
  const [availableSlots, setAvailableSlots] = useState([]);
  const [showBookingModal, setShowBookingModal] = useState(false);
  const [selectedSlot, setSelectedSlot] = useState(null);
  const [customerNotes, setCustomerNotes] = useState('');

  const { data: service, loading: serviceLoading, error: serviceError } = useApi(
    () => serviceService.getById(id),
    [id]
  );

  const { data: slotsData, loading: slotsLoading } = useApi(
    () => availabilityService.getSlots(id, selectedDate),
    [id, selectedDate]
  );

  const { execute: createBooking, loading: bookingLoading } = useMutation(bookingService.create);

  useEffect(() => {
    if (selectedDate && slotsData?.slots) {
      const available = slotsData.slots
        .filter(slot => slot.isAvailable)
        .map(slot => ({
          value: slot.startTime,
          label: formatTime(slot.startTime),
        }));
      setAvailableSlots(available);
    } else {
      setAvailableSlots([]);
    }
  }, [selectedDate, slotsData]);

  const handleBookSlot = async (slotTime) => {
    if (!user) {
      toast.error('Please log in to book');
      return;
    }

    try {
      await createBooking({
        serviceId: id,
        bookingDate: selectedDate,
        startTime: slotTime,
        customerNotes,
      });
      toast.success('Booking created successfully!');
      setShowBookingModal(false);
      setCustomerNotes('');
    } catch (err) {
      // Error handled by useMutation
    }
  };

  if (serviceLoading) {
    return (
      <div className="page-container">
        <div className="animate-pulse space-y-8">
          <div className="h-64 bg-gray-200 rounded-xl" />
          <div className="h-8 bg-gray-200 rounded w-1/4" />
          <div className="h-4 bg-gray-200 rounded w-1/2" />
          <div className="h-4 bg-gray-200 rounded w-1/3" />
        </div>
      </div>
    );
  }

  if (serviceError || !service) {
    return (
      <div className="page-container text-center py-16">
        <h1 className="text-2xl font-bold text-gray-900 mb-2">Service not found</h1>
        <p className="text-gray-600 mb-6">The service you're looking for doesn't exist or has been removed.</p>
        <Link to="/services">
          <Button variant="primary">Browse Services</Button>
        </Link>
      </div>
    );
  }
  
  return (
    <div className="page-container">
      <div className="mb-8">
        <Link to="/services" className="text-primary-600 hover:text-primary-700 text-sm font-medium flex items-center">
          <svg className="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
          </svg>
          Back to Services
        </Link>
      </div>

      <div className="grid lg:grid-cols-3 gap-8">
        <div className="lg:col-span-2 space-y-8">
          <Card>
            <Card.Body className="p-0">
              {service.imageUrl && (
                <img src={service.imageUrl} alt={service.name} className="w-full h-64 object-cover rounded-t-xl" />
              )}
              <div className="p-6">
                <div className="flex items-start justify-between mb-4">
                  <div>
                    <Badge variant="primary" className="mb-2">{service.category}</Badge>
                    <h1 className="text-3xl font-bold text-gray-900">{service.name}</h1>
                  </div>
                  <div className="text-right">
                    <p className="text-3xl font-bold text-primary-600">{formatCurrency(service.price)}</p>
                    <p className="text-gray-500">per session</p>
                  </div>
                </div>
                <p className="text-gray-600 mb-6">{service.description}</p>
                <div className="flex flex-wrap items-center gap-4 text-sm text-gray-600">
                  <div className="flex items-center gap-2">
                    <ClockIcon className="h-5 w-5" />
                    <span>{service.durationMinutes} minutes</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <MapPinIcon className="h-5 w-5" />
                    <span>{service.city}, {service.address}</span>
                  </div>
                  <div className="flex items-center gap-2">
                    <StarIcon className="h-5 w-5 text-yellow-500 fill-current" />
                    <span>{service.averageRating?.toFixed(1) || 'N/A'} ({service.reviewCount || 0} reviews)</span>
                  </div>
                </div>
              </div>
            </Card.Body>
          </Card>

          <div className="space-y-6">
            <Card>
              <Card.Body className="p-6">
                <h3 className="font-semibold text-gray-900 mb-4">Quick Actions</h3>
                {user?.role === 'Customer' && (
                  <Button
                    className="w-full mb-3"
                    onClick={() => selectedDate ? setShowBookingModal(true) : toast.error('Please select a date first')}
                    disabled={!selectedDate || availableSlots.length === 0}
                  >
                    Book Now
                  </Button>
                )}
                <Link to="/services">
                  <Button variant="outline" className="w-full">Browse More Services</Button>
                </Link>
              </Card.Body>
            </Card>

            <Card>
              <Card.Body className="p-6">
                <h3 className="font-semibold text-gray-900 mb-4">Service Details</h3>
                <dl className="space-y-3 text-sm">
                  <div className="flex justify-between">
                    <dt className="text-gray-500">Category</dt>
                    <dd className="font-medium text-gray-900">{service.category}</dd>
                  </div>
                  <div className="flex justify-between">
                    <dt className="text-gray-500">Duration</dt>
                    <dd className="font-medium text-gray-900">{service.durationMinutes} minutes</dd>
                  </div>
                  <div className="flex justify-between">
                    <dt className="text-gray-500">Price</dt>
                    <dd className="font-medium text-primary-600">{formatCurrency(service.price)}</dd>
                  </div>
                  <div className="flex justify-between">
                    <dt className="text-gray-500">Provider</dt>
                    <dd className="font-medium text-gray-900">{service.providerName}</dd>
                  </div>
                </dl>
              </Card.Body>
            </Card>
          </div>
        </div>

        <div className="space-y-6">
          <Card>
            <Card.Body className="p-6">
              <div className="flex items-center gap-4">
                {service.providerImageUrl ? (
                  <img src={service.providerImageUrl} alt={service.providerName} className="w-16 h-16 rounded-full object-cover" />
                ) : (
                  <div className="w-16 h-16 rounded-full bg-primary-100 flex items-center justify-center">
                    <BuildingOfficeIcon className="h-8 w-8 text-primary-600" />
                  </div>
                )}
                <div>
                  <h3 className="font-semibold text-gray-900">{service.providerName}</h3>
                  <p className="text-sm text-gray-500">Service Provider</p>
                </div>
              </div>
              <div className="mt-4 pt-4 border-t border-gray-200">
                <p className="text-sm text-gray-600">{service.providerDescription || 'No description available.'}</p>
              </div>
              {user?.role === 'Provider' && user?.id === service.providerId && (
                <Link to={'/provider/services/edit/' + service.id} className="mt-4 block text-center">
                  <Button variant="outline">Edit Service</Button>
                </Link>
              )}
            </Card.Body>
          </Card>

          <Card>
            <Card.Header>
              <h2 className="text-xl font-semibold text-gray-900">Select Date & Time</h2>
            </Card.Header>
            <Card.Body className="p-6">
              <div>
                <label className="label">Select Date</label>
                <Input
                  type="date"
                  value={selectedDate ? new Date(selectedDate).toISOString().split('T')[0] : ''}
                  onChange={(e) => setSelectedDate(e.target.value ? new Date(e.target.value) : null)}
                  min={new Date().toISOString().split('T')[0]}
                  disabled={slotsLoading}
                />
              </div>

              {selectedDate && (
                <div className="mt-6">
                  <label className="label">Available Time Slots</label>
                  {slotsLoading ? (
                    <div className="flex gap-2 flex-wrap">
                      {[...Array(8)].map((_, i) => (
                        <Button key={i} variant="secondary" disabled className="opacity-50">
                          <span className="animate-pulse">--:--</span>
                        </Button>
                      ))}
                    </div>
                  ) : availableSlots.length > 0 ? (
                    <div className="flex flex-wrap gap-2">
                      {availableSlots.map((slot) => (
                        <Button
                          key={slot.value}
                          variant={selectedSlot === slot.value ? 'primary' : 'outline'}
                          onClick={() => setSelectedSlot(slot.value)}
                        >
                          {slot.label}
                        </Button>
                      ))}
                    </div>
                  ) : (
                    <Alert variant="warning">No available slots for this date. Please select another date.</Alert>
                  )}
                </div>
              )}
            </Card.Body>
          </Card>
        </div>
      </div>

      <Modal
        isOpen={showBookingModal}
        onClose={() => setShowBookingModal(false)}
        title="Confirm Booking"
        size="md"
      >
        <div className="space-y-4">
          <div className="p-4 bg-gray-50 rounded-xl">
            <p className="font-medium">{service.name}</p>
            <p className="text-sm text-gray-600">
              {formatDate(selectedDate)} at {formatTime(selectedSlot)}
            </p>
            <p className="text-sm text-gray-600">
              Duration: {service.durationMinutes} min • {formatCurrency(service.price)}
            </p>
          </div>

          <div>
            <label className="label">Notes (Optional)</label>
            <textarea
              value={customerNotes}
              onChange={(e) => setCustomerNotes(e.target.value)}
              rows={3}
              className="input"
              placeholder="Any special requests or information for the provider..."
            />
          </div>

          <div className="flex justify-end gap-3 pt-4">
            <Button variant="secondary" onClick={() => setShowBookingModal(false)}>
              Cancel
            </Button>
            <Button
              onClick={() => handleBookSlot(selectedSlot)}
              loading={bookingLoading}
            >
              Confirm Booking
            </Button>
          </div>
        </div>
      </Modal>
    </div>
  );
};

export default ServiceDetailPage;