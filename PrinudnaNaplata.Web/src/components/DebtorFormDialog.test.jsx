import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse } from '../test/mockFetch';

async function renderDialog(props) {
  const { default: DebtorFormDialog } = await import('./DebtorFormDialog.jsx');
  return render(<DebtorFormDialog {...props} />);
}

async function fillRequiredFields(user) {
  await user.type(screen.getByLabelText(/Zaveden kod pov\./), '123');
  await user.type(screen.getByLabelText(/Ime/), 'Petar Petrović');
}

describe('DebtorFormDialog', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    localStorage.setItem('token', 'valid-token');
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  it('marks the required fields', async () => {
    await renderDialog({ mode: 'create', onClose: vi.fn(), onSaved: vi.fn() });

    expect(screen.getByText('Zaveden kod pov. *')).toBeInTheDocument();
    expect(screen.getByText('Ime *')).toBeInTheDocument();
  });

  it('pre-fills the fields with the existing debtor in edit mode', async () => {
    await renderDialog({
      mode: 'edit',
      debtor: { duznikID: 7, zavedenKodPov: '55', ime: 'Ana Anić', mjesto: 'Nikšić', regBroj: '999' },
      onClose: vi.fn(),
      onSaved: vi.fn(),
    });

    expect(screen.getByDisplayValue('55')).toBeInTheDocument();
    expect(screen.getByDisplayValue('Ana Anić')).toBeInTheDocument();
    expect(screen.getByDisplayValue('Nikšić')).toBeInTheDocument();
    expect(screen.getByLabelText('Reg br.')).toHaveValue('999');
  });

  it('POSTs the new debtor on create and reports it back via onSaved', async () => {
    global.fetch = vi.fn((url, options) => {
      expect(options.method).toBe('POST');
      expect(url).toBe('https://localhost:7206/api/debtor');
      const body = JSON.parse(options.body);
      expect(body.zavedenKodPov).toBe('123');
      expect(body.ime).toBe('Petar Petrović');
      return Promise.resolve(envelope({ duznikID: 9, zavedenKodPov: '123', ime: 'Petar Petrović' }));
    });
    const onSaved = vi.fn();
    const user = userEvent.setup();
    await renderDialog({ mode: 'create', onClose: vi.fn(), onSaved });

    await fillRequiredFields(user);
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    await vi.waitFor(() => expect(onSaved).toHaveBeenCalledWith({ duznikID: 9, zavedenKodPov: '123', ime: 'Petar Petrović' }));
  });

  it('PUTs to the debtor id on edit', async () => {
    global.fetch = vi.fn((url, options) => {
      expect(options.method).toBe('PUT');
      expect(url).toBe('https://localhost:7206/api/debtor/7');
      return Promise.resolve(envelope({ duznikID: 7, zavedenKodPov: '55', ime: 'Ana Anić' }));
    });
    const onSaved = vi.fn();
    const user = userEvent.setup();
    await renderDialog({
      mode: 'edit',
      debtor: { duznikID: 7, zavedenKodPov: '55', ime: 'Ana Anić' },
      onClose: vi.fn(),
      onSaved,
    });

    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    await vi.waitFor(() => expect(onSaved).toHaveBeenCalled());
  });

  it('carries forward fields the form has no UI for, so editing does not clear them', async () => {
    let sentBody;
    global.fetch = vi.fn((url, options) => {
      sentBody = JSON.parse(options.body);
      return Promise.resolve(envelope({ duznikID: 7, ime: 'Ana Izmijenjena' }));
    });
    const user = userEvent.setup();
    await renderDialog({
      mode: 'edit',
      debtor: {
        duznikID: 7,
        zavedenKodPov: '55',
        ime: 'Ana Anić',
        preduzeceID: 3,
        nekretnina: 'Stan, Podgorica',
        vozila: 'Golf 5',
        brojeviRacuna: '123-456-789',
      },
      onClose: vi.fn(),
      onSaved: vi.fn(),
    });

    const imeInput = screen.getByLabelText(/^Ime/);
    await user.clear(imeInput);
    await user.type(imeInput, 'Ana Izmijenjena');
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    await vi.waitFor(() => expect(sentBody).toBeDefined());
    expect(sentBody.ime).toBe('Ana Izmijenjena');
    expect(sentBody.preduzeceId).toBe(3);
    expect(sentBody.nekretnina).toBe('Stan, Podgorica');
    expect(sentBody.vozila).toBe('Golf 5');
    expect(sentBody.brojeviRacuna).toBe('123-456-789');
  });

  it('shows the server validation message on a 400 response', async () => {
    global.fetch = vi.fn(() =>
      Promise.resolve(errorResponse(400, 'Ime je obavezno.', 'VALIDATION_ERROR'))
    );
    const user = userEvent.setup();
    await renderDialog({ mode: 'create', onClose: vi.fn(), onSaved: vi.fn() });

    await fillRequiredFields(user);
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    expect(await screen.findByText('Ime je obavezno.')).toBeInTheDocument();
  });

  it('shows the duplicate-code message and highlights the code field on a 409 response', async () => {
    global.fetch = vi.fn(() =>
      Promise.resolve(errorResponse(409, 'Zaveden kod pov. već postoji.', 'DUPLICATE_CODE'))
    );
    const user = userEvent.setup();
    await renderDialog({ mode: 'create', onClose: vi.fn(), onSaved: vi.fn() });

    await fillRequiredFields(user);
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    expect(await screen.findByText('Zaveden kod pov. već postoji.')).toBeInTheDocument();
    expect(screen.getByLabelText(/Zaveden kod pov\./)).toHaveClass('is-invalid');
  });

  it('calls onClose without saving when Otkaži is clicked', async () => {
    const onClose = vi.fn();
    const user = userEvent.setup();
    await renderDialog({ mode: 'create', onClose, onSaved: vi.fn() });

    await user.click(screen.getByRole('button', { name: /Otkaži/i }));

    expect(onClose).toHaveBeenCalled();
  });
});
