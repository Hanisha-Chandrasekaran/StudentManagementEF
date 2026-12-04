import { useCallback, useEffect, useState } from 'react';
import StudentList from './StudentList';
import StudentForm from './StudentForm';
import { addStudent, deleteStudent, getStudents, updateStudent } from '../services/studentService';
import { getErrorMessage } from '../utils/errorMessage';

export default function Dashboard({ user, onLogout }) {
  const isTeacher = user.designation === 'Teacher';

  const [students, setStudents] = useState([]);
  const [message, setMessage] = useState(null);
  const [editing, setEditing] = useState(null);

  const loadStudents = useCallback(async () => {
    try {
      const data = await getStudents();
      setStudents(Array.isArray(data) ? data : []);
      // Clear an old error, but keep a fresh success message
      setMessage((prev) => (prev && prev.type === 'error' ? null : prev));
    } catch (err) {
      const text =
        err && err.response && err.response.status === 401
          ? 'Session expired. Please log in again.'
          : 'Unable to load student records.';
      setMessage({ type: 'error', text });
    }
  }, []);

  useEffect(() => {
    loadStudents();
  }, [loadStudents]);

  const handleSave = async (student) => {
    const isUpdate = Boolean(student.studentId);

    try {
      if (isUpdate) {
        await updateStudent(student.studentId, student);
      } else {
        await addStudent(student);
      }

      setEditing(null);
      setMessage({
        type: 'success',
        text: isUpdate ? 'Student updated successfully.' : 'Student added successfully.'
      });
      await loadStudents();
      return true;
    } catch (err) {
      setMessage({
        type: 'error',
        text: getErrorMessage(err, isUpdate ? 'Unable to update student.' : 'Unable to add student.')
      });
      return false;
    }
  };

  const handleEdit = (student) => {
    setEditing(student);
    setMessage({ type: 'info', text: `Editing student ID: ${student.studentId}` });
  };

  const handleCancel = () => {
    setEditing(null);
    setMessage(null);
  };

  const handleDelete = async (student) => {
    if (!window.confirm(`Are you sure you want to delete ${student.name}?`)) {
      return;
    }

    try {
      await deleteStudent(student.studentId);
      setMessage({ type: 'success', text: 'Student deleted successfully.' });
      await loadStudents();
    } catch (err) {
      setMessage({ type: 'error', text: getErrorMessage(err, 'Unable to delete student.') });
    }
  };

  return (
    <section>
      <div className="dashboard-heading">
        <div>
          <h1 data-testid="dashboard-heading">Dashboard</h1>
          <p>Welcome back, {user.name}. Here&apos;s your student overview.</p>
        </div>

        <div>
          <span className="role-badge" data-testid="role-badge">{user.designation}</span>
          <button type="button" className="btn btn-secondary" onClick={onLogout} data-testid="logout-button">
            Logout
          </button>
        </div>
      </div>

      <div className="stats">
        <div className="stat-card">
          <div className="stat-label">Total Students</div>
          <div className="stat-value" data-testid="students-count">{students.length}</div>
        </div>
        <div className="stat-card">
          <div className="stat-label">Your Role</div>
          <div className="stat-value small">{user.designation}</div>
        </div>
        <div className="stat-card">
          <div className="stat-label">Portal Status</div>
          <div className="stat-value small active">Active</div>
        </div>
      </div>

      <div className="card">
        <div className="section-heading">
          <div>
            <h2>Student Records</h2>
            <p className="card-subtitle">View and manage registered student information.</p>
          </div>
          <button type="button" className="btn btn-secondary" onClick={loadStudents}>
            ↻ Refresh Records
          </button>
        </div>

        {message && (
          <div className={`message ${message.type}`} role="status" data-testid="dashboard-message">
            {message.text}
          </div>
        )}

        <StudentList
          students={students}
          isTeacher={isTeacher}
          onEdit={handleEdit}
          onDelete={handleDelete}
        />
      </div>

      {/* Teacher-only create / update form */}
      {isTeacher && (
        <StudentForm student={editing} onSave={handleSave} onCancel={handleCancel} />
      )}
    </section>
  );
}
