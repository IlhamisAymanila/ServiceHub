import { useApi } from '@/hooks/useApi';
import { useAuth } from '@/context/AuthContext';
import { formatDate } from '@/utils/formatters';
import Badge from '@/components/ui/Badge';
import Card from '@/components/ui/Card';
import Table from '@/components/ui/Table';

const AdminUsersPage = () => {
  const { user } = useAuth();
  const { data, loading } = useApi(
    () => fetch('/api/users').then(r => r.json()),
    []
  );

  const columns = [
    { key: 'email', header: 'Email' },
    { key: 'firstName', header: 'First Name' },
    { key: 'lastName', header: 'Last Name' },
    { key: 'role', header: 'Role' },
    { key: 'isActive', header: 'Status', render: (val) => <Badge variant={val ? 'confirmed' : 'cancelled'}>{val ? 'Active' : 'Inactive'}</Badge> },
    { key: 'createdAt', header: 'Joined', render: (val) => formatDate(val) },
  ];

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Users</h1>
        <p className="page-subtitle">Manage all system users</p>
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
              emptyMessage="No users found"
            />
          )}
        </Card.Body>
      </Card>
    </div>
  );
};

export default AdminUsersPage;