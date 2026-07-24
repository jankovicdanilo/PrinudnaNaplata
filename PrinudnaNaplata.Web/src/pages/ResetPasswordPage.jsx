import { useState } from 'react';
import { useNavigate, useSearchParams } from 'react-router-dom';
import { API_URL } from '../api/client';
import { useBodyClass } from '../hooks/useBodyClass';

export default function ResetPasswordPage() {
  useBodyClass('login-body');
  const navigate = useNavigate();
  const [searchParams] = useSearchParams();
  const email = searchParams.get('email');
  const token = searchParams.get('token');

  const [password, setPassword] = useState('');
  const [confirm, setConfirm] = useState('');
  const [alert, setAlert] = useState(null);

  async function resetPassword() {
    if (!password || password !== confirm) {
      setAlert({ type: 'danger', message: 'Lozinke se ne podudaraju.' });
      return;
    }

    try {
      const res = await fetch(`${API_URL}/auth/resetPasswordWithToken`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email, token, newPassword: password }),
      });
      if (!res.ok) throw new Error();
      setAlert({ type: 'success', message: 'Lozinka promijenjena! Preusmjeravanje...' });
      setTimeout(() => navigate('/'), 2000);
    } catch {
      setAlert({ type: 'danger', message: 'Link je istekao ili je nevažeći.' });
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center">
      <div className="w-full max-w-[420px] rounded-xl bg-white p-4 shadow">
        <h5 className="mb-3 text-center">Nova lozinka</h5>
        {alert && <div className={`alert alert-${alert.type} mb-3`}>{alert.message}</div>}
        <div className="mb-3">
          <label className="form-label">Nova lozinka</label>
          <input
            type="password"
            className="form-control"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </div>
        <div className="mb-3">
          <label className="form-label">Potvrdi lozinku</label>
          <input
            type="password"
            className="form-control"
            value={confirm}
            onChange={(e) => setConfirm(e.target.value)}
          />
        </div>
        <button className="btn btn-primary w-full" onClick={resetPassword}>
          Promijeni lozinku
        </button>
      </div>
    </div>
  );
}
