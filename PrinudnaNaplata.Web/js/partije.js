let currentPage = 1;
let currentItems = [];

const FILTER_KEY = 'partije_filter_state';

function saveFilterState() {
    const inputs = {};
    document.querySelectorAll('.dark-input').forEach(el => {
        if (el.id) inputs[el.id] = el.value;
    });
    const advOpen = document.getElementById('advancedPanel')?.style.display === 'block';
    sessionStorage.setItem(FILTER_KEY, JSON.stringify({ page: currentPage, inputs, advOpen }));
}

function restoreFilterState() {
    const raw = sessionStorage.getItem(FILTER_KEY);
    if (!raw) return false;
    try {
        const { page, inputs, advOpen } = JSON.parse(raw);
        currentPage = page || 1;
        Object.entries(inputs || {}).forEach(([id, val]) => {
            const el = document.getElementById(id);
            if (el) el.value = val;
        });
        if (advOpen) {
            document.getElementById('advancedPanel').style.display = 'block';
            document.getElementById('btnAdvanced').innerHTML = '<i class="bi bi-sliders"></i> Zatvori';
        }
        return true;
    } catch { return false; }
}

function getFilters() {
    return {
        BrzaPretraga: document.getElementById('f_sve').value || null,
        BrojPartije: document.getElementById('f_brojpartije').value || null,
        ImeDuznika: document.getElementById('f_ime').value || null,
        ResenjeBroj: document.getElementById('f_resenjebroj').value || null,
        ZavedenKodPov: document.getElementById('f_zavedenkodpov').value || null,
        Zaposlen: document.getElementById('f_zaposlen').value || null,
        SudID: document.getElementById('f_sudid').value || null,
        PravnoFizicko: document.getElementById('f_pravnolice').value || null,
        UkupanDug: document.getElementById('f_ukupandug').value || null,
        DugPov: document.getElementById('f_dugpov').value || null,
        DugAdv: document.getElementById('f_dugadv').value || null,
        FakturisanoProcenat: document.getElementById('f_fakturisanoprocenat').value || null,
        PlatioIznos: document.getElementById('f_platioiznos').value || null,
        PredatoDanaOd: document.getElementById('f_predatood').value || null,
        PredatoDanaDo: document.getElementById('f_predatodo').value || null,
        DonetoDanaOd: document.getElementById('f_donijetood').value || null,
        DonetoDanaDo: document.getElementById('f_donijetodo').value || null,
        IzvrsnoDanaOd: document.getElementById('f_izvrsnodanaod').value || null,
        IzvrsnoDanaDo: document.getElementById('f_izvrsnodanado').value || null,
        OdlaganjeDo: document.getElementById('f_odlaganjedo').value || null,
        JavnaObjava: getBool('f_javnaobjava'),
        Odlaganje: getBool('f_odlaganje'),
        Odbacen: getBool('f_odbacen'),
        Prekinut: getBool('f_prekinut'),
        Odbijen: getBool('f_odbijen'),
        Obustavljen: getBool('f_obustavljen'),
        Mrtav: getBool('f_mrtav'),
        Poravnanje: getBool('f_poravnanje'),
        Zakljucena: getBool('f_zakljucena'),
        Prigovor: getBool('f_prigovor'),
        PrigovorUsvojen: getBool('f_prigovorusvojen'),
        PrigovorOdbijen: getBool('f_prigovorodbijen'),
        PrigovorOdbacen: getBool('f_prigovorodbacen'),
        IzvrsnoResenjeSuda: getBool('f_izvrsnoResenjeSuda'),
        PrvostepenaPresuda: getBool('f_prvostepenaPresuda'),
        Zalba: getBool('f_zalba'),
        DrugostepenaPresuda: getBool('f_drugostepenaPresuda'),
        IzvrsenjePoPresudi: getBool('f_izvrsenjePoPresudi'),
        ZakljucakNalog: getBool('f_zakljucaknalog'),
        ZakljucakNalogNisuPostupili: getBool('f_zakljucaknalognisupostupili'),
        Fakturisano: getBool('f_fakturisano'),
        Fakturisati: getBool('f_fakturisati'),
        NeFakturisati: getBool('f_nefakturisati'),
        PredlPokrImovina: getBool('f_predlpokrimovina'),
        PredlNepokImovina: getBool('f_predlnepokimovina'),
        Hipoteka: getBool('f_hipoteka'),
        Nekretnina: getBool('f_nekretnina'),
        Vozila: getBool('f_vozila'),
        Penzioner: getBool('f_penzioner'),
        KlijentID: parseInt(localStorage.getItem('selectedKlijent')) || 0,
        PageNumber: currentPage,
        PageSize: pageSize
    };
}

