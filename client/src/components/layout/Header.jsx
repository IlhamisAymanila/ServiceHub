import { Fragment } from 'react';
import { Menu, Transition } from '@headlessui/react';
import { 
  Bars3Icon, 
  XMarkIcon, 
  BellIcon, 
  UserCircleIcon,
  ArrowRightOnRectangleIcon,
  Cog6ToothIcon
} from '@heroicons/react/24/outline';
import { useAuth } from '../../hooks/useAuth';
import { Link } from 'react-router-dom';
import toast from 'react-hot-toast';

const Header = ({ onMenuClick }) => {
  const { user, logout, isAuthenticated } = useAuth();

  const handleLogout = () => {
    logout();
    toast.success('Logged out successfully');
  };

  return (
    <header className="sticky top-0 z-40 flex h-16 items-center gap-4 bg-white border-b border-gray-200 px-4 shadow-sm lg:px-8">
      <button
        type="button"
        className="lg:hidden p-2 rounded-md text-gray-500 hover:text-gray-700 hover:bg-gray-100"
        onClick={onMenuClick}
        aria-label="Open sidebar"
      >
        <Bars3Icon className="h-6 w-6" />
      </button>

      <div className="h-8 w-px bg-gray-200 lg:hidden" />

      {/* Brand / Logo on the left */}
      <Link to="/" className="flex items-center gap-2">
        <div className="h-8 w-8 rounded-full bg-primary-600 flex items-center justify-center">
          <UserCircleIcon className="h-5 w-5 text-white" />
        </div>
        <span className="font-bold text-lg text-gray-900 tracking-tight">ServiceHub</span>
      </Link>

      <div className="flex-1 lg:flex lg:items-center lg:justify-end lg:gap-4">
        {isAuthenticated ? (
          // Authenticated user - show profile dropdown
          <div className="relative">
            <Menu as="div" className="relative">
              <Menu.Button className="flex items-center gap-3 rounded-full p-1 hover:bg-gray-100 focus:outline-none focus:ring-2 focus:ring-primary-500">
                <div className="h-8 w-8 rounded-full bg-primary-100 flex items-center justify-center">
                  <UserCircleIcon className="h-6 w-6 text-primary-600" />
                </div>
                <span className="hidden lg:block text-sm font-medium text-gray-700">
                  {user?.firstName} {user?.lastName}
                </span>
              </Menu.Button>
              
              <Transition
                as={Fragment}
                enter="transition ease-out duration-100"
                enterFrom="transform opacity-0 scale-95"
                enterTo="transform opacity-100 scale-100"
                leave="transition ease-in duration-75"
                leaveFrom="transform opacity-100 scale-100"
                leaveTo="transform opacity-0 scale-95"
              >
                <Menu.Items className="absolute right-0 z-10 mt-2 w-48 origin-top-right rounded-md bg-white py-1 shadow-lg ring-1 ring-gray-200 focus:outline-none">
                  <Menu.Item>
                    {({ active }) => (
                      <Link
                        to="/profile"
                        className={`${active ? 'bg-gray-50' : ''} flex w-full items-center gap-3 px-4 py-2 text-sm text-gray-700`}
                      >
                        <UserCircleIcon className="h-5 w-5" />
                        Profile
                      </Link>
                    )}
                  </Menu.Item>
                  <Menu.Item>
                    {({ active }) => (
                      <Link
                        to="/settings"
                        className={`${active ? 'bg-gray-50' : ''} flex w-full items-center gap-3 px-4 py-2 text-sm text-gray-700`}
                      >
                        <Cog6ToothIcon className="h-5 w-5" />
                        Settings
                      </Link>
                    )}
                  </Menu.Item>
                  <Menu.Item>
                    {({ active }) => (
                      <button
                        className={`${active ? 'bg-gray-50' : ''} flex w-full items-center gap-3 px-4 py-2 text-sm text-red-600`}
                        onClick={handleLogout}
                      >
                        <ArrowRightOnRectangleIcon className="h-5 w-5" />
                        Logout
                      </button>
                    )}
                  </Menu.Item>
                </Menu.Items>
              </Transition>
            </Menu>
          </div>
        ) : null}
      </div>
    </header>
  );
};

export default Header;