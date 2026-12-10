import { useState } from 'react';
import { useNavigate, Link } from 'react-router-dom';
import { API_URL, setSession } from '../api/client';
import { useBodyClass } from '../hooks/useBodyClass';

export default function LoginPage() {
  useBodyClass('login-body');
  const navigate = useNavigate();
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [rememberMe, setRememberMe] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [error, setError] = useState('');

  async function handleLogin() {
    setError('');
    if (!API_URL) {
      setError('Greška pri povezivanju sa serverom');
      return;
    }
    try {
      const response = await fetch(`${API_URL}/auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ Username: username, Password: password, rememberMe }),
      });

      if (response.ok) {
        const data = await response.json();
        setSession(data.token, data.username, rememberMe);
        navigate('/duznici');
      } else {
        setError('Pogrešno korisničko ime ili lozinka');
      }
    } catch {
      setError('Greška pri povezivanju sa serverom');
    }
  }

  return (
    <div className="login-wrap">
      <div className="login-card">
        <div className="brand">
          <div className="brand-icon">
            <i className="bi bi-bank"></i>
          </div>
          <h1>Prinudna Naplata</h1>
          <p>Prijavite se na vaš nalog</p>
        </div>

        <div className="mb-3">
          <label className="form-label">Korisničko ime</label>
          <div className="input-wrap">
            <input
              type="text"
              className="form-control dark-input"
              placeholder="Unesite korisničko ime"
              value={username}
              onChange={(e) => setUsername(e.target.value)}
            />
            <i className="bi bi-person input-icon"></i>
          </div>
        </div>

        <div className="mb-3">
          <label className="form-label">Lozinka</label>
          <div className="input-wrap">
            <input
              type={showPassword ? 'text' : 'password'}
              className="form-control dark-input"
              placeholder="Unesite lozinku"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              onKeyDown={(e) => e.key === 'Enter' && handleLogin()}
            />
            <i
              className={`bi ${showPassword ? 'bi-eye-slash' : 'bi-eye'} input-icon`}
              style={{ cursor: 'pointer' }}
              onClick={() => setShowPassword((s) => !s)}
            ></i>
          </div>
        </div>

        <div className="mb-3 flex items-center justify-between">
          <div className="flex items-center gap-2">
            <input
              className="form-check-input"
              type="checkbox"
              id="rememberMe"
              checked={rememberMe}
              onChange={(e) => setRememberMe(e.target.checked)}
            />
            <label className="form-check-label text-muted small" htmlFor="rememberMe">
              Zapamti me
            </label>
          </div>
        </div>

        {error && <div className="alert alert-danger mb-3">{error}</div>}

        <button className="btn btn-primary w-full" onClick={handleLogin}>
          Prijavi se
        </button>

        <div className="mt-2 text-center">
          <Link to="/forgot-password">Zaboravili ste lozinku?</Link>
        </div>
      </div>
    </div>
  );
}
