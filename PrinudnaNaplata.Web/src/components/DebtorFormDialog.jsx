import { useState } from 'react';
import { API_URL, apiFetch } from '../api/client';

const emptyFormData = {
  zavedenKodPov: '',
  ime: '',
  mjesto: '',
  reon: '',
  adresa: '',
  prebivaliste: '',
  jmbg: '',
  regBroj: '',
  licniBroj: '',
  nepoznat: false,
  umro: false,
  penzioner: false,
  pravnoLice: false,
};

function toFormData(debtor) {
  if (!debtor) return emptyFormData;
  return {
    zavedenKodPov: debtor.zavedenKodPov ?? '',
    ime: debtor.ime ?? '',
    mjesto: debtor.mjesto ?? '',
    reon: debtor.reon ?? '',
    adresa: debtor.adresa ?? '',
    prebivaliste: debtor.prebivaliste ?? '',
    jmbg: debtor.jmbg ?? '',
    regBroj: debtor.regBroj ?? '',
    licniBroj: debtor.licniBroj ?? '',
    nepoznat: !!debtor.nepoznat,
    umro: !!debtor.umro,
    penzioner: !!debtor.penzioner,
    pravnoLice: !!debtor.pravnoLice,
  };
}

// The create/edit request is a full-object upsert, so fields this form has
// no UI for (employer link, vehicles, real estate, account numbers) must be
// carried forward from the loaded record on edit, or they'd be wiped to null.
function untouchedFields(debtor) {
  if (!debtor) return {};
  return {
    preduzeceId: debtor.preduzeceID ?? null,
    nekretnina: debtor.nekretnina ?? null,
    vozila: debtor.vozila ?? null,
    brojeviRacuna: debtor.brojeviRacuna ?? null,
  };
}

function Field({ id, label, value, onChange, required = false, invalid = false }) {
  return (
    <div className="filter-group">
      <label htmlFor={id}>
        {label}
        {required ? ' *' : ''}
      </label>
      <input
        id={id}
        type="text"
        className={`form-control dark-input ${invalid ? 'is-invalid' : ''}`}
        value={value}
        onChange={onChange}
        required={required}
      />
    </div>
  );
}

function Check({ id, label, checked, onChange }) {
  return (
    <div className="check-row">
      <input id={id} type="checkbox" checked={checked} onChange={onChange} />
      <label htmlFor={id}>{label}</label>
    </div>
  );
}

// mode: 'create' | 'edit'. For 'edit', `debtor` is the record being edited
// (its duznikID selects the PUT target and pre-fills the fields).
export default function DebtorFormDialog({ mode, debtor, onClose, onSaved }) {
  const [formData, setFormData] = useState(() => toFormData(debtor));
  const [error, setError] = useState(null);
  const [saving, setSaving] = useState(false);

  const update = (key) => (e) => setFormData((f) => ({ ...f, [key]: e.target.value }));
  const updateChecked = (key) => (e) => setFormData((f) => ({ ...f, [key]: e.target.checked }));

  async function handleSubmit(e) {
    e.preventDefault();
    setError(null);
    setSaving(true);

    const url = mode === 'edit' ? `${API_URL}/debtor/${debtor.duznikID}` : `${API_URL}/debtor`;
    const method = mode === 'edit' ? 'PUT' : 'POST';
    const payload = { ...formData, ...untouchedFields(mode === 'edit' ? debtor : null) };

    try {
      const result = await apiFetch(url, {
        method,
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
        throwOnError: true,
      });
      onSaved(result);
    } catch (err) {
      setError({ message: err.message, errorCode: err.errorCode });
    } finally {
      setSaving(false);
    }
  }

  const duplicateCode = error?.errorCode === 'DUPLICATE_CODE';

  return (
    <div className="modal-backdrop" onClick={onClose}>
      <div className="modal-dialog" onClick={(e) => e.stopPropagation()} role="dialog" aria-modal="true">
        <h3 className="modal-title">{mode === 'edit' ? 'Izmijeni dužnika' : 'Dodaj dužnika'}</h3>

        <form onSubmit={handleSubmit}>
          {error && (
            <div className="alert alert-danger mb-3" role="alert">
              {error.message}
            </div>
          )}

          <Field
            id="duznik-zavedenKodPov"
            label="Zaveden kod pov."
            value={formData.zavedenKodPov}
            onChange={update('zavedenKodPov')}
            required
            invalid={duplicateCode}
          />
          <Field id="duznik-ime" label="Ime" value={formData.ime} onChange={update('ime')} required />
          <Field id="duznik-mjesto" label="Mjesto" value={formData.mjesto} onChange={update('mjesto')} />
          <Field id="duznik-reon" label="Reon" value={formData.reon} onChange={update('reon')} />
          <Field id="duznik-adresa" label="Adresa" value={formData.adresa} onChange={update('adresa')} />
          <Field
            id="duznik-prebivaliste"
            label="Prebivalište"
            value={formData.prebivaliste}
            onChange={update('prebivaliste')}
          />
          <Field id="duznik-jmbg" label="JMBG" value={formData.jmbg} onChange={update('jmbg')} />
          <Field id="duznik-regBroj" label="Reg br." value={formData.regBroj} onChange={update('regBroj')} />
          <Field id="duznik-licniBroj" label="Lični broj" value={formData.licniBroj} onChange={update('licniBroj')} />

          <Check id="duznik-nepoznat" label="Nepoznat" checked={formData.nepoznat} onChange={updateChecked('nepoznat')} />
          <Check id="duznik-umro" label="Umro" checked={formData.umro} onChange={updateChecked('umro')} />
          <Check id="duznik-penzioner" label="Penzioner" checked={formData.penzioner} onChange={updateChecked('penzioner')} />
          <Check id="duznik-pravnoLice" label="Pravno lice" checked={formData.pravnoLice} onChange={updateChecked('pravnoLice')} />

          <div className="action-bar">
            <button type="submit" className="btn btn-primary" disabled={saving}>
              <i className="bi bi-check-lg"></i> {saving ? 'Čuvanje...' : 'Sačuvaj'}
            </button>
            <button type="button" className="btn btn-outline-secondary" onClick={onClose} disabled={saving}>
              <i className="bi bi-x"></i> Otkaži
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
