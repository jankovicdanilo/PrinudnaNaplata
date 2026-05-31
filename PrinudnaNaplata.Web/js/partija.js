const params = new URLSearchParams(window.location.search);
const partijaId = params.get('id');
let caseMeta = { duznikID: 0, klijentID: 0 };
let originalCase = null;

if (!partijaId) window.location.href = 'partije.html';

// Tab switching
document.querySelectorAll('#partijaTabs .nav-link').forEach(btn => {
    btn.addEventListener('click', () => {
        document.querySelectorAll('#partijaTabs .nav-link').forEach(b => b.classList.remove('active'));
        document.querySelectorAll('.tab-pane').forEach(p => p.classList.remove('active'));
        btn.classList.add('active');
        document.getElementById('tab-' + btn.dataset.tab).classList.add('active');
    });
});

function setLoading(show) {
    document.getElementById('loadingOverlay').classList.toggle('show', show);
}

function showToast(type) {
    const el = document.getElementById(type === 'success' ? 'toastSuccess' : 'toastError');
    el.style.display = 'block';
    setTimeout(() => { el.style.display = 'none'; }, 3000);
}

function setDate(id, val) {
    const el = document.getElementById(id);
    if (el) el.value = val ? val.substring(0, 10) : '';
}

function populateForm(p) {
    // Header
    document.getElementById('headerTitle').textContent = p.brojPartije ? `Partija ${p.brojPartije}` : 'Partija';
    document.getElementById('headerSubtitle').textContent = p.duznikIme ?? '';

    // Text inputs
    const textFields = ['BrojPartije','ResenjeBroj','IVb','Pb','MalBroj','IpvBroj','RBroj','SpojenUIBroj','Napomena'];
    textFields.forEach(f => {
        const el = document.getElementById('f_' + f);
        if (el) el.value = p[f[0].toLowerCase() + f.slice(1)] ?? '';
    });

    // Number inputs
    const numFields = ['IznosDuga','AdvTarifa','SudskeTakse','TrenutniDug','PlatioIznos','IznosPoPrigovoru',
                       'ATPoPrigovoru','TaksaPoPrigovoru','DodatniAT','ProcenatUspjeha','FakturisanoProcenat'];
    numFields.forEach(f => {
        const el = document.getElementById('f_' + f);
        if (el) el.value = p[f[0].toLowerCase() + f.slice(1)] ?? '';
    });

    // Date inputs
    const dateFields = ['DugOd','DugDo','PredatoDana','DonetoDana','IzvrsnoDana','OdlaganjeDo',
                        'IzvrsnoResenjeDatum','PrvostepenaPresudaDatum','DrugostepenaPresudaDatum',
                        'HipotekaDatum','PredlPokrImPredDana','PredlPokrImDonDana','PredlNepImPredDana','PredlNepImDonDana'];
    dateFields.forEach(f => setDate('f_' + f, p[f[0].toLowerCase() + f.slice(1)]));

    // Dropdowns
    document.getElementById('f_SudID').value = p.sudID ?? '';
    document.getElementById('f_Sud1ID').value = p.sud1ID ?? '';

    // Checkboxes
    const boolFields = ['JavnaObjava','Odlaganje','Odbacen','Odbijen','Prekinut','Obustavljen','Prigovor',
                        'PrigovorUsvojen','PrigovorOdbijen','PrigovorOdbacen','Popis','Procena','Prodaja',
                        'Zakljucena','NemaPokretneImovine','IzvrsnoResenjeSuda','Poravnanje','PrvostepenaPresuda',
                        'Zalba','DrugostepenaPresuda','IzvrsenjePoPresudi','Uplatio','ZakljucakNalog',
                        'ZakljucakNalogNisuPostupili','Mrtav','PredlPokrImovina','PredlNepokImovina','Hipoteka',
                        'Platio','PlatioOsnovniDug','Fakturisano','Fakturisati','FakturisatiSaPDV','NeFakturisati',
                        'DodatnoFakturisati','Storniran','DostavaUredna','PoslatNaBlagajnu'];
    boolFields.forEach(f => {
        const el = document.getElementById('c_' + f);
        if (el) el.checked = !!p[f[0].toLowerCase() + f.slice(1)];
    });
}

