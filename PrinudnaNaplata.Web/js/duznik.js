const params = new URLSearchParams(window.location.search);
const duznikId = params.get('id');

if (!duznikId) window.location.href = 'duznici.html';

document.querySelectorAll('#duznikTabs .nav-link').forEach(btn => {
    btn.addEventListener('click', () => {
        document.querySelectorAll('#duznikTabs .nav-link').forEach(b => b.classList.remove('active'));
        document.querySelectorAll('.tab-pane').forEach(p => p.classList.remove('active'));
        btn.classList.add('active');
        document.getElementById('tab-' + btn.dataset.tab).classList.add('active');
    });
});

function setLoading(show) {
    document.getElementById('loadingOverlay').classList.toggle('show', show);
}

async function loadDuznik() {
    setLoading(true);
    try {
        const d = await apiFetch(`${API_URL}/debtor/${duznikId}`);
        if (!d) { window.location.href = 'duznici.html'; return; }

        document.getElementById('headerTitle').textContent = d.ime ?? 'Dužnik';
        document.getElementById('headerSubtitle').textContent = [d.adresa, d.mjesto].filter(Boolean).join(', ');

        renderDuznikCard(d, { actions: 'edit' });

        document.getElementById('btnIzmijeni')?.addEventListener('click', () => {
            // TODO: implement edit
        });
        document.getElementById('btnObrisi')?.addEventListener('click', () => {
            // TODO: implement delete
        });

        loadPartije();
    } catch (e) {
        console.error(e);
    } finally {
        setLoading(false);
    }
}

async function loadPartije() {
    try {
        const result = await apiFetch(`${API_URL}/case?DuznikID=${duznikId}&PageSize=100`);
        const container = document.getElementById('partijeContent');
        if (!result || !result.items?.length) {
            container.innerHTML = '<p class="text-muted small">Nema partija.</p>';
            return;
        }
        container.innerHTML = `
            <table class="table dark-table">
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
                    ${result.items.map(p => `
                        <tr>
                            <td>${p.brojPartije ?? ''}</td>
                            <td>${p.resenjeBroj ?? ''}</td>
                            <td>${formatDate(p.predatoDana)}</td>
                            <td>${formatDate(p.donetoDana)}</td>
                            <td><a href="partija.html?id=${p.partijaID}" class="btn-otvori">Otvori</a></td>
                        </tr>
                    `).join('')}
                </tbody>
            </table>
        `;
    } catch (e) {
        console.error(e);
    }
}

initNavbar();
loadDuznik();
