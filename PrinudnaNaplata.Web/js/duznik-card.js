function renderDuznikCard(data, options, containerId = 'duznikCard') {
    const chk = (val) => `<span class="dk-check ${val ? 'checked' : ''}"></span>`;

    const row = (label, val) => `
        <div class="dk-row">
            <span class="dk-label">${label}</span>
            <span class="dk-value">${val ?? ''}</span>
        </div>`;

    const checkRow = (label, val) => `
        <div class="dk-row">
            <span class="dk-label">${label}</span>
            <span class="dk-value">${chk(val)}</span>
        </div>`;

    let actionsHtml = '';
    if (options?.actions === 'edit') {
        actionsHtml = `
            <div class="dk-actions">
                <button class="btn btn-sm btn-primary" id="btnIzmijeni">
                    <i class="bi bi-pencil"></i> Izmijeni
                </button>
                <button class="btn btn-sm btn-outline-danger" id="btnObrisi">
                    <i class="bi bi-trash"></i> Obriši
                </button>
            </div>`;
    } else if (options?.actions === 'nova-partija') {
        actionsHtml = `
            <div class="dk-actions">
                <a href="duznik.html?id=${data.duznikID}" class="btn btn-sm btn-outline-secondary">
                    <i class="bi bi-plus"></i> Nova partija
                </a>
            </div>`;
    }

    document.getElementById(containerId).innerHTML = `
        <div class="dk-card">
            ${row('ID', data.duznikID)}
            ${row('Zaveden kod pov.', data.zavedenKodPov)}
            ${row('Ime', data.ime)}
            ${row('Mjesto', data.mjesto)}
            ${row('Reon', data.reon)}
            ${row('Adresa', data.adresa)}
            ${row('Prebivalište', data.prebivaliste)}
            ${row('JMBG', data.jmbg)}
            ${row('Reg br.', data.regBr)}
            ${row('Lični broj', data.licniBroj)}
            ${row('Zaposlen kod', data.zaposlenKod)}
            ${checkRow('Nepoznat', data.nepoznat)}
            ${checkRow('Umro', data.umro)}
            ${checkRow('Penzioner', data.penzioner)}
            ${checkRow('Pravno lice', data.pravnoLice)}
            ${actionsHtml}
        </div>
    `;
}
