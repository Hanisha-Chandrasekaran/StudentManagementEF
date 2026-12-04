import Login from './Login';
import Register from './Register';

export default function AuthPage({ onLogin, notice }) {
  return (
    <section>
      <div className="welcome">
        <h1>Welcome to Student Portal</h1>
        <p>Manage student information through one simple platform.</p>
      </div>

      {notice && (
        <div className="message info" role="status" data-testid="logout-notice">
          {notice}
        </div>
      )}

      <div className="auth-layout">
        <Register />
        <Login onLogin={onLogin} />
      </div>
    </section>
  );
}
