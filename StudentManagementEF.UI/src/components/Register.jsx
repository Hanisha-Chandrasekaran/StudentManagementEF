import { useState } from 'react';
import { register } from '../services/authService';
import { getErrorMessage } from '../utils/errorMessage';

const initialForm = { name: '', dob: '', designation: 'Student', email: '', password: '' };

export default function Register() {
  const [form, setForm] = useState(initialForm);
  const [message, setMessage] = useState(null);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setMessage(null);

    try {
      await register({
        name: form.name.trim(),
        dob: form.dob,
        designation: form.designation,
        email: form.email.trim(),
        password: form.password
      });

      setMessage({ type: 'success', text: 'Registration successful. Please log in.' });
      setForm(initialForm);
    } catch (err) {
      setMessage({ type: 'error', text: getErrorMessage(err, 'Registration failed.') });
    }
  };

  return (
    <div className="card">
      <h2>Create an account</h2>
      <p className="card-subtitle">Register as a Student or Teacher.</p>

      <form onSubmit={handleSubmit} data-testid="register-form">
        <div className="field">
          <label htmlFor="register-name">Full Name</label>
          <input
            id="register-name"
            type="text"
            name="name"
            placeholder="Enter your full name"
            value={form.name}
            onChange={handleChange}
            data-testid="register-name"
            required
          />
        </div>

        <div className="field">
          <label htmlFor="register-dob">Date of Birth</label>
          <input
            id="register-dob"
            type="date"
            name="dob"
            value={form.dob}
            onChange={handleChange}
            data-testid="register-dob"
            required
          />
        </div>

        <div className="field">
          <label htmlFor="register-designation">Designation</label>
          <select
            id="register-designation"
            name="designation"
            value={form.designation}
            onChange={handleChange}
            data-testid="register-designation"
          >
            <option value="Student">Student</option>
            <option value="Teacher">Teacher</option>
          </select>
        </div>

        <div className="field">
          <label htmlFor="register-email">Email Address</label>
          <input
            id="register-email"
            type="email"
            name="email"
            placeholder="name@example.com"
            value={form.email}
            onChange={handleChange}
            data-testid="register-email"
            required
          />
        </div>

        <div className="field">
          <label htmlFor="register-password">Password</label>
          <input
            id="register-password"
            type="password"
            name="password"
            placeholder="At least 8 characters"
            minLength={8}
            value={form.password}
            onChange={handleChange}
            data-testid="register-password"
            required
          />
        </div>

        <button type="submit" className="btn btn-primary btn-block" data-testid="register-submit">
          Create Account
        </button>
      </form>

      {message && (
        <div className={`message ${message.type}`} role="status" data-testid="register-message">
          {message.text}
        </div>
      )}
    </div>
  );
}
