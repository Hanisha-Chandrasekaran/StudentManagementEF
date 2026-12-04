import apiClient from './apiClient';

export async function getStudents() {
  const response = await apiClient.get('/students');
  return response.data;
}

export async function addStudent(student) {
  const response = await apiClient.post('/students', student);
  return response.data;
}

export async function updateStudent(id, student) {
  const response = await apiClient.put(`/students/${id}`, student);
  return response.data;
}

export async function deleteStudent(id) {
  const response = await apiClient.delete(`/students/${id}`);
  return response.data;
}
