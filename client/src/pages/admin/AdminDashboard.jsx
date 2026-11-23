import { useApi } from '@/hooks/useApi';
import { bookingService } from '@/services/authService';
import { formatCurrency } from '@/utils/formatters';
import Card from '@/components/ui/Card';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from 'recharts';

const AdminDashboard = () => {
  const { data: bookings, loading } = useApi(
    () => bookingService.getAll({ page: 1, pageSize: 1000 }),
    []
  );

  const stats = bookings?.items?.reduce((acc, b) => {
    acc.total++;
    if (b.status === 'Pending') acc.pending++;
    if (b.status === 'Confirmed') acc.confirmed++;
    if (b.status === 'Completed') acc.completed++;
    if (b.status === 'Cancelled') acc.cancelled++;
    return acc;
  }, { total: 0, pending: 0, confirmed: 0, completed: 0, cancelled: 0 }) || { total: 0, pending: 0, confirmed: 0, completed: 0, cancelled: 0 };

  const monthlyData = bookings?.items?.reduce((acc, b) => {
    const month = new Date(b.bookingDate).toLocaleString('default', { month: 'short' });
    acc[month] = (acc[month] || 0) + 1;
    return acc;
  }, {}) || {};

  const chartData = Object.entries(monthlyData).map(([month, count]) => ({ month, count }));

  return (
    <div className="page-container">
      <div className="page-header">
        <h1 className="page-title">Admin Dashboard</h1>
        <p className="page-subtitle">System overview and statistics</p>
      </div>

      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-6 mb-8">
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-primary-600">{stats.total}</p>
            <p className="text-gray-600 mt-1">Total Bookings</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-yellow-600">{stats.pending}</p>
            <p className="text-gray-600 mt-1">Pending</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-blue-600">{stats.confirmed}</p>
            <p className="text-gray-600 mt-1">Confirmed</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-green-600">{stats.completed}</p>
            <p className="text-gray-600 mt-1">Completed</p>
          </Card.Body>
        </Card>
        <Card>
          <Card.Body className="p-6 text-center">
            <p className="text-3xl font-bold text-gray-600">{stats.cancelled}</p>
            <p className="text-gray-600 mt-1">Cancelled</p>
          </Card.Body>
        </Card>
      </div>

      <div className="grid lg:grid-cols-2 gap-8">
        <Card>
          <Card.Header>
            <h2 className="text-xl font-semibold text-gray-900">Bookings This Month</h2>
          </Card.Header>
          <Card.Body>
            <div className="h-64">
              <ResponsiveContainer width="100%" height="100%">
                <LineChart data={chartData}>
                  <CartesianGrid strokeDasharray="3 3" />
                  <XAxis dataKey="month" />
                  <YAxis />
                  <Tooltip />
                  <Line type="monotone" dataKey="count" stroke="#0ea5e9" strokeWidth={2} dot={false} />
                </LineChart>
              </ResponsiveContainer>
            </div>
          </Card.Body>
        </Card>

        <Card>
          <Card.Header>
            <h2 className="text-xl font-semibold text-gray-900">Quick Actions</h2>
          </Card.Header>
          <Card.Body className="space-y-4">
            <a href="/admin/users" className="block p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
              <h3 className="font-semibold text-gray-900">Manage Users</h3>
              <p className="text-gray-600 text-sm">View and manage all users</p>
            </a>
            <a href="/admin/providers" className="block p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
              <h3 className="font-semibold text-gray-900">Manage Providers</h3>
              <p className="text-gray-600 text-sm">View and manage service providers</p>
            </a>
            <a href="/admin/services" className="block p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
              <h3 className="font-semibold text-gray-900">Manage Services</h3>
              <p className="text-gray-600 text-sm">View and manage all services</p>
            </a>
            <a href="/admin/bookings" className="block p-4 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors">
              <h3 className="font-semibold text-gray-900">Manage Bookings</h3>
              <p className="text-gray-600 text-sm">View and manage all bookings</p>
            </a>
          </Card.Body>
        </Card>
      </div>
    </div>
  );
};

export default AdminDashboard;