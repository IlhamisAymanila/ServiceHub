import { useState, useEffect } from 'react';
import { Link, useParams, useNavigate } from 'react-router-dom';
import { useApi } from '@/hooks/useApi';
import { serviceService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import { createServiceSchema, updateServiceSchema } from '@/utils/validation';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Select from '@/components/ui/Select';
import Textarea from '@/components/ui/Textarea';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';

const CreateEditServicePage = () => {
  const { id } = useParams();
  const navigate = useNavigate();
  const isEditing = !!id;
  const { user } = useAuth();

  const schema = isEditing ? updateServiceSchema : createServiceSchema;

  const { register, handleSubmit, setValue, formState: { errors, isSubmitting }, watch } = useForm({
    resolver: zodResolver(schema),
    defaultValues: { isActive: true },
  });

  const { data: service, loading: serviceLoading } = useApi(
    () => serviceService.getById(id),
    [id],
    { enabled: isEditing }
  );

  useEffect(() => {
    if (isEditing && service) {
      Object.keys(service).forEach(key => {
        if (key !== 'id' && key !== 'providerId' && key !== 'providerName' && key !== 'createdAt' && key !== 'updatedAt') {
          setValue(key, service[key]);
        }
      });
    }
  }, [service, isEditing, setValue]);

  const { execute: saveService, loading } = useMutation(
    isEditing ? serviceService.update : serviceService.create
  );

  const onSubmit = async (data) => {
    try {
      if (isEditing) {
        await saveService({ ...data, id });
      } else {
        await saveService(data);
      }
      toast.success(isEditing ? 'Service updated successfully' : 'Service created successfully');
      navigate('/provider/services');
    } catch (err) {
      // Error handled by useMutation
    }
  };

  if (isEditing && serviceLoading) {
    return (
      <div className="page-container max-w-2xl mx-auto">
        <div className="animate-pulse space-y-6 max-w-2xl mx-auto">
          <div className="h-8 bg-gray-200 rounded w-1/4" />
          <div className="space-y-4">
            <div className="h-4 bg-gray-200 rounded" />
            <div className="h-4 bg-gray-200 rounded" />
            <div className="h-4 bg-gray-200 rounded" />
          </div>
        </div>
      </div>
    );
  }

return (
    <div className="page-container max-w-2xl mx-auto">
      <div className="mb-8">
        <Link to="/provider/services" className="text-primary-600 hover:text-primary-700 text-sm font-medium flex items-center">
          <svg className="w-4 h-4 mr-1" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M15 19l-7-7 7-7" />
          </svg>
          Back to Services
        </Link>
      </div>

      <Card>
        <Card.Header>
          <h1 className="text-2xl font-bold text-gray-900">{isEditing ? 'Edit Service' : 'Create New Service'}</h1>
        </Card.Header>
        <Card.Body>
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <Input
                label="Service Name"
                name="name"
                error={errors.name?.message}
                {...register('name')}
                placeholder="e.g., Haircut & Styling"
              />
              <Select
                label="Category"
                name="category"
                error={errors.category?.message}
                options={[
                  { value: 'Hair & Beauty', label: 'Hair & Beauty' },
                  { value: 'Massage & Wellness', label: 'Massage & Wellness' },
                  { value: 'Medical & Health', label: 'Medical & Health' },
                  { value: 'Fitness & Training', label: 'Fitness & Training' },
                  { value: 'Consulting', label: 'Consulting' },
                  { value: 'Education & Tutoring', label: 'Education & Tutoring' },
                  { value: 'Home Services', label: 'Home Services' },
                  { value: 'Automotive', label: 'Automotive' },
                  { value: 'Other', label: 'Other' },
                ]}
                {...register('category')}
              />
            </div>

            <Input
              label="Price"
              type="number"
              name="price"
              step="0.01"
              min="0.01"
              max="100000"
              error={errors.price?.message}
              {...register('price', { valueAsNumber: true })}
              placeholder="0.00"
            />

            <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
              <Input
                label="Duration (minutes)"
                type="number"
                name="durationMinutes"
                min="1"
                max="1440"
                error={errors.durationMinutes?.message}
                {...register('durationMinutes', { valueAsNumber: true })}
                placeholder="60"
              />
              <Select
                label="Status"
                name="isActive"
                options={[
                  { value: 'true', label: 'Active' },
                  { value: 'false', label: 'Inactive' },
                ]}
                {...register('isActive')}
              />
            </div>

            <Textarea
              label="Description"
              name="description"
              error={errors.description?.message}
              {...register('description')}
              rows={4}
              placeholder="Describe your service in detail..."
            />

            <Input
              label="Image URL (Optional)"
              type="url"
              name="imageUrl"
              error={errors.imageUrl?.message}
              {...register('imageUrl')}
              placeholder="https://example.com/image.jpg"
            />

            <div className="flex justify-end gap-3 pt-4">
              <Link to="/provider/services">
                <Button type="button" variant="secondary">Cancel</Button>
              </Link>
              <Button type="submit" loading={loading}>
                {isEditing ? 'Update Service' : 'Create Service'}
              </Button>
            </div>
          </form>
        </Card.Body>
      </Card>
    </div>
  );
};

export default CreateEditServicePage;