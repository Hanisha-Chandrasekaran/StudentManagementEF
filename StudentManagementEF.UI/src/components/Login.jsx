import { useState } from 'react';
import { login } from '../services/authService';
import { getErrorMessage } from '../utils/errorMessage';

export default function Login({ onLogin }) {
  const [form, setForm] = useState({ email: '', password: '' });
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setError('');
    setLoading(true);

    try {
      const session = await login({ email: form.email.trim(), password: form.password });
      onLogin(session);
    } catch (err) {
      setError(getErrorMessage(err, 'Invalid email or password.'));
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="card">
      <h2>Welcome back</h2>
      <p className="card-subtitle">Sign in to access your dashboard.</p>

      <form onSubmit={handleSubmit} data-testid="login-form">
        <div className="field">
          <label htmlFor="login-email">Email Address</label>
          <input
            id="login-email"
            type="email"
            name="email"
            placeholder="Enter your email"
            value={form.email}
            onChange={handleChange}
            data-testid="login-email"
            required
          />
        </div>

        <div className="field">
          <label htmlFor="login-password">Password</label>
          <input
            id="login-password"
            type="password"
            name="password"
            placeholder="Enter your password"
            value={form.password}
            onChange={handleChange}
            data-testid="login-password"
            required
          />
        </div>

        <button type="submit" className="btn btn-primary btn-block" disabled={loading} data-testid="login-submit">
          Sign In
        </button>
      </form>

      {error && (
        <div className="message error" role="alert" data-testid="login-error">
          {error}
        </div>
      )}
    </div>
  );
}
