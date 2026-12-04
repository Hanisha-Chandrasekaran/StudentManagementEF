import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Login from '../components/Login';
import { login } from '../services/authService';

jest.mock('../services/authService', () => ({
  login: jest.fn(),
  register: jest.fn()
}));

describe('Login component', () => {
  beforeEach(() => {
    jest.resetAllMocks();
  });

  async function fillAndSubmit(user) {
    await user.type(screen.getByTestId('login-email'), 'asha@test.com');
    await user.type(screen.getByTestId('login-password'), 'Password@123');
    await user.click(screen.getByTestId('login-submit'));
  }

  it('calls onLogin with the session after a successful login', async () => {
    const session = { token: 'jwt', name: 'Asha', designation: 'Student' };
    login.mockResolvedValue(session);
    const onLogin = jest.fn();
    const user = userEvent.setup();

    render(<Login onLogin={onLogin} />);
    await fillAndSubmit(user);

    await waitFor(() => expect(onLogin).toHaveBeenCalledWith(session));
    expect(login).toHaveBeenCalledWith({ email: 'asha@test.com', password: 'Password@123' });
    expect(screen.queryByTestId('login-error')).not.toBeInTheDocument();
  });

  it('shows the API error message when login fails', async () => {
    login.mockRejectedValue({ response: { status: 401, data: 'Invalid email or password.' } });
    const onLogin = jest.fn();
    const user = userEvent.setup();

    render(<Login onLogin={onLogin} />);
    await fillAndSubmit(user);

    expect(await screen.findByText('Invalid email or password.')).toBeInTheDocument();
    expect(onLogin).not.toHaveBeenCalled();
  });

  it('shows a default message when the server cannot be reached', async () => {
    login.mockRejectedValue(new Error('Network Error'));
    const user = userEvent.setup();

    render(<Login onLogin={jest.fn()} />);
    await fillAndSubmit(user);

    expect(await screen.findByTestId('login-error')).toHaveTextContent('Invalid email or password.');
  });
});
