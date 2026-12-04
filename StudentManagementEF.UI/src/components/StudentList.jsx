export default function StudentList({ students, isTeacher, onEdit, onDelete }) {
  return (
    <div className="table-wrap">
      <table data-testid="student-table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Name</th>
            <th>Age</th>
            <th>Email</th>
            <th>Course</th>
            {isTeacher && <th>Actions</th>}
          </tr>
        </thead>

        <tbody>
          {students.map((s) => (
            <tr key={s.studentId} data-testid="student-row">
              <td>{s.studentId}</td>
              <td className="student-name">{s.name}</td>
              <td>{s.age}</td>
              <td>{s.email}</td>
              <td>{s.course}</td>

              {isTeacher && (
                <td className="table-actions">
                  <button
                    type="button"
                    className="btn btn-secondary"
                    data-testid="edit-button"
                    onClick={() => onEdit(s)}
                  >
                    Edit
                  </button>
                  <button
                    type="button"
                    className="btn btn-danger"
                    data-testid="delete-button"
                    onClick={() => onDelete(s)}
                  >
                    Delete
                  </button>
                </td>
              )}
            </tr>
          ))}

          {students.length === 0 && (
            <tr>
              <td colSpan={isTeacher ? 6 : 5} className="empty-state">
                No student records available.
              </td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
}
