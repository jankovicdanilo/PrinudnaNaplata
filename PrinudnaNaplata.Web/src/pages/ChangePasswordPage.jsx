import { useState } from 'react';
import { API_URL, getToken } from '../api/client';
import { useBodyClass } from '../hooks/useBodyClass';
import Navbar from '../components/Navbar';
import TabBar from '../components/TabBar';

function PasswordField({ label, value, onChange }) {
  const [visible, setVisible] = useState(false);
  return (
    <div className="filter-group">
      <label className="filter-label">{label}</label>
      <div className="input-group">
        <input
          type={visible ? 'text' : 'password'}
          className="form-control dark-input"
          value={value}
          onChange={(e) => onChange(e.target.value)}
        />
        <button className="btn btn-outline-secondary" type="button" onClick={() => setVisible((v) => !v)}>
          <i className={`bi ${visible ? 'bi-eye-slash' : 'bi-eye'}`}></i>
        </button>
      </div>
    </div>
  );
}

export default function ChangePasswordPage() {
  useBodyClass('dark-body');
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [error, setError] = useState('');
  const [success, setSuccess] = useState(false);

  async function handleSave() {
    setError('');
    setSuccess(false);

    if (!currentPassword || !newPassword || !confirmPassword) {
      setError('Sva polja su obavezna.');
      return;
    }
    if (newPassword !== confirmPassword) {
      setError('Nova lozinka i potvrda se ne poklapaju.');
      return;
    }
    if (newPassword.length < 6) {
      setError('Nova lozinka mora imati najmanje 6 karaktera.');
      return;
    }

    try {
      const response = await fetch(`${API_URL}/auth/changePassword`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
          Authorization: `Bearer ${getToken()}`,
        },
        credentials: 'include',
        body: JSON.stringify({ currentPassword, newPassword }),
      });

      if (response.status === 401) {
        window.location.href = '/';
        return;
      }

      const data = await response.json();

      if (!response.ok) {
        setError(data.message || 'Greška pri promjeni lozinke.');
        return;
      }

      setSuccess(true);
      setCurrentPassword('');
      setNewPassword('');
      setConfirmPassword('');
    } catch {
      setError('Greška pri povezivanju sa serverom.');
    }
  }

  return (
    <>
      <Navbar />
      <TabBar />

      <div className="page-content flex items-start justify-center pt-5">
        <div className="results-card" style={{ maxWidth: 420, width: '100%' }}>
          <h5 className="mb-4">Promjena lozinke</h5>

          <PasswordField label="Trenutna lozinka" value={currentPassword} onChange={setCurrentPassword} />
          <PasswordField label="Nova lozinka" value={newPassword} onChange={setNewPassword} />
          <PasswordField label="Potvrdi novu lozinku" value={confirmPassword} onChange={setConfirmPassword} />

          {error && <div className="alert alert-danger mt-3">{error}</div>}
          {success && <div className="alert alert-success mt-3">Lozinka uspješno promijenjena.</div>}

          <div className="mt-4 flex gap-2">
            <button className="btn btn-primary flex-1" onClick={handleSave}>
              <i className="bi bi-check-lg"></i> Sačuvaj
            </button>
            <button className="btn btn-outline-secondary flex-1" onClick={() => history.back()}>
              Odustani
            </button>
          </div>
        </div>
      </div>
    </>
  );
}
