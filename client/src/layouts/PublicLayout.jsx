import { Outlet } from 'react-router-dom';
import Header from '../components/layout/Header';

const PublicLayout = () => {
  return (
    <div className="min-h-screen bg-gray-50">
      <Header />
      <main className="pt-4">
        <Outlet />
      </main>
    </div>
  );
};

export default PublicLayout;