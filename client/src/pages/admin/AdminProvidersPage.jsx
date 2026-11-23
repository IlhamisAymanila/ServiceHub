import { useApi } from '@/hooks/useApi';
import { formatCurrency } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Table from '@/components/ui/Table';

const AdminProvidersPage = () => {
  const { data, loading } = useApi(
    () => fetch('/api/providers').then(r => r.json()),
    []
  );

  const columns = [
    { key: 'businessName', header: 'Business Name' },
    { key: 'email', header: 'Email' },
    { key: 'city', header: 'City' },
    { key: 'isVerified', header: 'Verified', render: (val) => <Badge variant={val ? 'confirmed' : 'pending'}>{val ? 'Yes' : 'No'}</Badge> },
    { key: 'averageRating', header: 'Rating', render: (val) => val ? `${val}/5.0` : 'N/A' },
    { key: 'reviewCount', header: 'Reviews' },
    { key: 'isActive', header: 'Status', render: (val) => <Badge variant={val ? 'confirmed' : 'cancelled'}>{val ? 'Active' : 'Inactive'}</Badge> },
  ];

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Providers</h1>
        <p className="page-subtitle">Manage service providers</p>
      </div>

      <Card>
        <Card.Body>
          {loading ? (
            <div className="space-y-4">
              {[...Array(5)].map((_, i) => (
                <div key={i} className="animate-pulse p-4 bg-gray-50 rounded-lg flex items-center justify-between">
                  <div className="flex items-center gap-4">
                    <div className="h-10 w-10 bg-gray-200 rounded-full" />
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
              emptyMessage="No providers found"
            />
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default AdminProvidersPage;