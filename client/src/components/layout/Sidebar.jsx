import { NavLink, useLocation } from 'react-router-dom';
import { 
  HomeIcon,
  BuildingOfficeIcon,
  CalendarDaysIcon,
  UsersIcon,
  Cog6ToothIcon,
  ChartBarIcon,
  BellAlertIcon,
} from '@heroicons/react/24/outline';

const customerNavigation = [
  { name: 'Dashboard', href: '/dashboard', icon: HomeIcon },
  { name: 'Services', href: '/services', icon: BuildingOfficeIcon },
  { name: 'My Bookings', href: '/bookings', icon: CalendarDaysIcon },
  { name: 'Profile', href: '/profile', icon: UsersIcon },
];

const providerNavigation = [
  { name: 'Dashboard', href: '/provider/dashboard', icon: HomeIcon },
  { name: 'My Services', href: '/provider/services', icon: BuildingOfficeIcon },
  { name: 'Bookings', href: '/provider/bookings', icon: CalendarDaysIcon },
  { name: 'Availability', href: '/provider/availability', icon: CalendarDaysIcon },
  { name: 'Profile', href: '/provider/profile', icon: UsersIcon },
];

const adminNavigation = [
  { name: 'Admin Dashboard', href: '/admin', icon: ChartBarIcon, roles: ['Admin'] },
  { name: 'Users', href: '/admin/users', icon: UsersIcon, roles: ['Admin'] },
  { name: 'Providers', href: '/admin/providers', icon: BuildingOfficeIcon, roles: ['Admin'] },
  { name: 'Services', href: '/admin/services', icon: BuildingOfficeIcon, roles: ['Admin'] },
  { name: 'Bookings', href: '/admin/bookings', icon: CalendarDaysIcon, roles: ['Admin'] },
];

const Sidebar = ({ user, onClose }) => {
  const location = useLocation();
  const userRole = user?.role || 'Customer';
  const isAdmin = userRole === 'Admin';

  const filteredNavigation = isAdmin
    ? adminNavigation
    : userRole === 'Provider'
      ? providerNavigation
      : customerNavigation;

  return (
    <aside className="fixed inset-y-0 left-0 z-50 w-64 bg-white border-r border-gray-200 transform transition-transform duration-300 ease-in-out lg:translate-x-0 lg:static lg:z-auto">
      <div className="flex h-16 items-center justify-between px-4 border-b border-gray-200">
        <h1 className="text-xl font-bold text-primary-600">ServiceHub</h1>
        <button
          type="button"
          className="lg:hidden p-2 rounded-md text-gray-500 hover:text-gray-700 hover:bg-gray-100"
          onClick={onClose}
          aria-label="Close sidebar"
        >
          <svg className="h-6 w-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>
      
      <nav className="flex-1 px-3 py-4 space-y-1 overflow-y-auto">
        {filteredNavigation.map((item) => (
          <NavLink
            key={item.name}
            to={item.href}
            className={({ isActive }) => `
              sidebar-link ${isActive ? 'sidebar-link-active' : ''}
            `}
            onClick={onClose}
          >
            <item.icon className="sidebar-link-icon" aria-hidden="true" />
            {item.name}
          </NavLink>
        ))}
      </nav>

      <div className="p-4 border-t border-gray-200">
        <div className="flex items-center px-3 py-2">
          <div className="flex-shrink-0">
            <div className="h-8 w-8 rounded-full bg-primary-100 flex items-center justify-center">
              <span className="text-primary-700 font-medium text-sm">
                {user?.firstName?.[0]}{user?.lastName?.[0]}
              </span>
            </div>
          </div>
          <div className="ml-3 flex-1 min-w-0">
            <p className="text-sm font-medium text-gray-900 truncate">
              {user?.firstName} {user?.lastName}
            </p>
            <p className="text-xs text-gray-500 truncate capitalize">
              {userRole.toLowerCase()}
            </p>
          </div>
        </div>
      </div>
    </aside>
  );
};

export default Sidebar;