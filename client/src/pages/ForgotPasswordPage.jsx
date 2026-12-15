import { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { EnvelopeIcon, LockClosedIcon } from '@heroicons/react/24/outline';
import { forgotPasswordSchema } from '@/utils/validation';
import { authService } from '@/services/authService';
import toast from 'react-hot-toast';
import Button from '@/components/ui/Button';
import Input from '@/components/ui/Input';
import Card from '@/components/ui/Card';
import Alert from '@/components/ui/Alert';

const ForgotPasswordPage = () => {
  const navigate = useNavigate();
  const [error, setError] = useState(null);
  const [success, setSuccess] = useState(null);

  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm({
    resolver: zodResolver(forgotPasswordSchema),
  });

  const onSubmit = async (data) => {
    try {
      setError(null);
      setSuccess(null);
      await authService.forgotPassword(data.email);
      setSuccess('If an account exists for this email, a password reset link has been sent.');
    } catch (err) {
      setError(err.response?.data?.message || 'Failed to send reset email. Please try again.');
    }
  };

  return (
    <div className="min-h-screen flex items-center justify-center bg-gray-50 py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-md w-full space-y-8">
        <div className="text-center">
          <Link to="/" className="inline-block mb-6"><h1 className="text-3xl font-bold text-primary-600">ServiceHub</h1></Link>
          <h2 className="text-3xl font-bold text-gray-900">Forgot Password</h2>
          <p className="mt-2 text-gray-600">Enter your email to receive a password reset link</p>
        </div>

        <Card>
          <Card.Body className="p-8">
            {error && <Alert variant="danger" onClose={() => setError(null)}>{error}</Alert>}
            {success && <Alert variant="success" onClose={() => setSuccess(null)}>{success}</Alert>}

            <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
              <Input
                label="Email"
                type="email"
                placeholder="you@example.com"
                error={errors.email?.message}
                {...register('email')}
                icon={<EnvelopeIcon className="h-5 w-5 text-gray-400" />}
                autoComplete="email"
              />

              <Button type="submit" className="w-full" loading={isSubmitting}>
                Send Reset Link
              </Button>

              <p className="text-center text-sm text-gray-600">
                Remember your password? <Link to="/login" className="font-medium text-primary-600 hover:text-primary-500">Sign in</Link>
              </p>
            </form>
          </Card.Body>
        </Card>
      </div>
    </div>
  );
};

export default ForgotPasswordPage;