async function loadDuznik(duznikID) {
    try {
        const d = await apiFetch(`${API_URL}/debtor/${duznikID}`);
        if (!d) return;

        const setEl  = (id, val) => { const el = document.getElementById(id); if (el) el.textContent = val; };
        const setChk = (id, val) => { const el = document.getElementById(id); if (el) el.checked = !!val; };

        setEl('infoIme', d.ime ?? '');
        setEl('infoAdresa', [d.adresa, d.mjesto].filter(Boolean).join(', '));
        document.getElementById('duznikInfoBar')?.classList.add('show');

        setChk('dk_Nekretnina', d.nekretnina);
        setChk('dk_Vozila', d.vozila);
        setChk('dk_ZaposlenKod', d.zaposlenKod);
        setChk('dk_Penzioner', d.penzioner);

        renderDuznikCard(d, { actions: 'nova-partija' });
    } catch (e) {
        console.error(e);
    }
}

function buildPayload() {
    const g = (id) => document.getElementById(id);
    const dateVal = (id) => g(id)?.value || null;
    const numVal = (id) => { const v = g(id)?.value; return v !== '' && v != null ? parseFloat(v) : null; };
    const chk = (id) => g(id)?.checked ?? false;

    return {
        partijaID: parseInt(partijaId),
        duznikID: caseMeta.duznikID,
        klijentID: caseMeta.klijentID,
        brojPartije: g('f_BrojPartije')?.value || null,
        resenjeBroj: g('f_ResenjeBroj')?.value || null,
        iVb: g('f_IVb')?.value || null,
        pb: g('f_Pb')?.value || null,
        malBroj: g('f_MalBroj')?.value || null,
        ipvBroj: g('f_IpvBroj')?.value || null,
        rBroj: g('f_RBroj')?.value || null,
        spojenUIBroj: g('f_SpojenUIBroj')?.value || null,
        sudID: g('f_SudID')?.value ? parseInt(g('f_SudID').value) : null,
        sud1ID: g('f_Sud1ID')?.value ? parseInt(g('f_Sud1ID').value) : null,
        dugOd: dateVal('f_DugOd'),
        dugDo: dateVal('f_DugDo'),
        predatoDana: dateVal('f_PredatoDana'),
        donetoDana: dateVal('f_DonetoDana'),
        primioDana: dateVal('f_PrimioDana'),
        izvrsnoDana: dateVal('f_IzvrsnoDana'),
        odlaganjeDo: dateVal('f_OdlaganjeDo'),
        izvrsnoResenjeDatum: dateVal('f_IzvrsnoResenjeDatum'),
        poravnanjeDatum: dateVal('f_PoravnanjeDatum'),
        prvostepenaPresudaDatum: dateVal('f_PrvostepenaPresudaDatum'),
        drugostepenaPresudaDatum: dateVal('f_DrugostepenaPresudaDatum'),
        hipotekaDatum: dateVal('f_HipotekaDatum'),
        predlPokrImPredDana: dateVal('f_PredlPokrImPredDana'),
        predlPokrImDonDana: dateVal('f_PredlPokrImDonDana'),
        predlNepImPredDana: dateVal('f_PredlNepImPredDana'),
        predlNepImDonDana: dateVal('f_PredlNepImDonDana'),
        iznosDuga: numVal('f_IznosDuga'),
        advTarifa: numVal('f_AdvTarifa'),
        sudskeTakse: numVal('f_SudskeTakse'),
        trenutniDug: numVal('f_TrenutniDug'),
        platioIznos: numVal('f_PlatioIznos'),
        iznosPoPrigovoru: numVal('f_IznosPoPrigovoru'),
        atPoPrigovoru: numVal('f_ATPoPrigovoru'),
        taksaPoPrigovoru: numVal('f_TaksaPoPrigovoru'),
        dodatniAT: numVal('f_DodatniAT'),
        procenatUspjeha: numVal('f_ProcenatUspjeha'),
        fakturisanoProcenat: numVal('f_FakturisanoProcenat'),
        napomena: g('f_Napomena')?.value || null,
        javnaObjava: chk('c_JavnaObjava'),
        odlaganje: chk('c_Odlaganje'),
        odbacen: chk('c_Odbacen'),
        odbijen: chk('c_Odbijen'),
        prekinut: chk('c_Prekinut'),
        obustavljen: chk('c_Obustavljen'),
        prigovor: chk('c_Prigovor'),
        prigovorUsvojen: chk('c_PrigovorUsvojen'),
        prigovorOdbijen: chk('c_PrigovorOdbijen'),
        prigovorOdbacen: chk('c_PrigovorOdbacen'),
        popis: chk('c_Popis'),
        procena: chk('c_Procena'),
        prodaja: chk('c_Prodaja'),
        zakljucena: chk('c_Zakljucena'),
        nemaPokretneImovine: chk('c_NemaPokretneImovine'),
        izvrsnoResenjeSuda: chk('c_IzvrsnoResenjeSuda'),
        poravnanje: chk('c_Poravnanje'),
        prvostepenaPresuda: chk('c_PrvostepenaPresuda'),
        zalba: chk('c_Zalba'),
        drugostepenaPresuda: chk('c_DrugostepenaPresuda'),
        izvrsenjePoPresudi: chk('c_IzvrsenjePoPresudi'),
        uplatio: chk('c_Uplatio'),
        zakljucakNalog: chk('c_ZakljucakNalog'),
        zakljucakNalogNisuPostupili: chk('c_ZakljucakNalogNisuPostupili'),
        mrtav: chk('c_Mrtav'),
        predlPokrImovina: chk('c_PredlPokrImovina'),
        predlNepokImovina: chk('c_PredlNepokImovina'),
        hipoteka: chk('c_Hipoteka'),
        platio: chk('c_Platio'),
        platioOsnovniDug: chk('c_PlatioOsnovniDug'),
        fakturisano: chk('c_Fakturisano'),
        fakturisati: chk('c_Fakturisati'),
        fakturisatiSaPDV: chk('c_FakturisatiSaPDV'),
        neFakturisati: chk('c_NeFakturisati'),
        dodatnoFakturisati: chk('c_DodatnoFakturisati'),
        storniran: chk('c_Storniran'),
        dostavaUredna: chk('c_DostavaUredna'),
        poslatNaBlagajnu: chk('c_PoslatNaBlagajnu'),
    };
}

