import { fireEvent, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Register from '../components/Register';
import { register } from '../services/authService';

jest.mock('../services/authService', () => ({
  login: jest.fn(),
  register: jest.fn()
}));

describe('Register component', () => {
  beforeEach(() => {
    jest.resetAllMocks();
  });

  async function fillForm(user, designation = 'Student') {
    await user.type(screen.getByTestId('register-name'), 'Asha');
    fireEvent.change(screen.getByTestId('register-dob'), { target: { value: '2000-01-15' } });
    await user.selectOptions(screen.getByTestId('register-designation'), designation);
    await user.type(screen.getByTestId('register-email'), 'asha@test.com');
    await user.type(screen.getByTestId('register-password'), 'Password@123');
    await user.click(screen.getByTestId('register-submit'));
  }

  it('shows a success message after registering', async () => {
    register.mockResolvedValue('Account registered successfully.');
    const user = userEvent.setup();

    render(<Register />);
    await fillForm(user, 'Teacher');

    expect(await screen.findByText('Registration successful. Please log in.')).toBeInTheDocument();
    expect(register).toHaveBeenCalledWith({
      name: 'Asha',
      dob: '2000-01-15',
      designation: 'Teacher',
      email: 'asha@test.com',
      password: 'Password@123'
    });
  });

  it('shows the server error when the email is already registered', async () => {
    register.mockRejectedValue({ response: { status: 409, data: 'Email is already registered.' } });
    const user = userEvent.setup();

    render(<Register />);
    await fillForm(user);

    expect(await screen.findByText('Email is already registered.')).toBeInTheDocument();
  });

  it('shows a default error when registration fails without a response', async () => {
    register.mockRejectedValue(new Error('Network Error'));
    const user = userEvent.setup();

    render(<Register />);
    await fillForm(user);

    expect(await screen.findByText('Registration failed.')).toBeInTheDocument();
  });
});
