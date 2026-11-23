import { useState, useEffect } from 'react';
import { useApi } from '@/hooks/useApi';
import { availabilityService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import { formatTime, formatDate } from '@/utils/formatters';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Select from '@/components/ui/Select';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';
import Badge from '@/components/ui/Badge';
import Modal from '@/components/ui/Modal';

const DAYS_OF_WEEK = [
  { value: 0, label: 'Sunday' },
  { value: 1, label: 'Monday' },
  { value: 2, label: 'Tuesday' },
  { value: 3, label: 'Wednesday' },
  { value: 4, label: 'Thursday' },
  { value: 5, label: 'Friday' },
  { value: 6, label: 'Saturday' },
];

const generateTimeSlots = () => {
  const slots = [];
  for (let hour = 0; hour < 24; hour++) {
    for (let minute = 0; minute < 60; minute += 30) {
      const time = `${hour.toString().padStart(2, '0')}:${minute.toString().padStart(2, '0')}`;
      slots.push(time);
    }
  }
  return slots;
};

const TIME_SLOTS = generateTimeSlots();

const AvailabilityPage = () => {
  const { user } = useAuth();
  const [availabilities, setAvailabilities] = useState([]);
  const [loading, setLoading] = useState(false);
  const [showModal, setShowModal] = useState(false);
  const [editingAvailability, setEditingAvailability] = useState(null);
  const [formData, setFormData] = useState({
    dayOfWeek: 1,
    startTime: '09:00',
    endTime: '17:00',
    isRecurring: true,
    specificDate: '',
  });

  const { data: fetchedAvailabilities, loading: fetchLoading, refetch } = useApi(
    () => availabilityService.getByProvider(user?.id),
    [user?.id]
  );

  useEffect(() => {
    if (fetchedAvailabilities) {
      setAvailabilities(fetchedAvailabilities);
    }
  }, [fetchedAvailabilities]);

  const { execute: createAvailability, loading: createLoading } = useMutation(availabilityService.create);
  const { execute: updateAvailability, loading: updateLoading } = useMutation(availabilityService.update);
  const { execute: deleteAvailability, loading: deleteLoading } = useMutation(availabilityService.delete);

  const handleInputChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const openCreateModal = () => {
    setEditingAvailability(null);
    setFormData({
      dayOfWeek: 1,
      startTime: '09:00',
      endTime: '17:00',
      isRecurring: true,
      specificDate: '',
    });
    setShowModal(true);
  };

  const openEditModal = (availability) => {
    setEditingAvailability(availability);
    setFormData({
      dayOfWeek: availability.dayOfWeek,
      startTime: availability.startTime?.slice(0, 5) || '09:00',
      endTime: availability.endTime?.slice(0, 5) || '17:00',
      isRecurring: availability.isRecurring,
      specificDate: availability.specificDate ? new Date(availability.specificDate).toISOString().split('T')[0] : '',
    });
    setShowModal(true);
  };

  const closeModal = () => {
    setShowModal(false);
    setEditingAvailability(null);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    const isEditing = !!editingAvailability;

    try {
      const payload = {
        providerId: user?.id,
        dayOfWeek: parseInt(formData.dayOfWeek, 10),
        startTime: formData.startTime,
        endTime: formData.endTime,
        isRecurring: formData.isRecurring,
        specificDate: formData.isRecurring ? null : formData.specificDate,
      };

      if (isEditing) {
        await updateAvailability({ ...payload, id: editingAvailability.id });
        toast.success('Availability updated successfully');
      } else {
        await createAvailability(payload);
        toast.success('Availability created successfully');
      }
      closeModal();
      refetch();
    } catch (err) {
      // Error handled by useMutation
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this availability?')) return;
    try {
      await deleteAvailability(id);
      toast.success('Availability deleted');
      refetch();
    } catch (err) {
      // Error handled by useMutation
    }
  };

  const getDayLabel = (day) => {
    const found = DAYS_OF_WEEK.find(d => d.value === day);
    return found ? found.label : 'Unknown';
  };

  if (fetchLoading) {
    return (
      <div className="page-container">
        <div className="animate-pulse space-y-6">
          <div className="h-8 bg-gray-200 rounded w-1/4" />
          <div className="space-y-4">
            {[...Array(3)].map((_, i) => (
              <Card key={i}>
                <Card.Body className="p-6">
                  <div className="h-4 bg-gray-200 rounded w-1/3 mb-4" />
                  <div className="space-y-2">
                    <div className="h-4 bg-gray-200 rounded" />
                    <div className="h-4 bg-gray-200 rounded" />
                  </div>
                </Card.Body>
              </Card>
            ))}
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="page-container">
        <div className="page-header flex items-center justify-between">
          <div>
            <h1 className="page-title">Availability</h1>
            <p className="page-subtitle">Manage your weekly schedule</p>
          </div>
          <Button onClick={openCreateModal}>Add Availability</Button>
        </div>

        {availabilities.length === 0 && !fetchLoading && (
          <Card>
            <Card.Body className="p-12 text-center">
              <svg className="mx-auto h-16 w-16 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2-2v12a2 2 0 002 2z" />
              </svg>
              <h3 className="text-lg font-medium text-gray-900 mb-2">No availability set</h3>
              <p className="text-gray-500 mb-6">Add your first availability slot to start accepting bookings.</p>
              <Button onClick={openCreateModal}>Add Availability</Button>
            </Card.Body>
          </Card>
        )}

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {availabilities.map((availability) => (
            <Card key={availability.id} className="hover:shadow-md transition-shadow">
              <Card.Body className="p-6">
                <div className="flex items-start justify-between mb-4">
                  <div>
                    <Badge variant="primary">{getDayLabel(availability.dayOfWeek)}</Badge>
                    {availability.isRecurring && (
                      <Badge variant="secondary" className="ml-2">Recurring</Badge>
                    )}
                    {!availability.isRecurring && availability.specificDate && (
                      <Badge variant="secondary" className="ml-2">
                        {formatDate(availability.specificDate)}
                      </Badge>
                    )}
                  </div>
                  <div className="flex gap-2">
                    <Button variant="outline" size="sm" onClick={() => openEditModal(availability)}>Edit</Button>
                    <Button variant="danger" size="sm" onClick={() => handleDelete(availability.id)}>Delete</Button>
                  </div>
                </div>
                <div className="flex items-center justify-between text-gray-600">
                  <div className="flex items-center gap-2">
                    <svg className="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    <span>{formatTime(availability.startTime)} - {formatTime(availability.endTime)}</span>
                  </div>
                  <Badge variant={availability.isActive ? 'confirmed' : 'cancelled'}>
                    {availability.isActive ? 'Active' : 'Inactive'}
                  </Badge>
                </div>
              </Card.Body>
            </Card>
          ))}
        </div>

        {/* Create/Edit Modal */}
        <Modal isOpen={showModal} onClose={closeModal} title={editingAvailability ? 'Edit Availability' : 'Add Availability'}>
          <form onSubmit={handleSubmit} className="space-y-4">
            <div>
              <label htmlFor="dayOfWeek" className="block text-sm font-medium text-gray-700 mb-1">
                Day of Week
              </label>
              <Select
                id="dayOfWeek"
                name="dayOfWeek"
                options={DAYS_OF_WEEK}
                value={formData.dayOfWeek}
                onChange={handleInputChange}
                required
              />
            </div>

            <div>
              <label htmlFor="isRecurring" className="flex items-center gap-2">
                <input
                  type="checkbox"
                  id="isRecurring"
                  name="isRecurring"
                  checked={formData.isRecurring}
                  onChange={(e) => setFormData(prev => ({ ...prev, isRecurring: e.target.checked }))}
                  className="h-4 w-4 text-primary-600 border-gray-300 rounded focus:ring-primary-500"
                />
                <span className="text-sm font-medium text-gray-700">Recurring weekly</span>
              </label>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label htmlFor="startTime" className="block text-sm font-medium text-gray-700 mb-1">
                  Start Time
                </label>
                <Select
                  id="startTime"
                  name="startTime"
                  options={TIME_SLOTS.map(t => ({ value: t, label: t }))}
                  value={formData.startTime}
                  onChange={handleInputChange}
                  required
                />
              </div>
              <div>
                <label htmlFor="endTime" className="block text-sm font-medium text-gray-700 mb-1">
                  End Time
                </label>
                <Select
                  id="endTime"
                  name="endTime"
                  options={TIME_SLOTS.map(t => ({ value: t, label: t }))}
                  value={formData.endTime}
                  onChange={handleInputChange}
                  required
                />
              </div>
            </div>

            {!formData.isRecurring && (
              <div>
                <label htmlFor="specificDate" className="block text-sm font-medium text-gray-700 mb-1">
                  Specific Date
                </label>
                <Input
                  id="specificDate"
                  name="specificDate"
                  type="date"
                  value={formData.specificDate}
                  onChange={handleInputChange}
                  required
                  min={new Date().toISOString().split('T')[0]}
                />
              </div>
            )}

            <div className="flex justify-end gap-3 pt-4">
              <Button type="button" variant="secondary" onClick={closeModal}>
                Cancel
              </Button>
              <Button type="submit" loading={createLoading || updateLoading}>
                {editingAvailability ? 'Update' : 'Create'}
              </Button>
            </div>
          </form>
        </Modal>
      </div>
    );
  }

export default AvailabilityPage;