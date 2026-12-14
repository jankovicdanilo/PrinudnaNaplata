import { useEffect, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import { API_URL, apiFetch } from '../api/client';
import { formatDate } from '../utils/format';
import { useBodyClass } from '../hooks/useBodyClass';
import Navbar from '../components/Navbar';
import TabBar from '../components/TabBar';
import DebtorCard from '../components/DebtorCard';
import DebtorFormDialog from '../components/DebtorFormDialog';
import LoadingOverlay from '../components/LoadingOverlay';

const TABS = [
  { key: 'osnovni', label: 'Osnovni podaci' },
  { key: 'clanovi', label: 'Članovi porodice' },
  { key: 'imovina', label: 'Vozilo i nekretnina' },
  { key: 'partije', label: 'Partije' },
  { key: 'kartica-dp', label: 'Kartica dužnik-povjerilac' },
  { key: 'kartica-pa', label: 'Kartica povjerilac-advokat' },
];

export default function DebtorPage() {
  useBodyClass('dark-body');
  const { id } = useParams();
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState('osnovni');
  const [duznik, setDuznik] = useState(null);
  const [partije, setPartije] = useState(null);
  const [loading, setLoading] = useState(true);
  const [showEditForm, setShowEditForm] = useState(false);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    apiFetch(`${API_URL}/debtor/${id}`).then((d) => {
      if (cancelled) return;
      if (!d) {
        navigate('/duznici');
        return;
      }
      setDuznik(d);
      setLoading(false);
    });
    apiFetch(`${API_URL}/case?DuznikID=${id}&PageSize=100`).then((result) => {
      if (cancelled) return;
      setPartije(result?.items ?? []);
    });
    return () => {
      cancelled = true;
    };
  }, [id, navigate]);

  if (!id) return <Navigate to="/duznici" replace />;

  return (
    <>
      <Navbar />
      <TabBar active="duznici" />

      <div className="page-content">
        <div className="partija-card">
          <ul className="nav-tabs-custom">
            {TABS.map((t) => (
              <li className="nav-item" key={t.key}>
                <button
                  className={`nav-link ${activeTab === t.key ? 'active' : ''}`}
                  onClick={() => setActiveTab(t.key)}
                >
                  {t.label}
                </button>
              </li>
            ))}
          </ul>

          <div className={`tab-pane ${activeTab === 'osnovni' ? 'active' : ''}`}>
            <div className="partija-header">
              <Link to="/duznici" className="back-btn">
                <i className="bi bi-arrow-left"></i> Nazad
              </Link>
              <div className="hdr-sep"></div>
              <div>
                <p className="partija-title">{duznik?.ime ?? 'Dužnik'}</p>
                <p className="partija-subtitle">
                  {duznik ? [duznik.adresa, duznik.mjesto].filter(Boolean).join(', ') : 'Učitavanje...'}
                </p>
              </div>
            </div>

            {duznik ? (
              <DebtorCard data={duznik} actions="edit" onEdit={() => setShowEditForm(true)} onDelete={() => {}} />
            ) : (
              <p className="small text-muted">Učitavanje...</p>
            )}
          </div>

          <div className={`tab-pane ${activeTab === 'clanovi' ? 'active' : ''}`}>
            <p className="small mt-2 text-muted">Članovi porodice — u razvoju.</p>
          </div>

          <div className={`tab-pane ${activeTab === 'imovina' ? 'active' : ''}`}>
            <p className="small mt-2 text-muted">Vozilo i nekretnina — u razvoju.</p>
          </div>

          <div className={`tab-pane ${activeTab === 'partije' ? 'active' : ''}`}>
            {partije === null && <p className="small text-muted">Učitavanje...</p>}
            {partije?.length === 0 && <p className="small text-muted">Nema partija.</p>}
            {partije && partije.length > 0 && (
              <table className="table dark-table">
                <colgroup>
                  <col style={{ width: '25%' }} />
                  <col style={{ width: '15%' }} />
                  <col style={{ width: '20%' }} />
                  <col style={{ width: '20%' }} />
                  <col style={{ width: '20%' }} />
                </colgroup>
                <thead>
                  <tr>
                    <th>Broj partije</th>
                    <th>I br.</th>
                    <th>Predato dana</th>
                    <th>Donijeto dana</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {partije.map((p) => (
                    <tr key={p.partijaID}>
                      <td>{p.brojPartije ?? ''}</td>
                      <td>{p.resenjeBroj ?? ''}</td>
                      <td>{formatDate(p.predatoDana)}</td>
                      <td>{formatDate(p.donetoDana)}</td>
                      <td>
                        <Link to={`/partije/${p.partijaID}`} className="btn-otvori">
                          Otvori
                        </Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>

          <div className={`tab-pane ${activeTab === 'kartica-dp' ? 'active' : ''}`}>
            <p className="small mt-2 text-muted">Kartica dužnik-povjerilac — u razvoju.</p>
          </div>

          <div className={`tab-pane ${activeTab === 'kartica-pa' ? 'active' : ''}`}>
            <p className="small mt-2 text-muted">Kartica povjerilac-advokat — u razvoju.</p>
          </div>
        </div>
      </div>

      <LoadingOverlay show={loading} />

      {showEditForm && (
        <DebtorFormDialog
          mode="edit"
          debtor={duznik}
          onClose={() => setShowEditForm(false)}
          onSaved={(updated) => {
            setDuznik(updated);
            setShowEditForm(false);
          }}
        />
      )}
    </>
  );
}
