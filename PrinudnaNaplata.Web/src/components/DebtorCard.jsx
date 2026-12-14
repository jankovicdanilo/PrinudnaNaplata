import { Link } from 'react-router-dom';

function Row({ label, value }) {
  return (
    <div className="dk-row">
      <span className="dk-label">{label}</span>
      <span className="dk-value">{value ?? ''}</span>
    </div>
  );
}

function CheckRow({ label, value }) {
  return (
    <div className="dk-row">
      <span className="dk-label">{label}</span>
      <span className="dk-value">
        <span className={`dk-check ${value ? 'checked' : ''}`}></span>
      </span>
    </div>
  );
}

// actions: 'edit' | 'nova-partija' | undefined
export default function DebtorCard({ data, actions, onEdit, onDelete }) {
  return (
    <div className="dk-card">
      <Row label="ID" value={data.duznikID} />
      <Row label="Zaveden kod pov." value={data.zavedenKodPov} />
      <Row label="Ime" value={data.ime} />
      <Row label="Mjesto" value={data.mjesto} />
      <Row label="Reon" value={data.reon} />
      <Row label="Adresa" value={data.adresa} />
      <Row label="Prebivalište" value={data.prebivaliste} />
      <Row label="JMBG" value={data.jmbg} />
      <Row label="Reg br." value={data.regBroj} />
      <Row label="Lični broj" value={data.licniBroj} />
      <Row label="Zaposlen kod" value={data.zaposlenKod} />
      <CheckRow label="Nepoznat" value={data.nepoznat} />
      <CheckRow label="Umro" value={data.umro} />
      <CheckRow label="Penzioner" value={data.penzioner} />
      <CheckRow label="Pravno lice" value={data.pravnoLice} />

      {actions === 'edit' && (
        <div className="dk-actions">
          <button className="btn btn-primary btn-sm" onClick={onEdit}>
            <i className="bi bi-pencil"></i> Izmijeni
          </button>
          <button className="btn btn-outline-danger btn-sm" onClick={onDelete}>
            <i className="bi bi-trash"></i> Obriši
          </button>
        </div>
      )}

      {actions === 'nova-partija' && (
        <div className="dk-actions">
          <Link to={`/duznici/${data.duznikID}`} className="btn btn-outline-secondary btn-sm">
            <i className="bi bi-plus"></i> Nova partija
          </Link>
        </div>
      )}
    </div>
  );
}
