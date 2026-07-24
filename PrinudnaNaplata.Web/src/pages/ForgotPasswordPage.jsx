import { useState } from 'react';
import { Link } from 'react-router-dom';
import { API_URL } from '../api/client';
import { useBodyClass } from '../hooks/useBodyClass';

export default function ForgotPasswordPage() {
  useBodyClass('login-body');
  const [email, setEmail] = useState('');
  const [alert, setAlert] = useState(null); // { type, message }

  async function sendReset() {
    const trimmed = email.trim();
    if (!trimmed) {
      setAlert({ type: 'danger', message: 'Unesite email adresu.' });
      return;
    }

    try {
      const res = await fetch(`${API_URL}/auth/forgotPassword`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ email: trimmed }),
      });
      if (!res.ok) throw new Error();
      setAlert({ type: 'success', message: 'Ako email postoji, link za reset je poslan.' });
    } catch {
      setAlert({ type: 'danger', message: 'Greška. Pokušajte ponovo.' });
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center">
      <div className="w-full max-w-[420px] rounded-xl bg-white p-4 shadow">
        <h5 className="mb-3 text-center">Zaboravljena lozinka</h5>
        {alert && <div className={`alert alert-${alert.type} mb-3`}>{alert.message}</div>}
        <div className="mb-3">
          <label className="form-label">Email adresa</label>
          <input
            type="email"
            className="form-control"
            placeholder="vas@email.com"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </div>
        <button className="btn btn-primary w-full" onClick={sendReset}>
          Pošalji link
        </button>
        <div className="mt-3 text-center">
          <Link to="/">← Nazad na prijavu</Link>
        </div>
      </div>
    </div>
  );
}