async function loadPartije() {
    const filters = getFilters();
    const params = new URLSearchParams();
    for (const [key, value] of Object.entries(filters)) {
        if (value !== null && value !== '') {
            params.append(key, value);
        }
    }

    try {
        const result = await apiFetch(`${API_URL}/case?${params.toString()}`);
        if(result) {
            renderTable(result.items);
            renderPagination(result.totalCount);
            saveFilterState();
        }
    } catch (error) {
        console.error('Greška:', error);
    }
}

async function loadSudovi() {
    const result = await apiFetch(`${API_URL}/court`);
    if (!result) return;

    const select = document.getElementById('f_sudid');
    result.forEach(sud => {
        const option = document.createElement('option');
        option.value = sud.sudID;
        option.textContent = sud.naziv;
        select.appendChild(option);
    });
}

function renderPagination(totalCount) {
    const pagination = document.getElementById('pagination');
    pagination.innerHTML = '';

    const totalPages = Math.ceil(totalCount / pageSize);
    if (totalPages <= 1) return;

    const createBtn = (label, page, disabled = false, active = false) => {
        const btn = document.createElement('button');
        btn.className = `page-btn ${active ? 'active' : ''} ${disabled ? 'disabled' : ''}`;
        btn.textContent = label;
        btn.disabled = disabled;
        btn.addEventListener('click', () => {
            currentPage = page;
            loadPartije();
        });
        return btn;
    };

    const addEllipsis = () => {
        const span = document.createElement('span');
        span.textContent = '...';
        span.className = 'page-ellipsis';
        pagination.appendChild(span);
    };

    pagination.appendChild(createBtn('«', 1, currentPage === 1));
    pagination.appendChild(createBtn('‹', currentPage - 1, currentPage === 1));

    const delta = 2;
    const left = Math.max(2, currentPage - delta);
    const right = Math.min(totalPages - 1, currentPage + delta);

    pagination.appendChild(createBtn(1, 1, false, currentPage === 1));

    if (left > 2) addEllipsis();

    for (let i = left; i <= right; i++) {
        pagination.appendChild(createBtn(i, i, false, i === currentPage));
    }

    if (right < totalPages - 1) addEllipsis();

    pagination.appendChild(createBtn(totalPages, totalPages, false, currentPage === totalPages));

    pagination.appendChild(createBtn('›', currentPage + 1, currentPage === totalPages));
    pagination.appendChild(createBtn('»', totalPages, currentPage === totalPages));
}

