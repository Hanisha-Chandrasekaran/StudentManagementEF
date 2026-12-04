import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Dashboard from '../components/Dashboard';
import { addStudent, deleteStudent, getStudents, updateStudent } from '../services/studentService';

// Mock the student API service (no real HTTP calls)
jest.mock('../services/studentService', () => ({
  getStudents: jest.fn(),
  addStudent: jest.fn(),
  updateStudent: jest.fn(),
  deleteStudent: jest.fn()
}));

const students = [
  { studentId: 1, name: 'Arun', age: 21, email: 'arun@test.com', course: 'Computer Science' },
  { studentId: 2, name: 'Priya', age: 22, email: 'priya@test.com', course: 'Mathematics' }
];

const teacher = { token: 't', name: 'Mrs. Rao', designation: 'Teacher' };
const student = { token: 't', name: 'Ravi', designation: 'Student' };

describe('Dashboard component', () => {
  beforeEach(() => {
    jest.resetAllMocks();
    window.confirm = jest.fn(() => true);
  });

  // ---------- Successful API response handling ----------

  it('renders the students returned by the API', async () => {
    getStudents.mockResolvedValue(students);

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);

    expect(await screen.findByText('Arun')).toBeInTheDocument();
    expect(screen.getByText('Priya')).toBeInTheDocument();
    expect(screen.getByTestId('students-count')).toHaveTextContent('2');
  });

  it('shows an empty-state message when there are no students', async () => {
    getStudents.mockResolvedValue([]);

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);

    expect(await screen.findByText('No student records available.')).toBeInTheDocument();
  });

  // ---------- Error / failure response handling ----------

  it('shows an error message when loading students fails', async () => {
    getStudents.mockRejectedValue(new Error('Network Error'));

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);

    expect(await screen.findByText('Unable to load student records.')).toBeInTheDocument();
  });

  it('shows a session-expired message on a 401 response', async () => {
    getStudents.mockRejectedValue({ response: { status: 401 } });

    render(<Dashboard user={student} onLogout={jest.fn()} />);

    expect(await screen.findByText('Session expired. Please log in again.')).toBeInTheDocument();
  });

  it('shows an error message when adding a student fails', async () => {
    getStudents.mockResolvedValue(students);
    addStudent.mockRejectedValue(new Error('Server error'));
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.type(screen.getByTestId('form-name'), 'Meena');
    await user.type(screen.getByTestId('form-age'), '20');
    await user.type(screen.getByTestId('form-email'), 'meena@test.com');
    await user.type(screen.getByTestId('form-course'), 'Physics');
    await user.click(screen.getByTestId('form-submit'));

    expect(await screen.findByText('Unable to add student.')).toBeInTheDocument();
  });

  it('shows the server message when the email already exists (409)', async () => {
    getStudents.mockResolvedValue(students);
    addStudent.mockRejectedValue({
      response: { status: 409, data: 'Unable to save the student. The email may already be in use.' }
    });
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.type(screen.getByTestId('form-name'), 'Dup');
    await user.type(screen.getByTestId('form-age'), '20');
    await user.type(screen.getByTestId('form-email'), 'arun@test.com');
    await user.type(screen.getByTestId('form-course'), 'Physics');
    await user.click(screen.getByTestId('form-submit'));

    expect(
      await screen.findByText('Unable to save the student. The email may already be in use.')
    ).toBeInTheDocument();
  });

  // ---------- Role-based UI element visibility (Student vs Teacher) ----------

  it('Teacher sees the add form and Edit / Delete buttons', async () => {
    getStudents.mockResolvedValue(students);

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    expect(screen.getByTestId('role-badge')).toHaveTextContent('Teacher');
    expect(screen.getByTestId('student-form')).toBeInTheDocument();
    expect(screen.getByText('Actions')).toBeInTheDocument();
    expect(screen.getAllByTestId('edit-button')).toHaveLength(2);
    expect(screen.getAllByTestId('delete-button')).toHaveLength(2);
  });

  it('Student sees records only: no form and no Edit / Delete buttons', async () => {
    getStudents.mockResolvedValue(students);

    render(<Dashboard user={student} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    expect(screen.getByTestId('role-badge')).toHaveTextContent('Student');
    expect(screen.queryByTestId('student-form')).not.toBeInTheDocument();
    expect(screen.queryByText('Actions')).not.toBeInTheDocument();
    expect(screen.queryByTestId('edit-button')).not.toBeInTheDocument();
    expect(screen.queryByTestId('delete-button')).not.toBeInTheDocument();
  });

  // ---------- Teacher CRUD actions ----------

  it('Teacher can add a student and the list is refreshed', async () => {
    const created = { studentId: 3, name: 'Meena', age: 20, email: 'meena@test.com', course: 'Physics' };
    getStudents.mockResolvedValueOnce(students).mockResolvedValueOnce([...students, created]);
    addStudent.mockResolvedValue(created);
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.type(screen.getByTestId('form-name'), 'Meena');
    await user.type(screen.getByTestId('form-age'), '20');
    await user.type(screen.getByTestId('form-email'), 'meena@test.com');
    await user.type(screen.getByTestId('form-course'), 'Physics');
    await user.click(screen.getByTestId('form-submit'));

    await waitFor(() =>
      expect(addStudent).toHaveBeenCalledWith({
        name: 'Meena',
        age: 20,
        email: 'meena@test.com',
        course: 'Physics'
      })
    );
    expect(await screen.findByText('Student added successfully.')).toBeInTheDocument();
    expect(await screen.findByText('Meena')).toBeInTheDocument();
  });

  it('Teacher can edit a student', async () => {
    getStudents.mockResolvedValue(students);
    updateStudent.mockResolvedValue('Student updated successfully.');
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.click(screen.getAllByTestId('edit-button')[0]);

    expect(screen.getByTestId('form-name')).toHaveValue('Arun');
    expect(screen.getByTestId('form-submit')).toHaveTextContent('Update Student');

    await user.clear(screen.getByTestId('form-course'));
    await user.type(screen.getByTestId('form-course'), 'Artificial Intelligence');
    await user.click(screen.getByTestId('form-submit'));

    await waitFor(() =>
      expect(updateStudent).toHaveBeenCalledWith(1, {
        studentId: 1,
        name: 'Arun',
        age: 21,
        email: 'arun@test.com',
        course: 'Artificial Intelligence'
      })
    );
    expect(await screen.findByText('Student updated successfully.')).toBeInTheDocument();
  });

  it('Teacher can delete a student after confirming', async () => {
    getStudents.mockResolvedValue(students);
    deleteStudent.mockResolvedValue('Student deleted successfully.');
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.click(screen.getAllByTestId('delete-button')[0]);

    expect(window.confirm).toHaveBeenCalled();
    await waitFor(() => expect(deleteStudent).toHaveBeenCalledWith(1));
    expect(await screen.findByText('Student deleted successfully.')).toBeInTheDocument();
  });

  it('does not delete when the Teacher cancels the confirmation', async () => {
    getStudents.mockResolvedValue(students);
    window.confirm = jest.fn(() => false);
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.click(screen.getAllByTestId('delete-button')[0]);

    expect(deleteStudent).not.toHaveBeenCalled();
  });

  it('shows an error when deleting a student fails', async () => {
    getStudents.mockResolvedValue(students);
    deleteStudent.mockRejectedValue(new Error('Server error'));
    const user = userEvent.setup();

    render(<Dashboard user={teacher} onLogout={jest.fn()} />);
    await screen.findByText('Arun');

    await user.click(screen.getAllByTestId('delete-button')[1]);

    expect(await screen.findByText('Unable to delete student.')).toBeInTheDocument();
  });

  it('calls onLogout when the Logout button is clicked', async () => {
    getStudents.mockResolvedValue(students);
    const onLogout = jest.fn();
    const user = userEvent.setup();

    render(<Dashboard user={student} onLogout={onLogout} />);
    await screen.findByText('Arun');

    await user.click(screen.getByTestId('logout-button'));

    expect(onLogout).toHaveBeenCalledTimes(1);
  });
});
