import apiClient from './apiClient';

const KEYS = ['token', 'name', 'designation'];

export async function register(data) {
  const response = await apiClient.post('/account/register', data);
  return response.data;
}

export async function login(credentials) {
  const response = await apiClient.post('/account/login', credentials);
  const { token, name, designation } = response.data;

  window.sessionStorage.setItem('token', token);
  window.sessionStorage.setItem('name', name);
  window.sessionStorage.setItem('designation', designation);

  return { token, name, designation };
}

export function logout() {
  KEYS.forEach((key) => window.sessionStorage.removeItem(key));
}

export function getSession() {
  const token = window.sessionStorage.getItem('token');

  if (!token) {
    return null;
  }

  return {
    token,
    name: window.sessionStorage.getItem('name'),
    designation: window.sessionStorage.getItem('designation')
  };
}
