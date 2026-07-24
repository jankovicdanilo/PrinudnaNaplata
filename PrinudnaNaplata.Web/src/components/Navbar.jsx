import { Link, useNavigate } from 'react-router-dom';
import Dropdown from './Dropdown';
import { useKlijent } from '../hooks/useKlijent';

export default function Navbar({ onKlijentChange }) {
  const navigate = useNavigate();
  const { klijenti, selected, setSelected } = useKlijent(onKlijentChange);
  const username = localStorage.getItem('username') ?? '';

  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    localStorage.removeItem('selectedKlijent');
    navigate('/');
  }

  return (
    <nav className="navbar-custom">
      <div className="container-fluid flex items-center px-4">
        <div style={{ flex: 1 }}></div>
        <span className="navbar-brand mb-0 fw-500">Prinudna Naplata</span>
        <div style={{ flex: 1, display: 'flex', justifyContent: 'flex-end', alignItems: 'center', gap: 12 }}>
          <select
            className="form-select form-select-sm dark-input"
            style={{ width: 'auto' }}
            value={selected}
            onChange={(e) => setSelected(e.target.value)}
          >
            <option value="0">Svi klijenti</option>
            {klijenti.map((k) => (
              <option key={k.klijentID} value={k.klijentID}>
                {k.naziv}
              </option>
            ))}
          </select>

          <Dropdown trigger={username}>
            <li>
              <Link
                to="/promjena-lozinke"
                className="flex items-center gap-2 px-3 py-1 text-slate-700 no-underline hover:bg-slate-100"
              >
                <i className="bi bi-key"></i> Promjena lozinke
              </Link>
            </li>
          </Dropdown>

          <button className="btn btn-outline-light btn-sm" onClick={logout}>
            <i className="bi bi-box-arrow-right"></i> Odjava
          </button>
        </div>
      </div>
    </nav>
  );
}
