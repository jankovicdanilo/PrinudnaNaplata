import { useCallback, useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { API_URL, apiFetch } from '../api/client';
import { PAGE_SIZE } from '../utils/constants';
import { getSelectedKlijentId } from '../hooks/useKlijent';
import { useDebouncedCallback } from '../hooks/useDebouncedCallback';
import { useBodyClass } from '../hooks/useBodyClass';
import Navbar from '../components/Navbar';
import TabBar from '../components/TabBar';
import Pagination from '../components/Pagination';
import DebtorFormDialog from '../components/DebtorFormDialog';

const emptyFilters = {
  zavedenkodpov: '',
  ime: '',
  mjesto: '',
  reon: '',
  adresa: '',
  jmbg: '',
  licnibroj: '',
  zaposlen: '',
  nepoznat: '',
  umro: '',
  penzioner: '',
  pravnolice: '',
  ukupandug: '',
  dugod: '',
  dugdo: '',
};

export default function DebtorsListPage() {
  useBodyClass('dark-body');
  const navigate = useNavigate();
  const [filters, setFilters] = useState(emptyFilters);
  const [page, setPage] = useState(1);
  const [items, setItems] = useState(null);
  const [totalCount, setTotalCount] = useState(0);
  const [filtersVisible, setFiltersVisible] = useState(false);
  const [showAddForm, setShowAddForm] = useState(false);

  const load = useCallback(async (currentFilters, currentPage) => {
    const boolVal = (v) => (v === '' ? null : v === 'true');
    const params = {
      Ime: currentFilters.ime || null,
      Mjesto: currentFilters.mjesto || null,
      Reon: currentFilters.reon || null,
      Adresa: currentFilters.adresa || null,
      JMBG: currentFilters.jmbg || null,
      LicniBroj: currentFilters.licnibroj || null,
      ZavedenKodPov: currentFilters.zavedenkodpov || null,
      ZaposlenKod: currentFilters.zaposlen || null,
      Nepoznat: boolVal(currentFilters.nepoznat),
      Umro: boolVal(currentFilters.umro),
      Penzioner: boolVal(currentFilters.penzioner),
      PravnoLice: boolVal(currentFilters.pravnolice),
      UkupanDug: currentFilters.ukupandug || null,
      DugOd: currentFilters.dugod || null,
      DugDo: currentFilters.dugdo || null,
      KlijentID: getSelectedKlijentId(),
      PageNumber: currentPage,
      PageSize: PAGE_SIZE,
    };

    const search = new URLSearchParams();
    for (const [key, value] of Object.entries(params)) {
      if (value !== null && value !== '') search.append(key, value);
    }

    const data = await apiFetch(`${API_URL}/debtor?${search.toString()}`);
    if (data) {
      setItems(data.items);
      setTotalCount(data.totalCount);
    }
  }, []);

  useEffect(() => {
    load(filters, page);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [page]);

  const debouncedLoad = useDebouncedCallback((nextFilters) => {
    setPage(1);
    load(nextFilters, 1);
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
    load(filters, 1);
  }

  function handleReset() {
    setFilters(emptyFilters);
    setPage(1);
    load(emptyFilters, 1);
  }

  function handleCreated(created) {
    setShowAddForm(false);
    if (created?.duznikID) navigate(`/duznici/${created.duznikID}`);
  }

  return (
    <>
      <Navbar onKlijentChange={() => load(filters, 1)} />
      <TabBar active="duznici" />

      <div className="app-layout">
        <aside className={`sidebar${!filtersVisible ? ' sidebar-mobile-hidden' : ''}`}>
          <div className="sidebar-inner">
            <div className="filter-group">
              <label>Zaveden kod pov.</label>
              <input type="text" className="form-control dark-input" value={filters.zavedenkodpov} onChange={handleFilterChange('zavedenkodpov')} />
            </div>
            <div className="filter-group">
              <label>Ime</label>
              <input type="text" className="form-control dark-input" value={filters.ime} onChange={handleFilterChange('ime')} />
            </div>
            <div className="filter-group">
              <label>Mjesto</label>
              <input type="text" className="form-control dark-input" value={filters.mjesto} onChange={handleFilterChange('mjesto')} />
            </div>
            <div className="filter-group">
              <label>Reon</label>
              <input type="text" className="form-control dark-input" value={filters.reon} onChange={handleFilterChange('reon')} />
            </div>
            <div className="filter-group">
              <label>Adresa</label>
              <input type="text" className="form-control dark-input" value={filters.adresa} onChange={handleFilterChange('adresa')} />
            </div>
            <div className="filter-group">
              <label>JMBG</label>
              <input type="text" className="form-control dark-input" value={filters.jmbg} onChange={handleFilterChange('jmbg')} />
            </div>
            <div className="filter-group">
              <label>Lični broj</label>
              <input type="text" className="form-control dark-input" value={filters.licnibroj} onChange={handleFilterChange('licnibroj')} />
            </div>
            <div className="filter-group">
              <label>Zaposlen kod</label>
              <input type="text" className="form-control dark-input" value={filters.zaposlen} onChange={handleFilterChange('zaposlen')} />
            </div>

            <div className="sidebar-divider"></div>

            <div className="filter-group">
              <label>Nepoznat</label>
              <select className="form-select dark-input" value={filters.nepoznat} onChange={handleFilterChange('nepoznat')}>
                <option value="">Prikaži sve</option>
                <option value="true">Da</option>
                <option value="false">Ne</option>
              </select>
            </div>
            <div className="filter-group">
              <label>Umro</label>
              <select className="form-select dark-input" value={filters.umro} onChange={handleFilterChange('umro')}>
                <option value="">Prikaži sve</option>
                <option value="true">Da</option>
                <option value="false">Ne</option>
              </select>
            </div>
            <div className="filter-group">
              <label>Penzioner</label>
              <select className="form-select dark-input" value={filters.penzioner} onChange={handleFilterChange('penzioner')}>
                <option value="">Prikaži sve</option>
                <option value="true">Da</option>
                <option value="false">Ne</option>
              </select>
            </div>
            <div className="filter-group">
              <label>Prav./Fiz. lica</label>
              <select className="form-select dark-input" value={filters.pravnolice} onChange={handleFilterChange('pravnolice')}>
                <option value="">Prikaži sve</option>
                <option value="true">Pravno lice</option>
                <option value="false">Fizičko lice</option>
              </select>
            </div>

            <div className="sidebar-divider"></div>

            <div className="filter-group">
              <label>Ukupan dug &gt;</label>
              <input type="number" className="form-control dark-input" value={filters.ukupandug} onChange={handleFilterChange('ukupandug')} />
            </div>
            <div className="filter-group">
              <label>Od</label>
              <input type="date" className="form-control dark-input" value={filters.dugod} onChange={handleFilterChange('dugod')} />
            </div>
            <div className="filter-group">
              <label>Do</label>
              <input type="date" className="form-control dark-input" value={filters.dugdo} onChange={handleFilterChange('dugdo')} />
            </div>

            <div className="sidebar-actions">
              <button className="btn btn-primary w-full" onClick={handlePrikazi}>
                <i className="bi bi-search"></i> Prikaži
              </button>
              <button className="btn btn-outline-secondary w-full mt-2" onClick={handleReset}>
                <i className="bi bi-x-circle"></i> Resetuj
              </button>
            </div>
          </div>
        </aside>

        <main className="main-content">
          <button className="sidebar-toggle-btn" onClick={() => setFiltersVisible((v) => !v)}>
            <i className="bi bi-sliders"></i> {filtersVisible ? 'Sakrij filtere' : 'Filteri'}
          </button>
          <div className="results-card">
            <div className="mb-3 flex items-center justify-between">
              <span className="small text-muted">{items ? `${totalCount} rezultata` : ''}</span>
              <button className="btn btn-primary btn-sm" onClick={() => setShowAddForm(true)}>
                <i className="bi bi-plus-lg"></i> Dodaj dužnika
              </button>
            </div>
            <div className="table-responsive">
              <table className="table dark-table">
                <colgroup>
                  <col style={{ width: '15%' }} />
                  <col style={{ width: '35%' }} />
                  <col style={{ width: '25%' }} />
                  <col style={{ width: '15%' }} />
                  <col style={{ width: '10%' }} />
                </colgroup>
                <thead>
                  <tr>
                    <th>Zav. kod pov.</th>
                    <th>Ime</th>
                    <th>Mjesto</th>
                    <th className="text-right">Ukupan dug</th>
                    <th></th>
                  </tr>
                </thead>
                <tbody>
                  {items === null && (
                    <tr>
                      <td colSpan={5} className="py-4 text-center text-muted">
                        Unesite kriterijume i kliknite Prikaži
                      </td>
                    </tr>
                  )}
                  {items?.length === 0 && (
                    <tr>
                      <td colSpan={5} className="py-4 text-center text-muted">
                        Nema rezultata
                      </td>
                    </tr>
                  )}
                  {items?.map((d) => (
                    <tr key={d.duznikID}>
                      <td>{d.zavedenKodPov ?? ''}</td>
                      <td>{d.ime ?? ''}</td>
                      <td>{d.mjesto ?? ''}</td>
                      <td className="text-right">{d.ukupnoDugovanje ? d.ukupnoDugovanje.toFixed(2) : '0,00'}</td>
                      <td>
                        <Link to={`/duznici/${d.duznikID}`} className="btn-otvori">
                          Otvori
                        </Link>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            <Pagination totalCount={totalCount} pageSize={PAGE_SIZE} currentPage={page} onPageChange={setPage} />
          </div>
        </main>
      </div>

      {showAddForm && (
        <DebtorFormDialog mode="create" onClose={() => setShowAddForm(false)} onSaved={handleCreated} />
      )}
    </>
  );
}
