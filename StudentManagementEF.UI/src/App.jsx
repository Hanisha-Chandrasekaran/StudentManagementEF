import { useState } from 'react';
import AuthPage from './components/AuthPage';
import Dashboard from './components/Dashboard';
import { getSession, logout } from './services/authService';

export default function App() {
  const [user, setUser] = useState(() => getSession());
  const [notice, setNotice] = useState('');

  const handleLogin = (session) => {
    setNotice('');
    setUser(session);
  };

  const handleLogout = () => {
    logout();
    setUser(null);
    setNotice('You have logged out.');
  };

  return (
    <>
      <header className="topbar">
        <div className="brand">
          <div className="brand-icon">✦</div>
          <span>Student Portal</span>
        </div>
        <div className="top-label">Student Management System</div>
      </header>

      <main className="page">
        {user ? (
          <Dashboard user={user} onLogout={handleLogout} />
        ) : (
          <AuthPage onLogin={handleLogin} notice={notice} />
        )}
      </main>

      <footer className="footer">Student Portal · Student Management System</footer>
    </>
  );
}
