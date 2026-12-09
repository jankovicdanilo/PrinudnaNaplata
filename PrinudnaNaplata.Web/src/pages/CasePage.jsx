import { useEffect, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import {API_URL, apiFetch, getToken} from '../api/client';
import { useBodyClass } from '../hooks/useBodyClass';
import { useToast } from '../hooks/useToast';
import Navbar from '../components/Navbar';
import TabBar from '../components/TabBar';
import DebtorCard from '../components/DebtorCard';
import LoadingOverlay from '../components/LoadingOverlay';
import Toast from '../components/Toast';

function numOrNull(v) {
  return v !== '' && v != null ? parseFloat(v) : null;
}

function trimDate(v) {
  return v ? v.substring(0, 10) : '';
}

function mapResponseToFormData(p) {
  return {
    brojPartije: p.brojPartije ?? '',
    resenjeBroj: p.resenjeBroj ?? '',
    iVb: p.iVb ?? '',
    pb: p.pb ?? '',
    malBroj: p.malBroj ?? '',
    napomena: p.napomena ?? '',
    sudID: p.sudID ?? '',
    sud1ID: p.sud1ID ?? '',
    dugOd: trimDate(p.dugOd),
    dugDo: trimDate(p.dugDo),
    predatoDana: trimDate(p.predatoDana),
    donetoDana: trimDate(p.donetoDana),
    izvrsnoDana: trimDate(p.izvrsnoDana),
    odlaganjeDo: trimDate(p.odlaganjeDo),
    izvrsnoResenjeDatum: trimDate(p.izvrsnoResenjeDatum),
    prvostepenaPresudaDatum: trimDate(p.prvostepenaPresudaDatum),
    drugostepenaPresudaDatum: trimDate(p.drugostepenaPresudaDatum),
    hipotekaDatum: trimDate(p.hipotekaDatum),
    predlPokrImPredDana: trimDate(p.predlPokrImPredDana),
    predlPokrImDonDana: trimDate(p.predlPokrImDonDana),
    predlNepImPredDana: trimDate(p.predlNepImPredDana),
    predlNepImDonDana: trimDate(p.predlNepImDonDana),
    iznosDuga: p.iznosDuga ?? '',
    advTarifa: p.advTarifa ?? '',
    sudskeTakse: p.sudskeTakse ?? '',
    trenutniDug: p.trenutniDug ?? '',
    platioIznos: p.platioIznos ?? '',
    iznosPoPrigovoru: p.iznosPoPrigovoru ?? '',
    atPoPrigovoru: p.atPoPrigovoru ?? '',
    taksaPoPrigovoru: p.taksaPoPrigovoru ?? '',
    dodatniAT: p.dodatniAT ?? '',
    fakturisanoProcenat: p.fakturisanoProcenat ?? '',
    javnaObjava: !!p.javnaObjava,
    odlaganje: !!p.odlaganje,
    odbacen: !!p.odbacen,
    odbijen: !!p.odbijen,
    prekinut: !!p.prekinut,
    obustavljen: !!p.obustavljen,
    prigovor: !!p.prigovor,
    prigovorUsvojen: !!p.prigovorUsvojen,
    prigovorOdbijen: !!p.prigovorOdbijen,
    prigovorOdbacen: !!p.prigovorOdbacen,
    popis: !!p.popis,
    procena: !!p.procena,
    prodaja: !!p.prodaja,
    zakljucena: !!p.zakljucena,
    nemaPokretneImovine: !!p.nemaPokretneImovine,
    izvrsnoResenjeSuda: !!p.izvrsnoResenjeSuda,
    poravnanje: !!p.poravnanje,
    prvostepenaPresuda: !!p.prvostepenaPresuda,
    zalba: !!p.zalba,
    drugostepenaPresuda: !!p.drugostepenaPresuda,
    izvrsenjePoPresudi: !!p.izvrsenjePoPresudi,
    zakljucakNalog: !!p.zakljucakNalog,
    zakljucakNalogNisuPostupili: !!p.zakljucakNalogNisuPostupili,
    mrtav: !!p.mrtav,
    predlPokrImovina: !!p.predlPokrImovina,
    predlNepokImovina: !!p.predlNepokImovina,
    hipoteka: !!p.hipoteka,
    fakturisano: !!p.fakturisano,
    fakturisati: !!p.fakturisati,
    neFakturisati: !!p.neFakturisati,
    dodatnoFakturisati: !!p.dodatnoFakturisati,
  };
}

function recalcTrenutniDug(f) {
  const osn = numOrNull(f.iznosPoPrigovoru) ?? numOrNull(f.iznosDuga) ?? 0;
  const adv = numOrNull(f.atPoPrigovoru) ?? numOrNull(f.advTarifa) ?? 0;
  const sud = numOrNull(f.taksaPoPrigovoru) ?? numOrNull(f.sudskeTakse) ?? 0;
  return (osn + adv + sud).toFixed(2);
}

// Fields not represented anywhere in this form's UI. They're always sent
// as null/false on save, matching the original page's behavior exactly
// (its generic id-based read/write never touched these).
const PHANTOM_FIELDS = {
  primioDana: null,
  poravnanjeDatum: null,
  ipvBroj: null,
  rBroj: null,
  spojenUIBroj: null,
  procenatUspjeha: null,
  uplatio: false,
  platio: false,
  platioOsnovniDug: false,
  fakturisatiSaPDV: false,
  storniran: false,
  dostavaUredna: false,
  poslatNaBlagajnu: false,
};

function handleDateClick(e) {
  try {
    e.target.showPicker?.();
  } catch {
    /* not supported */
  }
}

function Field({ label, value, onChange, type = 'text', indent = false }) {
  return (
    <div className={`field-row ${indent ? 'indent' : ''}`}>
      <span className="fl">{label}</span>
      <input
        type={type}
        step={type === 'number' ? '0.01' : undefined}
        value={value ?? ''}
        onChange={onChange}
        onClick={type === 'date' ? handleDateClick : undefined}
      />
    </div>
  );
}

function Check({ label, checked, onChange, indent = false }) {
  return (
    <div className="check-row" style={indent ? { paddingLeft: 18 } : undefined}>
      <input type="checkbox" checked={!!checked} onChange={onChange} />
      <label>{label}</label>
    </div>
  );
}

export default function CasePage() {
  useBodyClass('dark-body');
  const { id } = useParams();
  const navigate = useNavigate();

  const [formData, setFormData] = useState(null);
  const [originalCase, setOriginalCase] = useState(null);
  const [caseMeta, setCaseMeta] = useState({ duznikID: 0, klijentID: 0 });
  const [duznik, setDuznik] = useState(null);
  const [sudovi, setSudovi] = useState([]);
  const [loading, setLoading] = useState(true);
  const [activeTab, setActiveTab] = useState('osnovni');
  const [toast, showToast] = useToast();
  const [templates, setTemplates] = useState([]);
  const [selectedTemplate, setSelectedTemplate] = useState('');
  const [printing, setPrinting] = useState(false);

  useEffect(() => {
    apiFetch(`${API_URL}/court`).then((data) => {
      if (data) setSudovi(data);
    });
  }, []);

  useEffect(() => {
    let cancelled = false;
    setLoading(true);
    apiFetch(`${API_URL}/case/${id}`).then((p) => {
      if (cancelled) return;
      if (!p) {
        navigate('/partije');
        return;
      }
      setCaseMeta({ duznikID: p.duznikID, klijentID: p.klijentID });
      setOriginalCase(p);
      setFormData(mapResponseToFormData(p));
      setLoading(false);

      apiFetch(`${API_URL}/debtor/${p.duznikID}`).then((d) => {
        if (!cancelled && d) setDuznik(d);
      });
    });
    return () => {
      cancelled = true;
    };
  }, [id, navigate]);

    // --- load available print templates once we know the client ---
    useEffect(() => {
        if(!caseMeta.klijentID) return;
        apiFetch(`${API_URL}/case/${id}/print-templates?clientId=${caseMeta.klijentID}`).then(data =>{
                if(data){
                    setTemplates(data);
                    if(data.length > 0){
                        setSelectedTemplate(data[0]);
                    }
                }
            }
        )
    }, [caseMeta.klijentID, id]);

  if (!id) return <Navigate to="/partije" replace />;

  const update = (key) => (e) => setFormData((f) => ({ ...f, [key]: e.target.value }));
  const updateChecked = (key) => (e) => setFormData((f) => ({ ...f, [key]: e.target.checked }));
  const updateAmount = (key) => (e) => {
    const value = e.target.value;
    setFormData((f) => {
      const next = { ...f, [key]: value };
      next.trenutniDug = recalcTrenutniDug(next);
      return next;
    });
  };

  function handleCancel() {
    if (!originalCase) return;
    const base = mapResponseToFormData(originalCase);
    base.trenutniDug = recalcTrenutniDug(base);
    setFormData(base);
  }

  async function handleSave() {
    setLoading(true);
    const payload = {
      partijaID: parseInt(id, 10),
      duznikID: caseMeta.duznikID,
      klijentID: caseMeta.klijentID,
      ...formData,
      sudID: formData.sudID ? parseInt(formData.sudID, 10) : null,
      sud1ID: formData.sud1ID ? parseInt(formData.sud1ID, 10) : null,
      dugOd: formData.dugOd || null,
      dugDo: formData.dugDo || null,
      predatoDana: formData.predatoDana || null,
      donetoDana: formData.donetoDana || null,
      izvrsnoDana: formData.izvrsnoDana || null,
      odlaganjeDo: formData.odlaganjeDo || null,
      izvrsnoResenjeDatum: formData.izvrsnoResenjeDatum || null,
      prvostepenaPresudaDatum: formData.prvostepenaPresudaDatum || null,
      drugostepenaPresudaDatum: formData.drugostepenaPresudaDatum || null,
      hipotekaDatum: formData.hipotekaDatum || null,
      predlPokrImPredDana: formData.predlPokrImPredDana || null,
      predlPokrImDonDana: formData.predlPokrImDonDana || null,
      predlNepImPredDana: formData.predlNepImPredDana || null,
      predlNepImDonDana: formData.predlNepImDonDana || null,
      iznosDuga: numOrNull(formData.iznosDuga),
      advTarifa: numOrNull(formData.advTarifa),
      sudskeTakse: numOrNull(formData.sudskeTakse),
      trenutniDug: numOrNull(formData.trenutniDug),
      platioIznos: numOrNull(formData.platioIznos),
      iznosPoPrigovoru: numOrNull(formData.iznosPoPrigovoru),
      atPoPrigovoru: numOrNull(formData.atPoPrigovoru),
      taksaPoPrigovoru: numOrNull(formData.taksaPoPrigovoru),
      dodatniAT: numOrNull(formData.dodatniAT),
      fakturisanoProcenat: numOrNull(formData.fakturisanoProcenat),
      napomena: formData.napomena || null,
      brojPartije: formData.brojPartije || null,
      resenjeBroj: formData.resenjeBroj || null,
      iVb: formData.iVb || null,
      pb: formData.pb || null,
      malBroj: formData.malBroj || null,
      ...PHANTOM_FIELDS,
    };

    try {
      const result = await apiFetch(`${API_URL}/case`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(payload),
      });
      if (result !== null) {
        showToast('success');
        sessionStorage.setItem('partijeStale', '1');
      } else {
        showToast('error');
      }
    } catch {
      showToast('error');
    } finally {
      setLoading(false);
    }
  }

  async function handlePrint() {
  if(!selectedTemplate) return;
    setPrinting(true);
    try{
        const response = await fetch(
            `${API_URL}/case/${id}/print?clientId=${caseMeta.klijentID}&template=${encodeURIComponent(selectedTemplate)}`,
            {
                headers: {
                    Authorization: `Bearer ${getToken()}`,
                },
                credentials: 'include',
            }
        );
        if(!response.ok) {
            showToast('error');
            return;
        }

        const blob = await response.blob();

        // Try to pull the real filename the backend generated
        // (Content-Disposition: attachment; filename="...")
        const disposition = response.headers.get('Content-Disposition');
        let fileName = selectedTemplate;
        if(disposition){
            const match = disposition.match(/filename="?([^"]+)"?/);
            if(match){
                fileName = match[1];
            }
        }

        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = fileName;
        document.body.appendChild(link);
        link.click();
        link.remove();
        window.URL.revokeObjectURL(url);
    } catch{
        showToast('error');
    } finally{
        setPrinting(false);
    }
}

  const headerTitle = formData ? (formData.brojPartije ? `Partija ${formData.brojPartije}` : 'Partija') : 'Partija';
  const headerSubtitle = originalCase?.duznikIme ?? '';

  return (
    <>
      <Navbar />
      <TabBar active="partije" />

      <div className="page-content">
        <div className="partija-card">
          <ul className="nav-tabs-custom">
            <li className="nav-item">
              <button className={`nav-link ${activeTab === 'osnovni' ? 'active' : ''}`} onClick={() => setActiveTab('osnovni')}>
                Osnovni podaci
              </button>
            </li>
            <li className="nav-item">
              <button className={`nav-link ${activeTab === 'duznik' ? 'active' : ''}`} onClick={() => setActiveTab('duznik')}>
                Podaci o dužniku
              </button>
            </li>
            <li className="nav-item">
              <button className={`nav-link ${activeTab === 'fajlovi' ? 'active' : ''}`} onClick={() => setActiveTab('fajlovi')}>
                Vezani fajlovi
              </button>
            </li>
          </ul>

          <div className={`tab-pane ${activeTab === 'osnovni' ? 'active' : ''}`}>
            <div className="partija-header">
              <Link to="/partije" className="back-btn">
                <i className="bi bi-arrow-left"></i> Nazad
              </Link>
              <div className="hdr-sep"></div>
              <div>
                <p className="partija-title">{headerTitle}</p>
                <p className="partija-subtitle">{formData ? headerSubtitle : 'Učitavanje...'}</p>
              </div>
            </div>

              {templates.length > 0 && (
                  <div className="print-bar">
                      <span className="fl">Štampaj templejt:</span>
                      <select value={selectedTemplate} onChange={(e) => setSelectedTemplate(e.target.value)}>
                          {templates.map((t) => (
                              <option key={t} value={t}>
                                  {t}
                              </option>
                          ))}
                      </select>
                      <button className="btn btn-outline-secondary" onClick={handlePrint} disabled={printing}>
                          <i className="bi bi-printer"></i> {printing ? 'Štampanje...' : 'Štampaj'}
                      </button>
                  </div>
              )}

            {duznik && (
              <div className="dk-info-bar show">
                <i className="bi bi-person" style={{ color: '#94a3b8', fontSize: 13 }}></i>
                <span className="dk-info-name">{duznik.ime ?? ''}</span>
                <span className="dk-info-sep">—</span>
                <span className="dk-info-addr">{[duznik.adresa, duznik.mjesto].filter(Boolean).join(', ')}</span>
              </div>
            )}

            {formData && (
              <>
                <div className="partija-columns">
                  {/* Col 1: Identifikacija + Iznosi */}
                  <div className="col-data">
                    <Field label="Broj partije" value={formData.brojPartije} onChange={update('brojPartije')} />
                    <Field label="I br." value={formData.resenjeBroj} onChange={update('resenjeBroj')} />
                    <Field label="IV br." value={formData.iVb} onChange={update('iVb')} />
                    <Field label="P br." value={formData.pb} onChange={update('pb')} />
                    <Field label="Mal br." value={formData.malBroj} onChange={update('malBroj')} />

                    <div className="col-div"></div>

                    <div className="field-row">
                      <span className="fl">Izvršni organ</span>
                      <select value={formData.sudID} onChange={update('sudID')}>
                        <option value="">—</option>
                        {sudovi.map((s) => (
                          <option key={s.sudID} value={s.sudID}>
                            {s.naziv}
                          </option>
                        ))}
                      </select>
                    </div>
                    <div className="field-row">
                      <span className="fl">Parnični organ</span>
                      <select value={formData.sud1ID} onChange={update('sud1ID')}>
                        <option value="">—</option>
                        {sudovi.map((s) => (
                          <option key={s.sudID} value={s.sudID}>
                            {s.naziv}
                          </option>
                        ))}
                      </select>
                    </div>
                    <div className="field-row">
                      <span className="fl"></span>
                      <a href="#" className="dodaj-novi-link">
                        + Dodaj novi...
                      </a>
                    </div>

                    <div className="col-div"></div>

                    <Field label="Dug od" type="date" value={formData.dugOd} onChange={update('dugOd')} />
                    <Field label="Dug do" type="date" value={formData.dugDo} onChange={update('dugDo')} />
                    <Field label="Predato dana" type="date" value={formData.predatoDana} onChange={update('predatoDana')} />
                    <Field label="Donijeto dana" type="date" value={formData.donetoDana} onChange={update('donetoDana')} />

                    <div className="col-div"></div>

                    <div className="amount-row">
                      <span className="fl">Osn. dug</span>
                      <input className="amount-main" type="number" step="0.01" value={formData.iznosDuga} onChange={updateAmount('iznosDuga')} />
                      <span className="fl-sub">Po prig.</span>
                      <input className="amount-small" type="number" step="0.01" value={formData.iznosPoPrigovoru} onChange={updateAmount('iznosPoPrigovoru')} />
                    </div>
                    <div className="amount-row">
                      <span className="fl">Adv. tarifa</span>
                      <input className="amount-main" type="number" step="0.01" value={formData.advTarifa} onChange={updateAmount('advTarifa')} />
                      <span className="fl-sub">Po prig.</span>
                      <input className="amount-small" type="number" step="0.01" value={formData.atPoPrigovoru} onChange={updateAmount('atPoPrigovoru')} />
                    </div>
                    <div className="amount-row">
                      <span className="fl">Sud. takse</span>
                      <input className="amount-main" type="number" step="0.01" value={formData.sudskeTakse} onChange={updateAmount('sudskeTakse')} />
                      <span className="fl-sub">Po prig.</span>
                      <input className="amount-small" type="number" step="0.01" value={formData.taksaPoPrigovoru} onChange={updateAmount('taksaPoPrigovoru')} />
                    </div>
                    <Field label="Dodatni AT" type="number" value={formData.dodatniAT} onChange={update('dodatniAT')} />
                    <div className="field-row">
                      <span className="fl">Ukupno dug</span>
                      <input type="number" step="0.01" value={formData.trenutniDug} readOnly tabIndex={-1} />
                    </div>
                  </div>

                  {/* Col 2: Status (grupa 1) */}
                  <div className="col-data">
                    <Check label="Javna objava" checked={formData.javnaObjava} onChange={updateChecked('javnaObjava')} />
                    <Check label="Odlaganje" checked={formData.odlaganje} onChange={updateChecked('odlaganje')} />
                    <Field label="Odlaganje do" type="date" value={formData.odlaganjeDo} onChange={update('odlaganjeDo')} indent />

                    <div className="col-div"></div>

                    <Check label="Predlog odbačen" checked={formData.odbacen} onChange={updateChecked('odbacen')} />
                    <Check label="Predlog odbijen" checked={formData.odbijen} onChange={updateChecked('odbijen')} />
                    <Check label="Prekinut" checked={formData.prekinut} onChange={updateChecked('prekinut')} />
                    <Check label="Obustavljen" checked={formData.obustavljen} onChange={updateChecked('obustavljen')} />

                    <div className="col-div"></div>

                    <Check label="Prigovor" checked={formData.prigovor} onChange={updateChecked('prigovor')} />
                    <Check label="Prigovor usvojen" checked={formData.prigovorUsvojen} onChange={updateChecked('prigovorUsvojen')} />
                    <Check label="Prigovor odbijen" checked={formData.prigovorOdbijen} onChange={updateChecked('prigovorOdbijen')} />
                    <Check label="Prigovor odbačen" checked={formData.prigovorOdbacen} onChange={updateChecked('prigovorOdbacen')} />

                    <div className="col-div"></div>

                    <Check label="Fakturisano povjeriocu" checked={formData.fakturisano} onChange={updateChecked('fakturisano')} />
                    <Field label="Fakt. %" type="number" value={formData.fakturisanoProcenat} onChange={update('fakturisanoProcenat')} indent />

                    <div className="col-div"></div>

                    <Check label="Popis" checked={formData.popis} onChange={updateChecked('popis')} />
                    <Check label="Procjena" checked={formData.procena} onChange={updateChecked('procena')} />
                    <Check label="Prodaja" checked={formData.prodaja} onChange={updateChecked('prodaja')} />
                    <Check label="Nema pokretne imovine" checked={formData.nemaPokretneImovine} onChange={updateChecked('nemaPokretneImovine')} />
                    <Check label="Zaključena" checked={formData.zakljucena} onChange={updateChecked('zakljucena')} />
                  </div>

                  {/* Col 3: Status (grupa 2) */}
                  <div className="col-data">
                    <Check label="Mrtav" checked={formData.mrtav} onChange={updateChecked('mrtav')} />

                    <div className="col-div"></div>

                    <Check label="Poravnanje" checked={formData.poravnanje} onChange={updateChecked('poravnanje')} />

                    <Check label="Izvršno rješenje suda" checked={formData.izvrsnoResenjeSuda} onChange={updateChecked('izvrsnoResenjeSuda')} />
                    <Field label="Datum" type="date" value={formData.izvrsnoResenjeDatum} onChange={update('izvrsnoResenjeDatum')} indent />

                    <Check label="Prvostepena presuda" checked={formData.prvostepenaPresuda} onChange={updateChecked('prvostepenaPresuda')} />
                    <Field label="Datum" type="date" value={formData.prvostepenaPresudaDatum} onChange={update('prvostepenaPresudaDatum')} indent />

                    <Check label="Žalba" checked={formData.zalba} onChange={updateChecked('zalba')} />

                    <Check label="Drugostepena presuda" checked={formData.drugostepenaPresuda} onChange={updateChecked('drugostepenaPresuda')} />
                    <Field label="Datum" type="date" value={formData.drugostepenaPresudaDatum} onChange={update('drugostepenaPresudaDatum')} indent />

                    <Field label="Izvršno dana" type="date" value={formData.izvrsnoDana} onChange={update('izvrsnoDana')} indent />

                    <div className="col-div"></div>

                    <Check label="Zaključak/Nalog" checked={formData.zakljucakNalog} onChange={updateChecked('zakljucakNalog')} />
                    <Check label="Nisu postupili" checked={formData.zakljucakNalogNisuPostupili} onChange={updateChecked('zakljucakNalogNisuPostupili')} />
                    <Check label="Izvršenje po presudi" checked={formData.izvrsenjePoPresudi} onChange={updateChecked('izvrsenjePoPresudi')} />
                    <Field label="Uplatio" type="number" value={formData.platioIznos} onChange={update('platioIznos')} indent />

                    <div className="col-div"></div>

                    <div className="check-row">
                      <input type="checkbox" checked={!!duznik?.nekretnina} disabled />
                      <label style={{ color: '#64748b' }}>Nekretnina</label>
                    </div>
                    <div className="check-row">
                      <input type="checkbox" checked={!!duznik?.vozila} disabled />
                      <label style={{ color: '#64748b' }}>Vozila</label>
                    </div>
                    <div className="check-row">
                      <input type="checkbox" checked={!!duznik?.zaposlenKod} disabled />
                      <label style={{ color: '#64748b' }}>Zaposlen</label>
                    </div>
                    <div className="check-row">
                      <input type="checkbox" checked={!!duznik?.penzioner} disabled />
                      <label style={{ color: '#64748b' }}>Penzioner</label>
                    </div>
                  </div>

                  {/* Col 4: Promjena + Fakturisanje */}
                  <div className="col-data">
                    <div className="sub-title">Promjena sredstva izvršenja</div>

                    <Check label="Pokretna imovina" checked={formData.predlPokrImovina} onChange={updateChecked('predlPokrImovina')} />
                    <Field label="Predato dana" type="date" value={formData.predlPokrImPredDana} onChange={update('predlPokrImPredDana')} indent />
                    <Field label="Donijeto dana" type="date" value={formData.predlPokrImDonDana} onChange={update('predlPokrImDonDana')} indent />

                    <Check label="Nepokretna imovina" checked={formData.predlNepokImovina} onChange={updateChecked('predlNepokImovina')} />
                    <Field label="Predato dana" type="date" value={formData.predlNepImPredDana} onChange={update('predlNepImPredDana')} indent />
                    <Field label="Donijeto dana" type="date" value={formData.predlNepImDonDana} onChange={update('predlNepImDonDana')} indent />

                    <Check label="Hipoteka u katastru" checked={formData.hipoteka} onChange={updateChecked('hipoteka')} />
                    <Field label="Datum hipoteke" type="date" value={formData.hipotekaDatum} onChange={update('hipotekaDatum')} indent />

                    <div className="col-div"></div>

                    <Check label="Fakturisati" checked={formData.fakturisati} onChange={updateChecked('fakturisati')} />
                    <Check label="Ne fakturisati" checked={formData.neFakturisati} onChange={updateChecked('neFakturisati')} />
                    <Check label="Dodatno fakturisati" checked={formData.dodatnoFakturisati} onChange={updateChecked('dodatnoFakturisati')} />
                  </div>
                </div>

                <div className="field-row napomena-row">
                  <span className="fl">Napomena</span>
                  <textarea rows={2} value={formData.napomena} onChange={update('napomena')}></textarea>
                </div>

                <div className="action-bar">
                  <button className="btn btn-primary" onClick={handleSave}>
                    <i className="bi bi-check-lg"></i> Sačuvaj
                  </button>
                  <button className="btn btn-outline-secondary" onClick={handleCancel}>
                    <i className="bi bi-x"></i> Otkaži
                  </button>
                </div>
              </>
            )}
          </div>

          <div className={`tab-pane ${activeTab === 'duznik' ? 'active' : ''}`}>
            {duznik ? (
              <DebtorCard data={duznik} actions="nova-partija" />
            ) : (
              <p className="small text-muted">Učitavanje...</p>
            )}
          </div>

          <div className={`tab-pane ${activeTab === 'fajlovi' ? 'active' : ''}`}>
            <p className="small mt-2 text-muted">Vezani fajlovi — u razvoju.</p>
          </div>
        </div>
      </div>

      <LoadingOverlay show={loading} />
      <Toast type={toast} />
    </>
  );
}
