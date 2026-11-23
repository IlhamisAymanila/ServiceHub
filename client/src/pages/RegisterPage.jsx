import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { EnvelopeIcon, LockClosedIcon, EyeIcon, EyeSlashIcon, BuildingOfficeIcon, UserIcon } from '@heroicons/react/24/outline';
import { registerSchema } from '@/utils/validation';
import { authService } from '@/services/authService';
import { useAuth } from '@/context/AuthContext';
import { useMutation } from '@/hooks/useApi';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Select from '@/components/ui/Select';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';

const RegisterPage = () => {
  const navigate = useNavigate();
  const { register: registerUser } = useAuth();
  const [showPassword, setShowPassword] = useState(false);
  const [selectedRole, setSelectedRole] = useState('Customer');
  const [error, setError] = useState(null);

  const { register, handleSubmit, watch, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(registerSchema),
    defaultValues: { role: 'Customer' },
  });

  const { execute: registerMutation, loading } = useMutation(authService.register);

  const onSubmit = async (data) => {
    try {
      setError(null);
      await registerMutation(data);
      toast.success('Account created successfully!');
      navigate('/dashboard');
    } catch (err) {
      setError(err.response?.data?.message || 'Registration failed. Please try again.');
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-2xl w-full space-y-8">
        <div className="text-center">
          <Link to="/" className="inline-block mb-6"><h1 className="text-3xl font-bold text-primary-600">ServiceHub</h1></Link>
          <h2 className="text-3xl font-bold text-gray-900">Create your account</h2>
          <p className="mt-2 text-gray-600">Already have an account? <Link to="/login" className="font-medium text-primary-600 hover:text-primary-500">Sign in</Link></p>
        </div>

        <Card>
          <Card.Body className="p-8">
            {error && <Alert variant="danger" onClose={() => setError(null)}>{error}</Alert>}

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
              <div>
                <label className="label">I want to</label>
                <div className="mt-2 grid grid-cols-2 gap-3">
                  {['Customer', 'Provider'].map((role) => (
                    <button key={role} type="button" onClick={() => { setSelectedRole(role); register('role', { value: role }); }} className={`relative p-4 rounded-xl border-2 text-center transition-all ${selectedRole === role ? 'border-primary-500 bg-primary-50' : 'border-gray-200 hover:border-gray-300'}`}>
                      <input type="radio" name="role" value={role} checked={selectedRole === role} onChange={() => register('role', { value: role })} className="sr-only" />
                      <div className="flex flex-col items-center">
                        <div className={`w-12 h-12 rounded-xl flex items-center justify-center mx-auto mb-2 ${selectedRole === role ? 'bg-primary-100' : 'bg-gray-100'}`}>
                          {role === 'Customer' ? <UserIcon className={`h-6 w-6 ${selectedRole === role ? 'text-primary-600' : 'text-gray-400'}`} /> : <BuildingOfficeIcon className={`h-6 w-6 ${selectedRole === role ? 'text-primary-600' : 'text-gray-400'}`} />}
                        </div>
                        <span className={`font-medium ${selectedRole === role ? 'text-primary-700' : 'text-gray-700'}`}>{role}</span>
                        <span className={`text-xs ${selectedRole === role ? 'text-primary-500' : 'text-gray-400'}`}>{role === 'Customer' ? 'Book services' : 'Offer services'}</span>
                      </div>
                    </button>
                  ))}
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                <Input label="First Name" placeholder="John" error={errors.firstName?.message} {...register('firstName')} icon={<UserIcon className="h-5 w-5 text-gray-400" />} />
                <Input label="Last Name" placeholder="Doe" error={errors.lastName?.message} {...register('lastName')} icon={<UserIcon className="h-5 w-5 text-gray-400" />} />
              </div>

              <Input label="Email" type="email" placeholder="you@example.com" error={errors.email?.message} {...register('email')} icon={<EnvelopeIcon className="h-5 w-5 text-gray-400" />} autoComplete="email" />

              <div className="relative">
                <Input label="Password" type={showPassword ? 'text' : 'password'} placeholder="••••••••" error={errors.password?.message} {...register('password')} icon={<LockClosedIcon className="h-5 w-5 text-gray-400" />} autoComplete="new-password" />
                <button type="button" className="absolute right-4 top-[38px] text-gray-400 hover:text-gray-600" onClick={() => setShowPassword(!showPassword)} aria-label={showPassword ? 'Hide password' : 'Show password'}>
                  {showPassword ? <EyeSlashIcon className="h-5 w-5" /> : <EyeIcon className="h-5 w-5" />}
                </button>
              </div>

              <Input label="Confirm Password" type={showPassword ? 'text' : 'password'} placeholder="••••••••" error={errors.confirmPassword?.message} {...register('confirmPassword')} icon={<LockClosedIcon className="h-5 w-5 text-gray-400" />} autoComplete="new-password" />
{selectedRole === 'Provider' && (
                <>
                  <Input label="Business Name" placeholder="Your Business Name" error={errors.businessName?.message} {...register('businessName')} icon={<BuildingOfficeIcon className="h-5 w-5 text-gray-400" />} />
                  <Input label="Phone Number" placeholder="+1 (555) 000-0000" error={errors.phoneNumber?.message} {...register('phoneNumber')} />
                  <Textarea label="Description" placeholder="Tell customers about your services..." rows={3} error={errors.description?.message} {...register('description')} />
                  <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
                    <Input label="City" placeholder="New York" error={errors.city?.message} {...register('city')} />
                    <Input label="Postal Code" placeholder="10001" error={errors.postalCode?.message} {...register('postalCode')} />
                    <Input label="Business Phone" placeholder="+1 (555) 000-0000" error={errors.businessPhone?.message} {...register('businessPhone')} />
                  </div>
                  <Input label="Website URL" placeholder="https://yourbusiness.com" error={errors.websiteUrl?.message} {...register('websiteUrl')} />
                </>
              )}

            <div className="flex items-start">
              <input type="checkbox" className="h-4 w-4 text-primary-600 focus:ring-primary-500 border-gray-300 rounded mt-0.5" required />
              <span className="ml-2 text-sm text-gray-600">I agree to the <Link to="/terms" className="text-primary-600 hover:text-primary-500">Terms of Service</Link> and <Link to="/privacy" className="text-primary-600 hover:text-primary-500">Privacy Policy</Link></span>
            </div>

            <Button type="submit" className="w-full" loading={loading || isSubmitting}>Create Account</Button>
          </form>
        </Card.Body>
      </Card>
    </div>
  </div>
  );
};

export default RegisterPage;