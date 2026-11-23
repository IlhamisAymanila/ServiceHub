import { useApi } from '@/hooks/useApi';
import { formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Table from '@/components/ui/Table';

const AdminServicesPage = () => {
  const { data, loading } = useApi(
    () => fetch('/api/services').then(r => r.json()),
    []
  );

  const columns = [
    { key: 'name', header: 'Service' },
    { key: 'category', header: 'Category' },
    { key: 'providerName', header: 'Provider' },
    { key: 'price', header: 'Price', render: (val) => formatCurrency(val) },
    { key: 'durationMinutes', header: 'Duration', render: (val) => `${val} min` },
    { key: 'isActive', header: 'Status', render: (val) => <Badge variant={val ? 'confirmed' : 'cancelled'}>{val ? 'Active' : 'Inactive'}</Badge> },
  ];

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Services</h1>
        <p className="page-subtitle">Manage all services</p>
      </div>

      <Card>
        <Card.Body>
          {loading ? (
            <div className="space-y-4">
              {[...Array(5)].map((_, i) => (
                <div key={i} className="animate-pulse p-4 bg-gray-50 rounded-lg flex items-center justify-between">
                  <div className="flex items-center gap-4">
                    <div className="h-10 w-10 bg-gray-200 rounded" />
                    <div className="space-y-2">
                      <div className="h-4 bg-gray-200 rounded w-3/4" />
                      <div className="h-4 bg-gray-200 rounded w-1/2" />
                    </div>
                  </div>
                </div>
              ))}
            </div>
          ) : (
            <Table
              columns={columns}
              data={data?.items || []}
              keyField="id"
              emptyMessage="No services found"
            />
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default AdminServicesPage;