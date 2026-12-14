import { useCallback, useEffect, useRef, useState } from 'react';
import { Link } from 'react-router-dom';
import { API_URL, apiFetch } from '../api/client';
import { PAGE_SIZE } from '../utils/constants';
import { getSelectedKlijentId } from '../hooks/useKlijent';
import { useDebouncedCallback } from '../hooks/useDebouncedCallback';
import { useBodyClass } from '../hooks/useBodyClass';
import { formatDate } from '../utils/format';
import Navbar from '../components/Navbar';
import TabBar from '../components/TabBar';
import Pagination from '../components/Pagination';

const FILTER_KEY = 'partije_filter_state';

const emptyFilters = {
  sve: '',
  brojpartije: '',
  ime: '',
  resenjebroj: '',
  zavedenkodpov: '',
  zaposlen: '',
  sudid: '',
  pravnolice: '',
  ukupandug: '',
  dugpov: '',
  dugadv: '',
  fakturisanoprocenat: '',
  platioiznos: '',
  predatood: '',
  predatodo: '',
  donijetood: '',
  donijetodo: '',
  izvrsnodanaod: '',
  izvrsnodanado: '',
  odlaganjedo: '',
  javnaobjava: '',
  odlaganje: '',
  odbacen: '',
  prekinut: '',
  odbijen: '',
  obustavljen: '',
  mrtav: '',
  poravnanje: '',
  zakljucena: '',
  prigovor: '',
  prigovorusvojen: '',
  prigovorodbijen: '',
  prigovorodbacen: '',
  izvrsnoResenjeSuda: '',
  prvostepenaPresuda: '',
  zalba: '',
  drugostepenaPresuda: '',
  izvrsenjePoPresudi: '',
  zakljucaknalog: '',
  zakljucaknalognisupostupili: '',
  fakturisano: '',
  fakturisati: '',
  nefakturisati: '',
  predlpokrimovina: '',
  predlnepokimovina: '',
  hipoteka: '',
  nekretnina: '',
  vozila: '',
  penzioner: '',
};

function loadPersistedState() {
  try {
    const raw = sessionStorage.getItem(FILTER_KEY);
    if (!raw) return null;
    return JSON.parse(raw);
  } catch {
    return null;
  }
}

function BoolSelect({ value, onChange, trueLabel = 'Da', falseLabel = 'Ne' }) {
  return (
    <select className="form-select dark-input adv-select" value={value} onChange={onChange}>
      <option value="">Prikaži sve</option>
      <option value="true">{trueLabel}</option>
      <option value="false">{falseLabel}</option>
    </select>
  );
}