function escHtml(s) {
    return String(s ?? '').replace(/&/g, '&amp;').replace(/"/g, '&quot;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
}

function renderRow(p, editing = false) {
    if (!editing) {
        return `<tr data-id="${p.partijaID}">
            <td>${p.brojPartije ?? ''}</td>
            <td>${p.duznikIme ?? ''}</td>
            <td>${p.resenjeBroj ?? ''}</td>
            <td>${p.iVb ?? ''}</td>
            <td>${formatDate(p.predatoDana)}</td>
            <td>${formatDate(p.donetoDana)}</td>
            <td>${p.sudskeTakse != null ? p.sudskeTakse.toFixed(2) : ''}</td>
            <td class="text-nowrap">
                <button class="btn-izmijeni" onclick="startEditRow(${p.partijaID})">Izmijeni</button>
                <a href="partija.html?id=${p.partijaID}" class="btn-otvori">Otvori</a>
            </td>
        </tr>`;
    }
    return `<tr data-id="${p.partijaID}" class="row-editing">
        <td>${p.brojPartije ?? ''}</td>
        <td>${p.duznikIme ?? ''}</td>
        <td><input class="tbl-input" id="ei_resenje_${p.partijaID}" value="${escHtml(p.resenjeBroj)}" /></td>
        <td><input class="tbl-input" id="ei_ivb_${p.partijaID}" value="${escHtml(p.iVb)}" /></td>
        <td><input class="tbl-input tbl-date" type="date" id="ei_predato_${p.partijaID}" value="${p.predatoDana ? p.predatoDana.substring(0, 10) : ''}" /></td>
        <td><input class="tbl-input tbl-date" type="date" id="ei_donijeto_${p.partijaID}" value="${p.donetoDana ? p.donetoDana.substring(0, 10) : ''}" /></td>
        <td><input class="tbl-input tbl-num" type="number" step="0.01" id="ei_takse_${p.partijaID}" value="${p.sudskeTakse ?? ''}" /></td>
        <td class="text-nowrap">
            <button class="btn-sacuvaj" id="ei_save_${p.partijaID}" onclick="saveEditRow(${p.partijaID})">Sačuvaj</button>
            <button class="btn-odustani" onclick="cancelEditRow(${p.partijaID})">Odustani</button>
            <a href="partija.html?id=${p.partijaID}" class="btn-otvori">Otvori</a>
        </td>
    </tr>`;
}

function renderTable(partije) {
    const tbody = document.getElementById('tableBody');
    if (!partije || partije.length === 0) {
        tbody.innerHTML = '<tr><td colspan="8" class="text-center text-muted py-4">Nema rezultata</td></tr>';
        return;
    }
    currentItems = partije;
    document.getElementById('resultCount').textContent = `${partije.length} rezultata`;
    tbody.innerHTML = partije.map(p => renderRow(p)).join('');
}

function startEditRow(id) {
    const p = currentItems.find(x => x.partijaID === id);
    if (!p) return;
    const tr = document.querySelector(`tr[data-id="${id}"]`);
    if (tr) tr.outerHTML = renderRow(p, true);
}

function cancelEditRow(id) {
    const p = currentItems.find(x => x.partijaID === id);
    if (!p) return;
    const tr = document.querySelector(`tr[data-id="${id}"]`);
    if (tr) tr.outerHTML = renderRow(p, false);
}

async function saveEditRow(id) {
    const saveBtn = document.getElementById(`ei_save_${id}`);
    if (saveBtn) { saveBtn.disabled = true; saveBtn.textContent = '...'; }

    const taksaRaw = document.getElementById(`ei_takse_${id}`)?.value;
    const payload = {
        partijaID:   id,
        resenjeBroj: document.getElementById(`ei_resenje_${id}`)?.value || null,
        iVb:         document.getElementById(`ei_ivb_${id}`)?.value || null,
        predatoDana: document.getElementById(`ei_predato_${id}`)?.value || null,
        donetoDana:  document.getElementById(`ei_donijeto_${id}`)?.value || null,
        sudskeTakse: taksaRaw !== '' && taksaRaw != null ? parseFloat(taksaRaw) : null
    };

    try {
        const result = await apiFetch(`${API_URL}/case`, {
            method: 'PATCH',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (result !== null) {
            const p = currentItems.find(x => x.partijaID === id);
            if (p) {
                p.resenjeBroj = payload.resenjeBroj;
                p.iVb         = payload.iVb;
                p.predatoDana = payload.predatoDana;
                p.donetoDana  = payload.donetoDana;
                p.sudskeTakse = payload.sudskeTakse;

                const tr = document.querySelector(`tr[data-id="${id}"]`);
                if (tr) tr.outerHTML = renderRow(p, false);
                const savedTr = document.querySelector(`tr[data-id="${id}"]`);
                if (savedTr) { 
                    savedTr.classList.add('row-saved'); 
                    setTimeout(() => savedTr.classList.remove('row-saved'), 1500); 
                }
            }
        } else {
            if (saveBtn) { saveBtn.disabled = false; saveBtn.textContent = 'Sačuvaj'; }
            const tr = document.querySelector(`tr[data-id="${id}"]`);
            if (tr) { tr.classList.add('row-error'); setTimeout(() => tr.classList.remove('row-error'), 1500); }
        }
    } catch (e) {
        console.error(e);
        if (saveBtn) { saveBtn.disabled = false; saveBtn.textContent = 'Sačuvaj'; }
    }
}

document.getElementById('btnAdvanced').addEventListener('click', function () {
    const panel = document.getElementById('advancedPanel');
    const isVisible = panel.style.display !== 'none';
    panel.style.display = isVisible ? 'none' : 'block';
    this.innerHTML = isVisible
        ? '<i class="bi bi-sliders"></i> Napredna'
        : '<i class="bi bi-sliders"></i> Zatvori';
});

document.getElementById('btnPrikazi').addEventListener('click', () => {
    currentPage = 1;
    loadPartije();
});

document.getElementById('btnReset').addEventListener('click', () => {
    document.querySelectorAll('.dark-input').forEach(el => el.value = '');
    const klijent = document.getElementById('klijentDropdown');
    if (klijent) { klijent.value = '0'; localStorage.setItem('selectedKlijent', '0'); }
    currentPage = 1;
    sessionStorage.removeItem(FILTER_KEY);
    loadPartije();
});

// remove btnLogout and navUsername lines
initNavbar(() => { currentPage = 1; loadPartije(); });

document.querySelectorAll('input[type="date"]').forEach(input => {
    input.addEventListener('click', () => {
        try { input.showPicker(); } catch (_) {}
    });
});

const debouncedLoad = debounce(() => { currentPage = 1; loadPartije(); });

document.querySelectorAll('.dark-input').forEach(el => {
    const event = el.tagName === 'SELECT' ? 'change' : 'input';
    el.addEventListener(event, debouncedLoad);
});

window.addEventListener('pageshow', () => {
    if (sessionStorage.getItem('partijeStale')) {
        sessionStorage.removeItem('partijeStale');
        loadPartije();
    }
});

loadSudovi();
restoreFilterState();
loadPartije();