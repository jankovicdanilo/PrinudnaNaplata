import { Link } from 'react-router-dom';

export default function TabBar({ active }) {
  return (
    <div className="tab-bar">
      <Link to="/partije" className={`tab-link ${active === 'partije' ? 'active' : ''}`}>
        Partije
      </Link>
      <Link to="/duznici" className={`tab-link ${active === 'duznici' ? 'active' : ''}`}>
        Dužnici
      </Link>
      <a href="#" className="tab-link">
        Šifrarnici
      </a>
    </div>
  );
}
