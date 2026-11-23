import { useApi } from '@/hooks/useApi';
import { formatCurrency, formatDate, formatTime } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Table from '@/components/ui/Table';

const AdminBookingsPage = () => {
  const { data, loading } = useApi(
    () => fetch('/api/bookings').then(r => r.json()),
    []
  );

  const columns = [
    { key: 'id', header: 'ID', render: (val) => val.substring(0, 8) + '...' },
    { key: 'customerName', header: 'Customer' },
    { key: 'providerName', header: 'Provider' },
    { key: 'serviceName', header: 'Service' },
    { key: 'bookingDate', header: 'Date', render: (val) => formatDate(val) },
    { key: 'startTime', header: 'Time', render: (val) => `${formatTime(val)} - ${formatTime(val)}` },
    { key: 'status', header: 'Status', render: (val) => <Badge variant={val.toLowerCase()}>{val}</Badge> },
    { key: 'totalPrice', header: 'Price', render: (val) => formatCurrency(val) },
  ];

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">All Bookings</h1>
        <p className="page-subtitle">View and manage all bookings in the system</p>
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
              emptyMessage="No bookings found"
            />
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default AdminBookingsPage;