async function loadSudovi() {
    try {
        const data = await apiFetch(`${API_URL}/court`);
        if (!data) return;
        const selects = ['f_SudID', 'f_Sud1ID'];
        selects.forEach(sid => {
            const sel = document.getElementById(sid);
            data.forEach(sud => {
                const opt = document.createElement('option');
                opt.value = sud.sudID;
                opt.textContent = sud.naziv;
                sel.appendChild(opt);
            });
        });
    } catch(e) { console.error(e); }
}

async function loadPartija() {
    setLoading(true);
    try {
        const p = await apiFetch(`${API_URL}/case/${partijaId}`);
        if (!p) { window.location.href = 'partije.html'; return; }
        caseMeta.duznikID = p.duznikID;
        caseMeta.klijentID = p.klijentID;
        originalCase = p;
        populateForm(p);
        loadDuznik(p.duznikID);
    } catch(e) {
        console.error(e);
    } finally {
        setLoading(false);
    }
}

document.getElementById('btnSacuvaj').addEventListener('click', async () => {
    setLoading(true);
    try {
        const payload = buildPayload();
        const res = await fetch(`${API_URL}/case`, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${getToken()}`
            },
            body: JSON.stringify(payload)
        });
        if (res.ok) {
            showToast('success');
        } else {
            showToast('error');
        }
    } catch(e) {
        console.error(e);
        showToast('error');
    } finally {
        setLoading(false);
    }
});

function recalcUkupno() {
    const num = (id) => { const v = document.getElementById(id)?.value; return v !== '' && v != null ? parseFloat(v) : null; };
    const osn = num('f_IznosPoPrigovoru') ?? num('f_IznosDuga') ?? 0;
    const adv = num('f_ATPoPrigovoru')    ?? num('f_AdvTarifa')  ?? 0;
    const sud = num('f_TaksaPoPrigovoru') ?? num('f_SudskeTakse') ?? 0;
    const el = document.getElementById('f_TrenutniDug');
    if (el) el.value = (osn + adv + sud).toFixed(2);
}

['f_IznosDuga','f_IznosPoPrigovoru','f_AdvTarifa','f_ATPoPrigovoru','f_SudskeTakse','f_TaksaPoPrigovoru']
    .forEach(id => document.getElementById(id)?.addEventListener('input', recalcUkupno));

document.getElementById('btnOtkazi').addEventListener('click', () => {
    if (originalCase) { populateForm(originalCase); recalcUkupno(); }
});

document.querySelectorAll('input[type="date"]').forEach(input => {
    input.addEventListener('click', () => {
        try { input.showPicker(); } catch(_) {}
    });
});

initNavbar();
loadSudovi().then(() => loadPartija());
