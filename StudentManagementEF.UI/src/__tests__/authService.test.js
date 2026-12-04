import apiClient from '../services/apiClient';
import { getSession, login, logout, register } from '../services/authService';

jest.mock('../services/apiClient', () => ({
  __esModule: true,
  default: {
    get: jest.fn(),
    post: jest.fn(),
    put: jest.fn(),
    delete: jest.fn()
  }
}));

describe('authService', () => {
  beforeEach(() => {
    jest.resetAllMocks();
    window.sessionStorage.clear();
  });

  it('login stores the JWT, name and designation on success', async () => {
    apiClient.post.mockResolvedValue({
      data: { message: 'Login successful.', token: 'jwt-token', name: 'Mrs. Rao', designation: 'Teacher' }
    });

    const session = await login({ email: 'rao@test.com', password: 'Password@123' });

    expect(apiClient.post).toHaveBeenCalledWith('/account/login', { email: 'rao@test.com', password: 'Password@123' });
    expect(session).toEqual({ token: 'jwt-token', name: 'Mrs. Rao', designation: 'Teacher' });
    expect(window.sessionStorage.getItem('token')).toBe('jwt-token');
    expect(window.sessionStorage.getItem('designation')).toBe('Teacher');
  });

  it('login stores nothing when the API returns 401', async () => {
    apiClient.post.mockRejectedValue({ response: { status: 401, data: 'Invalid email or password.' } });

    await expect(login({ email: 'a@test.com', password: 'bad' })).rejects.toBeDefined();

    expect(window.sessionStorage.getItem('token')).toBeNull();
    expect(getSession()).toBeNull();
  });

  it('register posts the registration data', async () => {
    apiClient.post.mockResolvedValue({ data: 'Account registered successfully.' });
    const payload = { name: 'Asha', dob: '2000-01-15', designation: 'Student', email: 'asha@test.com', password: 'Password@123' };

    const result = await register(payload);

    expect(apiClient.post).toHaveBeenCalledWith('/account/register', payload);
    expect(result).toBe('Account registered successfully.');
  });

  it('getSession returns the stored session', () => {
    window.sessionStorage.setItem('token', 't');
    window.sessionStorage.setItem('name', 'Ravi');
    window.sessionStorage.setItem('designation', 'Student');

    expect(getSession()).toEqual({ token: 't', name: 'Ravi', designation: 'Student' });
  });

  it('logout clears the stored session', () => {
    window.sessionStorage.setItem('token', 't');
    window.sessionStorage.setItem('name', 'Ravi');
    window.sessionStorage.setItem('designation', 'Student');

    logout();

    expect(window.sessionStorage.getItem('token')).toBeNull();
    expect(getSession()).toBeNull();
  });
});