export default function CasesListPage() {
  useBodyClass('dark-body');
  const persisted = useRef(loadPersistedState()).current;

  const [filters, setFilters] = useState(persisted?.filters ?? emptyFilters);
  const [page, setPage] = useState(persisted?.page ?? 1);
  const [showAdvanced, setShowAdvanced] = useState(persisted?.advOpen ?? false);
  const [items, setItems] = useState(null);
  const [totalCount, setTotalCount] = useState(0);
  const [sudovi, setSudovi] = useState([]);

  const [editingId, setEditingId] = useState(null);
  const [editValues, setEditValues] = useState(null);
  const [savingId, setSavingId] = useState(null);
  const [flash, setFlash] = useState(null); // { id, type: 'saved' | 'error' }

  useEffect(() => {
    apiFetch(`${API_URL}/court`).then((data) => {
      if (data) setSudovi(data);
    });
    sessionStorage.removeItem('partijeStale');
  }, []);

  const load = useCallback(async (currentFilters, currentPage, advOpen) => {
    const boolVal = (v) => (v === '' ? null : v === 'true');
    const params = {
      BrzaPretraga: currentFilters.sve || null,
      BrojPartije: currentFilters.brojpartije || null,
      ImeDuznika: currentFilters.ime || null,
      ResenjeBroj: currentFilters.resenjebroj || null,
      ZavedenKodPov: currentFilters.zavedenkodpov || null,
      Zaposlen: currentFilters.zaposlen || null,
      SudID: currentFilters.sudid || null,
      PravnoFizicko: currentFilters.pravnolice || null,
      UkupanDug: currentFilters.ukupandug || null,
      DugPov: currentFilters.dugpov || null,
      DugAdv: currentFilters.dugadv || null,
      FakturisanoProcenat: currentFilters.fakturisanoprocenat || null,
      PlatioIznos: currentFilters.platioiznos || null,
      PredatoDanaOd: currentFilters.predatood || null,
      PredatoDanaDo: currentFilters.predatodo || null,
      DonetoDanaOd: currentFilters.donijetood || null,
      DonetoDanaDo: currentFilters.donijetodo || null,
      IzvrsnoDanaOd: currentFilters.izvrsnodanaod || null,
      IzvrsnoDanaDo: currentFilters.izvrsnodanado || null,
      OdlaganjeDo: currentFilters.odlaganjedo || null,
      JavnaObjava: boolVal(currentFilters.javnaobjava),
      Odlaganje: boolVal(currentFilters.odlaganje),
      Odbacen: boolVal(currentFilters.odbacen),
      Prekinut: boolVal(currentFilters.prekinut),
      Odbijen: boolVal(currentFilters.odbijen),
      Obustavljen: boolVal(currentFilters.obustavljen),
      Mrtav: boolVal(currentFilters.mrtav),
      Poravnanje: boolVal(currentFilters.poravnanje),
      Zakljucena: boolVal(currentFilters.zakljucena),
      Prigovor: boolVal(currentFilters.prigovor),
      PrigovorUsvojen: boolVal(currentFilters.prigovorusvojen),
      PrigovorOdbijen: boolVal(currentFilters.prigovorodbijen),
      PrigovorOdbacen: boolVal(currentFilters.prigovorodbacen),
      IzvrsnoResenjeSuda: boolVal(currentFilters.izvrsnoResenjeSuda),
      PrvostepenaPresuda: boolVal(currentFilters.prvostepenaPresuda),
      Zalba: boolVal(currentFilters.zalba),
      DrugostepenaPresuda: boolVal(currentFilters.drugostepenaPresuda),
      IzvrsenjePoPresudi: boolVal(currentFilters.izvrsenjePoPresudi),
      ZakljucakNalog: boolVal(currentFilters.zakljucaknalog),
      ZakljucakNalogNisuPostupili: boolVal(currentFilters.zakljucaknalognisupostupili),
      Fakturisano: boolVal(currentFilters.fakturisano),
      Fakturisati: boolVal(currentFilters.fakturisati),
      NeFakturisati: boolVal(currentFilters.nefakturisati),
      PredlPokrImovina: boolVal(currentFilters.predlpokrimovina),
      PredlNepokImovina: boolVal(currentFilters.predlnepokimovina),
      Hipoteka: boolVal(currentFilters.hipoteka),
      Nekretnina: boolVal(currentFilters.nekretnina),
      Vozila: boolVal(currentFilters.vozila),
      Penzioner: boolVal(currentFilters.penzioner),
      KlijentID: getSelectedKlijentId(),
      PageNumber: currentPage,
      PageSize: PAGE_SIZE,
    };

    const search = new URLSearchParams();
    for (const [key, value] of Object.entries(params)) {
      if (value !== null && value !== '') search.append(key, value);
    }

    const result = await apiFetch(`${API_URL}/case?${search.toString()}`);
    if (result) {
      setItems(result.items);
      setTotalCount(result.totalCount);
      sessionStorage.setItem(
        FILTER_KEY,
        JSON.stringify({ page: currentPage, filters: currentFilters, advOpen })
      );
    }
  }, []);

  useEffect(() => {
    load(filters, page, showAdvanced);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [page]);

  const debouncedLoad = useDebouncedCallback((nextFilters) => {
    setPage(1);
    load(nextFilters, 1, showAdvanced);
  });

  function handleFilterChange(key) {
    return (e) => {
      const next = { ...filters, [key]: e.target.value };
      setFilters(next);
      debouncedLoad(next);
    };
  }

  function handlePrikazi() {
    setPage(1);
    load(filters, 1, showAdvanced);
  }

  function handleReset() {
    setFilters(emptyFilters);
    setPage(1);
    sessionStorage.removeItem(FILTER_KEY);
    load(emptyFilters, 1, showAdvanced);
  }

  function handleDateClick(e) {
    try {
      e.target.showPicker?.();
    } catch {
      /* not supported */
    }
  }

  function startEdit(p) {
    setEditingId(p.partijaID);
    setEditValues({
      resenjeBroj: p.resenjeBroj ?? '',
      iVb: p.iVb ?? '',
      predatoDana: p.predatoDana ? p.predatoDana.substring(0, 10) : '',
      donetoDana: p.donetoDana ? p.donetoDana.substring(0, 10) : '',
      sudskeTakse: p.sudskeTakse ?? '',
    });
  }

  function cancelEdit() {
    setEditingId(null);
    setEditValues(null);
  }

  async function saveEdit(id) {
    setSavingId(id);
    const taksaRaw = editValues.sudskeTakse;
    const payload = {
      partijaID: id,
      resenjeBroj: editValues.resenjeBroj || null,
      iVb: editValues.iVb || null,
      predatoDana: editValues.predatoDana || null,
      donetoDana: editValues.donetoDana || null,
      sudskeTakse: taksaRaw !== '' && taksaRaw != null ? parseFloat(taksaRaw) : null,
    };

    const result = await apiFetch(`${API_URL}/case`, {
      method: 'PATCH',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload),
    });

    setSavingId(null);

    if (result !== null) {
      setItems((prev) => prev.map((p) => (p.partijaID === id ? { ...p, ...payload } : p)));
      setEditingId(null);
      setEditValues(null);
      setFlash({ id, type: 'saved' });
    } else {
      setFlash({ id, type: 'error' });
    }
    setTimeout(() => setFlash(null), 1500);
  }

  return (
    <>
      <Navbar onKlijentChange={() => load(filters, 1, showAdvanced)} />
      <TabBar active="partije" />

      <div className="page-content">
        <div className="filter-card mb-3">
          <div className="flex flex-wrap items-end gap-2">
            <div style={{ flex: 1, minWidth: 200 }}>
              <label className="filter-label">Brza pretraga</label>
              <input
                type="text"
                className="form-control dark-input"
                placeholder="Pretraži po svim poljima..."
                value={filters.sve}
                onChange={handleFilterChange('sve')}
              />
            </div>
            <div style={{ minWidth: 140 }}>
              <label className="filter-label">Broj partije</label>
              <input type="text" className="form-control dark-input" value={filters.brojpartije} onChange={handleFilterChange('brojpartije')} />
            </div>
            <div style={{ minWidth: 140 }}>
              <label className="filter-label">Ime dužnika</label>
              <input type="text" className="form-control dark-input" value={filters.ime} onChange={handleFilterChange('ime')} />
            </div>
            <div style={{ minWidth: 140 }}>
              <label className="filter-label">I/lv/p/ipv/mal br.</label>
              <input type="text" className="form-control dark-input" value={filters.resenjebroj} onChange={handleFilterChange('resenjebroj')} />
            </div>
            <button
              className="btn btn-outline-primary"
              type="button"
              onClick={() => setShowAdvanced((s) => !s)}
            >
              <i className="bi bi-sliders"></i> {showAdvanced ? 'Zatvori' : 'Napredna'}
            </button>
            <button className="btn btn-primary" onClick={handlePrikazi}>
              <i className="bi bi-search"></i> Prikaži
            </button>
            <button className="btn btn-outline-secondary" onClick={handleReset}>
              <i className="bi bi-x-circle"></i>
            </button>
          </div>

          {showAdvanced && (
            <div>
              <div className="sidebar-divider mb-3 mt-3"></div>

              <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
                <div>
                  <div className="adv-title">Nadležni organ / Stranka</div>
                  <div className="adv-group">
                    <label className="adv-label">Nadl. organ</label>
                    <select className="form-select dark-input adv-select" value={filters.sudid} onChange={handleFilterChange('sudid')}>
                      <option value="">Prikaži sve</option>
                      {sudovi.map((sud) => (
                        <option key={sud.sudID} value={sud.sudID}>
                          {sud.naziv}
                        </option>
                      ))}
                    </select>
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Prav./Fiz. lica</label>
                    <select className="form-select dark-input adv-select" value={filters.pravnolice} onChange={handleFilterChange('pravnolice')}>
                      <option value="">Prikaži sve</option>
                      <option value="1">Pravno lice</option>
                      <option value="0">Fizičko lice</option>
                    </select>
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Javna objava</label>
                    <BoolSelect value={filters.javnaobjava} onChange={handleFilterChange('javnaobjava')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Zaveden kod pov.</label>
                    <input type="text" className="form-control dark-input adv-input" value={filters.zavedenkodpov} onChange={handleFilterChange('zavedenkodpov')} />
                  </div>
                </div>

                <div>
                  <div className="adv-title">Iznosi</div>
                  <div className="adv-group">
                    <label className="adv-label">Ukupan dug &gt;</label>
                    <input type="number" className="form-control dark-input adv-input" value={filters.ukupandug} onChange={handleFilterChange('ukupandug')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Dug prema pov. &gt;</label>
                    <input type="number" className="form-control dark-input adv-input" value={filters.dugpov} onChange={handleFilterChange('dugpov')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Dug prema adv. &gt;</label>
                    <input type="number" className="form-control dark-input adv-input" value={filters.dugadv} onChange={handleFilterChange('dugadv')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Fakturisano povj. %</label>
                    <input type="number" className="form-control dark-input adv-input" value={filters.fakturisanoprocenat} onChange={handleFilterChange('fakturisanoprocenat')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Uplatio iznos &gt;</label>
                    <input type="number" className="form-control dark-input adv-input" value={filters.platioiznos} onChange={handleFilterChange('platioiznos')} />
                  </div>
                </div>

                <div>
                  <div className="adv-title">Datumi</div>
                  <div className="adv-group">
                    <label className="adv-label">Predato</label>
                    <div className="grid grid-cols-2 gap-1">
                      <div>
                        <small className="adv-label">Od</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.predatood} onChange={handleFilterChange('predatood')} onClick={handleDateClick} />
                      </div>
                      <div>
                        <small className="adv-label">Do</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.predatodo} onChange={handleFilterChange('predatodo')} onClick={handleDateClick} />
                      </div>
                    </div>
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Donijeto</label>
                    <div className="grid grid-cols-2 gap-1">
                      <div>
                        <small className="adv-label">Od</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.donijetood} onChange={handleFilterChange('donijetood')} onClick={handleDateClick} />
                      </div>
                      <div>
                        <small className="adv-label">Do</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.donijetodo} onChange={handleFilterChange('donijetodo')} onClick={handleDateClick} />
                      </div>
                    </div>
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Izvršno</label>
                    <div className="grid grid-cols-2 gap-1">
                      <div>
                        <small className="adv-label">Od</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.izvrsnodanaod} onChange={handleFilterChange('izvrsnodanaod')} onClick={handleDateClick} />
                      </div>
                      <div>
                        <small className="adv-label">Do</small>
                        <input type="date" className="form-control dark-input adv-input" value={filters.izvrsnodanado} onChange={handleFilterChange('izvrsnodanado')} onClick={handleDateClick} />
                      </div>
                    </div>
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Odlaganje do</label>
                    <input type="date" className="form-control dark-input adv-input" value={filters.odlaganjedo} onChange={handleFilterChange('odlaganjedo')} onClick={handleDateClick} />
                  </div>
                </div>
              </div>

              <div className="sidebar-divider mb-3 mt-3"></div>

              <div className="grid grid-cols-1 gap-3 sm:grid-cols-2 xl:grid-cols-4">
                <div>
                  <div className="adv-title">Status</div>
                  <div className="grid grid-cols-2 gap-1">
                    <div className="adv-group">
                      <label className="adv-label">Odlaganje</label>
                      <BoolSelect value={filters.odlaganje} onChange={handleFilterChange('odlaganje')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Odbačen</label>
                      <BoolSelect value={filters.odbacen} onChange={handleFilterChange('odbacen')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Prekinut</label>
                      <BoolSelect value={filters.prekinut} onChange={handleFilterChange('prekinut')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Odbijen</label>
                      <BoolSelect value={filters.odbijen} onChange={handleFilterChange('odbijen')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Obustavljen</label>
                      <BoolSelect value={filters.obustavljen} onChange={handleFilterChange('obustavljen')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Mrtav</label>
                      <BoolSelect value={filters.mrtav} onChange={handleFilterChange('mrtav')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Poravnanje</label>
                      <BoolSelect value={filters.poravnanje} onChange={handleFilterChange('poravnanje')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Zaključena</label>
                      <BoolSelect value={filters.zakljucena} onChange={handleFilterChange('zakljucena')} />
                    </div>
                  </div>
                </div>

                <div>
                  <div className="adv-title">Prigovor</div>
                  <div className="adv-group">
                    <label className="adv-label">Prigovor</label>
                    <BoolSelect value={filters.prigovor} onChange={handleFilterChange('prigovor')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Prigovor usvojen</label>
                    <BoolSelect value={filters.prigovorusvojen} onChange={handleFilterChange('prigovorusvojen')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Prigovor odbijen</label>
                    <BoolSelect value={filters.prigovorodbijen} onChange={handleFilterChange('prigovorodbijen')} />
                  </div>
                  <div className="adv-group">
                    <label className="adv-label">Prigovor odbačen</label>
                    <BoolSelect value={filters.prigovorodbacen} onChange={handleFilterChange('prigovorodbacen')} />
                  </div>
                </div>

                <div>
                  <div className="adv-title">Izvršenje / Fakturisanje</div>
                  <div className="grid grid-cols-2 gap-1">
                    <div className="adv-group">
                      <label className="adv-label">Izv. rješ. suda</label>
                      <BoolSelect value={filters.izvrsnoResenjeSuda} onChange={handleFilterChange('izvrsnoResenjeSuda')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Prvostep. presuda</label>
                      <BoolSelect value={filters.prvostepenaPresuda} onChange={handleFilterChange('prvostepenaPresuda')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Žalba</label>
                      <BoolSelect value={filters.zalba} onChange={handleFilterChange('zalba')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Drugostep. presuda</label>
                      <BoolSelect value={filters.drugostepenaPresuda} onChange={handleFilterChange('drugostepenaPresuda')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Izv. po presudi</label>
                      <BoolSelect value={filters.izvrsenjePoPresudi} onChange={handleFilterChange('izvrsenjePoPresudi')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Zaključak/Nalog</label>
                      <BoolSelect value={filters.zakljucaknalog} onChange={handleFilterChange('zakljucaknalog')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Nisu postupili</label>
                      <BoolSelect value={filters.zakljucaknalognisupostupili} onChange={handleFilterChange('zakljucaknalognisupostupili')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Fakturisano</label>
                      <BoolSelect value={filters.fakturisano} onChange={handleFilterChange('fakturisano')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Fakturisati</label>
                      <BoolSelect value={filters.fakturisati} onChange={handleFilterChange('fakturisati')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Ne fakturisati</label>
                      <BoolSelect value={filters.nefakturisati} onChange={handleFilterChange('nefakturisati')} />
                    </div>
                  </div>
                </div>

                <div>
                  <div className="adv-title">Imovina</div>
                  <div className="grid grid-cols-2 gap-1">
                    <div className="adv-group">
                      <label className="adv-label">Pokretna</label>
                      <BoolSelect value={filters.predlpokrimovina} onChange={handleFilterChange('predlpokrimovina')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Nepokretna</label>
                      <BoolSelect value={filters.predlnepokimovina} onChange={handleFilterChange('predlnepokimovina')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Hipoteka</label>
                      <BoolSelect value={filters.hipoteka} onChange={handleFilterChange('hipoteka')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Nekretnina</label>
                      <BoolSelect value={filters.nekretnina} onChange={handleFilterChange('nekretnina')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Vozila</label>
                      <BoolSelect value={filters.vozila} onChange={handleFilterChange('vozila')} />
                    </div>
                    <div className="adv-group">
                      <label className="adv-label">Penzioner</label>
                      <BoolSelect value={filters.penzioner} onChange={handleFilterChange('penzioner')} />
                    </div>
                    <div className="col-span-2 adv-group">
                      <label className="adv-label">Zaposlen</label>
                      <input type="text" className="form-control dark-input adv-input" value={filters.zaposlen} onChange={handleFilterChange('zaposlen')} />
                    </div>
                  </div>
                </div>
              </div>
            </div>
          )}
        </div>

        <div className="results-card">
          <div className="mb-3 flex items-center justify-between">
            <span className="small text-muted">{items ? `${items.length} rezultata` : ''}</span>
          </div>
          <div className="table-responsive">
            <table className="table dark-table">
              <colgroup>
                <col style={{ width: '12%' }} />
                <col style={{ width: '18%' }} />
                <col style={{ width: '9%' }} />
                <col style={{ width: '9%' }} />
                <col style={{ width: '12%' }} />
                <col style={{ width: '12%' }} />
                <col style={{ width: '10%' }} />
                <col style={{ width: '18%' }} />
              </colgroup>
              <thead>
                <tr>
                  <th>Br. partije</th>
                  <th>Dužnik</th>
                  <th>I br.</th>
                  <th>IV br.</th>
                  <th>Predato dana</th>
                  <th>Donijeto dana</th>
                  <th className="text-right">Sudske takse</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {items === null && (
                  <tr>
                    <td colSpan={8} className="py-4 text-center text-muted">
                      Unesite kriterijume i kliknite Prikaži
                    </td>
                  </tr>
                )}
                {items?.length === 0 && (
                  <tr>
                    <td colSpan={8} className="py-4 text-center text-muted">
                      Nema rezultata
                    </td>
                  </tr>
                )}
                {items?.map((p) => {
                  const isEditing = editingId === p.partijaID;
                  const flashClass =
                    flash?.id === p.partijaID ? (flash.type === 'saved' ? 'row-saved' : 'row-error') : '';
                  if (!isEditing) {
                    return (
                      <tr key={p.partijaID} className={flashClass}>
                        <td>{p.brojPartije ?? ''}</td>
                        <td>{p.duznikIme ?? ''}</td>
                        <td>{p.resenjeBroj ?? ''}</td>
                        <td>{p.iVb ?? ''}</td>
                        <td>{formatDate(p.predatoDana)}</td>
                        <td>{formatDate(p.donetoDana)}</td>
                        <td className="text-right">{p.sudskeTakse != null ? p.sudskeTakse.toFixed(2) : ''}</td>
                        <td className="text-nowrap">
                          <button className="btn-izmijeni" onClick={() => startEdit(p)}>
                            Izmijeni
                          </button>
                          <Link to={`/partije/${p.partijaID}`} className="btn-otvori">
                            Otvori
                          </Link>
                        </td>
                      </tr>
                    );
                  }
                  return (
                    <tr key={p.partijaID} className="row-editing">
                      <td>{p.brojPartije ?? ''}</td>
                      <td>{p.duznikIme ?? ''}</td>
                      <td>
                        <input
                          className="tbl-input"
                          value={editValues.resenjeBroj}
                          onChange={(e) => setEditValues((v) => ({ ...v, resenjeBroj: e.target.value }))}
                        />
                      </td>
                      <td>
                        <input
                          className="tbl-input"
                          value={editValues.iVb}
                          onChange={(e) => setEditValues((v) => ({ ...v, iVb: e.target.value }))}
                        />
                      </td>
                      <td>
                        <input
                          className="tbl-input tbl-date"
                          type="date"
                          value={editValues.predatoDana}
                          onChange={(e) => setEditValues((v) => ({ ...v, predatoDana: e.target.value }))}
                          onClick={handleDateClick}
                        />
                      </td>
                      <td>
                        <input
                          className="tbl-input tbl-date"
                          type="date"
                          value={editValues.donetoDana}
                          onChange={(e) => setEditValues((v) => ({ ...v, donetoDana: e.target.value }))}
                          onClick={handleDateClick}
                        />
                      </td>
                      <td>
                        <input
                          className="tbl-input tbl-num"
                          type="number"
                          step="0.01"
                          value={editValues.sudskeTakse}
                          onChange={(e) => setEditValues((v) => ({ ...v, sudskeTakse: e.target.value }))}
                        />
                      </td>
                      <td className="text-nowrap">
                        <button className="btn-sacuvaj" disabled={savingId === p.partijaID} onClick={() => saveEdit(p.partijaID)}>
                          {savingId === p.partijaID ? '...' : 'Sačuvaj'}
                        </button>
                        <button className="btn-odustani" onClick={cancelEdit}>
                          Odustani
                        </button>
                        <Link to={`/partije/${p.partijaID}`} className="btn-otvori">
                          Otvori
                        </Link>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
          <Pagination totalCount={totalCount} pageSize={PAGE_SIZE} currentPage={page} onPageChange={setPage} />
        </div>
      </div>
    </>
  );
}
