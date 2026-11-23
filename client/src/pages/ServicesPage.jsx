import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import { MagnifyingGlassIcon, FunnelIcon, XMarkIcon } from '@heroicons/react/24/outline';
import { useApi } from '@/hooks/useApi';
import { serviceService } from '@/services/authService';
import { formatCurrency } from '@/utils/formatters';
import { SERVICE_CATEGORIES } from '@/utils/constants';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Select from '@/components/ui/Select';
import Card from '@/components/ui/Card';
import Badge from '@/components/ui/Badge';
import Alert from '@/components/ui/Alert';

const ServicesPage = () => {
  const [filters, setFilters] = useState({
    category: '',
    minPrice: '',
    maxPrice: '',
    searchTerm: '',
    page: 1,
    pageSize: 9,
  });

  const { data, loading, error, refetch } = useApi(
    () => serviceService.getAll(filters),
    [filters]
  );

  const handleFilterChange = (key, value) => {
    setFilters(prev => ({ ...prev, [key]: value, page: 1 }));
  };

  const clearFilters = () => {
    setFilters({
      category: '',
      minPrice: '',
      maxPrice: '',
      searchTerm: '',
      page: 1,
      pageSize: 9,
    });
  };

  const hasActiveFilters = filters.category || filters.minPrice || filters.maxPrice || filters.searchTerm;

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Services</h1>
        <p className="page-subtitle">Browse and discover services from trusted providers</p>
      </div>

      {/* Filters */}
      <Card className="mb-8">
        <Card.Body className="p-6">
          <div className="flex flex-col lg:flex-row lg:items-end gap-4">
            <div className="flex-1">
              <Input
                label="Search"
                placeholder="Search services..."
                value={filters.searchTerm}
                onChange={(e) => handleFilterChange('searchTerm', e.target.value)}
                icon={<MagnifyingGlassIcon className="h-5 w-5 text-gray-400" />}
              />
            </div>
            <div className="w-full lg:w-48">
              <Select
                label="Category"
                options={[{ value: '', label: 'All Categories' }, ...SERVICE_CATEGORIES.map(c => ({ value: c, label: c }))]}
                value={filters.category}
                onChange={(e) => handleFilterChange('category', e.target.value)}
              />
            </div>
            <div className="w-full lg:w-48">
              <Input
                label="Min Price"
                type="number"
                placeholder="0"
                value={filters.minPrice}
                onChange={(e) => handleFilterChange('minPrice', e.target.value)}
              />
            </div>
            <div className="w-full lg:w-48">
              <Input
                label="Max Price"
                type="number"
                placeholder="100000"
                value={filters.maxPrice}
                onChange={(e) => handleFilterChange('maxPrice', e.target.value)}
              />
            </div>
            <div className="w-full lg:w-auto">
              <Button
                variant="secondary"
                onClick={clearFilters}
                disabled={!hasActiveFilters}
                className="w-full lg:w-auto"
              >
                <XMarkIcon className="mr-2 h-4 w-4" />
                Clear
              </Button>
            </div>
          </div>
        </Card.Body>
      </Card>

      {error && (
        <Alert variant="danger" title="Error loading services" onClose={() => setFilters(prev => ({ ...prev, page: 1 }))}>
          {error}
        </Alert>
      )}

      {loading ? (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-6">
          {[...Array(9)].map((_, i) => (
            <Card key={i} className="animate-pulse">
              <div className="h-48 bg-gray-200" />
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
          {data?.items?.map((service) => (
            <Card key={service.id}>
              <Card.Body className="p-6">
                <Link to={'/services/' + service.id}>
                  <h3 className="text-lg font-semibold text-gray-900 mb-2 hover:text-primary-600 transition-colors">
                    {service.name}
                  </h3>
                </Link>
                <p className="text-gray-600 text-sm mb-4 line-clamp-2">{service.description}</p>
                <div className="flex items-center justify-between">
                  <div>
                    <span className="text-2xl font-bold text-primary-600">
                      {formatCurrency(service.price)}
                    </span>
                    <span className="text-gray-500 ml-2">/ session</span>
                  </div>
                  <Link to={'/services/' + service.id}>
                    <Button variant="outline" size="sm">
                      View Details
                    </Button>
                  </Link>
                </div>
              </Card.Body>
            </Card>
          ))}

          {(!data?.items || data.items.length === 0) && (
            <div className="text-center py-16">
              <FunnelIcon className="mx-auto h-12 w-12 text-gray-400 mb-4" />
              <h3 className="text-lg font-medium text-gray-900 mb-2">No services found</h3>
              <p className="text-gray-500 mb-4">Try adjusting your filters or search terms</p>
              <Button variant="secondary" onClick={clearFilters}>
                Clear Filters
              </Button>
            </div>
          )}

          {/* Pagination */}
          {data && data.totalPages > 1 && (
            <div className="mt-8 flex items-center justify-center gap-2">
              <Button
                variant="secondary"
                size="sm"
                onClick={() => setFilters(prev => ({ ...prev, page: prev.page - 1 }))}
                disabled={data.page === 1}
              >
                Previous
              </Button>
              <span className="text-sm text-gray-600">
                Page {data.page} of {data.totalPages} ({data.totalCount} total)
              </span>
              <Button
                variant="secondary"
                size="sm"
                onClick={() => setFilters(prev => ({ ...prev, page: prev.page + 1 }))}
                disabled={data.page === data.totalPages}
              >
                Next
              </Button>
            </div>
          )}
        </>
      )}
    </div>
  );
};

export default ServicesPage;