import { getErrorMessage } from '../utils/errorMessage';

describe('getErrorMessage', () => {
  it('returns the fallback when there is no response (network error)', () => {
    expect(getErrorMessage(new Error('Network Error'), 'Fallback text')).toBe('Fallback text');
  });

  it('returns a plain-text API error message', () => {
    const error = { response: { status: 409, data: 'Email is already registered.' } };
    expect(getErrorMessage(error, 'Fallback')).toBe('Email is already registered.');
  });

  it('returns a permission message for 403 responses', () => {
    const error = { response: { status: 403, data: '' } };
    expect(getErrorMessage(error, 'Fallback')).toBe('You do not have permission to perform this action.');
  });

  it('returns the first ASP.NET validation error', () => {
    const error = { response: { status: 400, data: { errors: { Email: ['Email is invalid.'] } } } };
    expect(getErrorMessage(error, 'Fallback')).toBe('Email is invalid.');
  });

  it('returns the first message from a ModelState dictionary', () => {
    const error = { response: { status: 400, data: { Password: ['Password is too short.'] } } };
    expect(getErrorMessage(error, 'Fallback')).toBe('Password is too short.');
  });

  it('returns the fallback when the response has no usable message', () => {
    const error = { response: { status: 500, data: {} } };
    expect(getErrorMessage(error, 'Fallback')).toBe('Fallback');
  });
});
