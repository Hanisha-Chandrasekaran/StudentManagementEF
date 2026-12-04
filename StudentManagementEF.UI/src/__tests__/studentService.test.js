import apiClient from '../services/apiClient';
import { addStudent, deleteStudent, getStudents, updateStudent } from '../services/studentService';

// Mock the HTTP layer so no real API calls are made
jest.mock('../services/apiClient', () => ({
  __esModule: true,
  default: {
    get: jest.fn(),
    post: jest.fn(),
    put: jest.fn(),
    delete: jest.fn()
  }
}));

describe('studentService', () => {
  beforeEach(() => {
    jest.resetAllMocks();
  });

  it('getStudents returns the data of a successful API response', async () => {
    const students = [{ studentId: 1, name: 'Arun' }];
    apiClient.get.mockResolvedValue({ data: students });

    const result = await getStudents();

    expect(apiClient.get).toHaveBeenCalledWith('/students');
    expect(result).toEqual(students);
  });

  it('getStudents rejects when the API fails', async () => {
    apiClient.get.mockRejectedValue({ response: { status: 500 } });

    await expect(getStudents()).rejects.toEqual({ response: { status: 500 } });
  });

  it('addStudent posts the new student', async () => {
    const student = { name: 'Meena', age: 20, email: 'meena@test.com', course: 'Physics' };
    apiClient.post.mockResolvedValue({ data: { studentId: 5, ...student } });

    const result = await addStudent(student);

    expect(apiClient.post).toHaveBeenCalledWith('/students', student);
    expect(result.studentId).toBe(5);
  });

  it('addStudent rejects with 403 when a student tries to add (forbidden)', async () => {
    apiClient.post.mockRejectedValue({ response: { status: 403 } });

    await expect(addStudent({ name: 'X' })).rejects.toEqual({ response: { status: 403 } });
  });

  it('updateStudent sends a PUT to the student URL', async () => {
    const student = { studentId: 3, name: 'Updated' };
    apiClient.put.mockResolvedValue({ data: 'Student updated successfully.' });

    const result = await updateStudent(3, student);

    expect(apiClient.put).toHaveBeenCalledWith('/students/3', student);
    expect(result).toBe('Student updated successfully.');
  });

  it('deleteStudent sends a DELETE to the student URL', async () => {
    apiClient.delete.mockResolvedValue({ data: 'Student deleted successfully.' });

    const result = await deleteStudent(4);

    expect(apiClient.delete).toHaveBeenCalledWith('/students/4');
    expect(result).toBe('Student deleted successfully.');
  });

  it('deleteStudent rejects when the student is not found (404)', async () => {
    apiClient.delete.mockRejectedValue({ response: { status: 404 } });

    await expect(deleteStudent(99)).rejects.toEqual({ response: { status: 404 } });
  });
});
