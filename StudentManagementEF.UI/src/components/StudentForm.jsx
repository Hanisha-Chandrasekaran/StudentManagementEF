import { useEffect, useState } from 'react';

const emptyForm = { name: '', age: '', email: '', course: '' };

export default function StudentForm({ student, onSave, onCancel }) {
  const [form, setForm] = useState(emptyForm);
  const isEditing = Boolean(student);

  // Load the selected student into the form (or clear it)
  useEffect(() => {
    setForm(
      student
        ? { name: student.name, age: String(student.age), email: student.email, course: student.course }
        : emptyForm
    );
  }, [student]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm((prev) => ({ ...prev, [name]: value }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();

    const payload = {
      name: form.name.trim(),
      age: Number(form.age),
      email: form.email.trim(),
      course: form.course.trim()
    };

    if (isEditing) {
      payload.studentId = student.studentId;
    }

    const saved = await onSave(payload);

    if (saved && !isEditing) {
      setForm(emptyForm);
    }
  };

  return (
    <div className="card form-card" data-testid="student-form">
      <div className="section-heading">
        <div>
          <h2>{isEditing ? 'Update Student' : 'Add New Student'}</h2>
          <p className="card-subtitle">Enter the student details below.</p>
        </div>
      </div>

      <form onSubmit={handleSubmit}>
        <div className="form-grid">
          <div className="field">
            <label htmlFor="form-name">Student Name</label>
            <input
              id="form-name"
              type="text"
              name="name"
              placeholder="Enter student name"
              value={form.name}
              onChange={handleChange}
              data-testid="form-name"
              required
            />
          </div>

          <div className="field">
            <label htmlFor="form-age">Age</label>
            <input
              id="form-age"
              type="number"
              name="age"
              placeholder="Enter age"
              min="1"
              value={form.age}
              onChange={handleChange}
              data-testid="form-age"
              required
            />
          </div>

          <div className="field">
            <label htmlFor="form-email">Email Address</label>
            <input
              id="form-email"
              type="email"
              name="email"
              placeholder="Enter email address"
              value={form.email}
              onChange={handleChange}
              data-testid="form-email"
              required
            />
          </div>

          <div className="field">
            <label htmlFor="form-course">Course</label>
            <input
              id="form-course"
              type="text"
              name="course"
              placeholder="Enter course name"
              value={form.course}
              onChange={handleChange}
              data-testid="form-course"
              required
            />
          </div>
        </div>

        <div className="form-buttons">
          <button type="submit" className="btn btn-primary" data-testid="form-submit">
            {isEditing ? 'Update Student' : 'Add Student'}
          </button>

          {isEditing && (
            <button type="button" className="btn btn-secondary" data-testid="form-cancel" onClick={onCancel}>
              Cancel
            </button>
          )}
        </div>
      </form>
    </div>
  );
}
