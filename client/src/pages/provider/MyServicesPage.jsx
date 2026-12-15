import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { useApi } from '@/hooks/useApi';
import { serviceService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import { formatCurrency } from '@/utils/formatters';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Card from '@/components/ui/Card';
import Badge from '@/components/ui/Badge';
import Alert from '@/components/ui/Alert';

const MyServicesPage = () => {
  const { user } = useAuth();
  const { data, loading, error, refetch } = useApi(
    () => serviceService.getByProvider(user?.id),
    [user?.id]
  );

  const { execute: deleteService, loading: deleteLoading } = useMutation(serviceService.delete);

  const handleDelete = async (id) => {
    if (!window.confirm('Are you sure you want to delete this service?')) return;
    try {
      await deleteService(id);
      toast.success('Service deleted successfully');
      refetch();
    } catch (err) {
      // Error handled by useMutation
    }
  };

  return (
    <div className="page-container">
      <div className="page-header flex items-center justify-between">
        <div>
          <h1 className="page-title">My Services</h1>
          <p className="page-subtitle">Manage your service offerings</p>
        </div>
        <Link to="/provider/services/create">
          <Button>Add New Service</Button>
        </Link>
      </div>

      {error && <Alert variant="danger">{error}</Alert>}

      {loading ? (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
          {[...Array(6)].map((_, i) => (
            <Card key={i} className="animate-pulse">
              <div className="h-48 bg-gray-200 rounded-t-xl" />
              <Card.Body>
                <div className="h-4 bg-gray-200 rounded w-3/4 mb-2" />
                <div className="h-4 bg-gray-200 rounded w-1/2 mb-4" />
                <div className="h-8 bg-gray-200 rounded w-full" />
              </Card.Body>
            </Card>
          ))}
        </div>
      ) : (
        <>
          {data?.length === 0 && (
            <Card>
              <Card.Body className="p-12 text-center">
                <svg className="mx-auto h-16 w-16 text-gray-400 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M19 11H5m14 0a2 2 0 012 2v6a2 2 0 01-2 2H5a2 2 0 01-2-2v-6a2 2 0 012-2m14 0V9a2 2 0 00-2-2M5 11V9a2 2 0 012-2m0 0V5a2 2 0 012-2h6a2 2 0 012 2v2M7 7h10" />
                </svg>
                <h3 className="text-lg font-medium text-gray-900 mb-2">No services yet</h3>
                <p className="text-gray-500 mb-6">Create your first service to start accepting bookings.</p>
                <Link to="/provider/services/create">
                  <Button>Create Your First Service</Button>
                </Link>
              </Card.Body>
            </Card>
          )}

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {data?.map((service) => (
              <Card key={service.id} className="hover:shadow-md transition-shadow">
                {service.imageUrl && (
                  <img src={service.imageUrl} alt={service.name} className="w-full h-48 object-cover rounded-t-xl" />
                )}
                <Card.Body>
                  <div className="flex items-start justify-between mb-2">
                    <Badge variant="primary">{service.category}</Badge>
                    <Badge variant={service.isActive ? 'confirmed' : 'cancelled'}>{service.isActive ? 'Active' : 'Inactive'}</Badge>
                  </div>
                  <Link to={`/services/${service.id}`}>
                    <h3 className="text-lg font-semibold text-gray-900 mb-2 hover:text-primary-600 transition-colors">
                      {service.name}
                    </h3>
                  </Link>
                  <p className="text-gray-600 text-sm mb-4 line-clamp-2">{service.description}</p>
                  <div className="flex items-center justify-between mb-4">
                    <span className="text-2xl font-bold text-primary-600">{formatCurrency(service.price)}</span>
                    <span className="text-gray-500 text-sm">/ {service.durationMinutes} min</span>
                  </div>
                  <div className="flex gap-2">
                    <Link to={`/services/edit/${service.id}`}>
                      <Button variant="outline" size="sm" className="flex-1">Edit</Button>
                    </Link>
                    <Button
                      variant="danger"
                      size="sm"
                      className="flex-1"
                      onClick={() => handleDelete(service.id)}
                      loading={deleteLoading}
                    >
                      Delete
                    </Button>
                  </div>
                </Card.Body>
              </Card>
            ))}
          </div>
        </>
      )}
    </div>
  );
};

export default MyServicesPage;