import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse, mockFetchRoutes } from '../test/mockFetch';

async function renderPage() {
  const { default: DebtorPage } = await import('./DebtorPage.jsx');
  return render(
    <MemoryRouter initialEntries={['/duznici/5']}>
      <Routes>
        <Route path="/duznici" element={<div>Duznici list</div>} />
        <Route path="/duznici/:id" element={<DebtorPage />} />
      </Routes>
    </MemoryRouter>
  );
}

describe('DebtorPage', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    localStorage.setItem('token', 'valid-token');
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  it('shows the loading state while the debtor is being fetched', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor/5'), response: new Promise(() => {}) },
      { test: (url) => url.includes('/case'), response: envelope({ items: [] }) },
    ]);
    await renderPage();

    expect(screen.getAllByText('Učitavanje...').length).toBeGreaterThan(0);
  });

  it('shows the debtor data and empty case list once loaded', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor/5'), response: envelope({ duznikID: 5, ime: 'Petar Petrović', mjesto: 'Podgorica' }) },
      { test: (url) => url.includes('/case'), response: envelope({ items: [] }) },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getAllByText('Petar Petrović').length).toBeGreaterThan(0));
    expect(screen.getByText('Nema partija.')).toBeInTheDocument();
  });

  it('navigates back to the list when the debtor fails to load', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor/5'), response: errorResponse(404, 'Not found') },
      { test: (url) => url.includes('/case'), response: envelope({ items: [] }) },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Duznici list')).toBeInTheDocument());
  });

  it('opens the edit form pre-filled and shows the updated debtor after saving', async () => {
    global.fetch = vi.fn((url, options) => {
      if (options?.method === 'PUT') {
        return Promise.resolve(
          envelope({ duznikID: 5, zavedenKodPov: '77', ime: 'Petar Izmijenjeni', mjesto: 'Podgorica' })
        );
      }
      if (String(url).includes('/client')) return Promise.resolve(envelope([]));
      if (String(url).includes('/debtor/5')) {
        return Promise.resolve(
          envelope({ duznikID: 5, zavedenKodPov: '77', ime: 'Petar Petrović', mjesto: 'Podgorica' })
        );
      }
      if (String(url).includes('/case')) return Promise.resolve(envelope({ items: [] }));
      return Promise.resolve(errorResponse(404));
    });
    const user = userEvent.setup();
    await renderPage();

    await waitFor(() => expect(screen.getAllByText('Petar Petrović').length).toBeGreaterThan(0));
    await user.click(screen.getByRole('button', { name: /Izmijeni/i }));

    const imeInput = screen.getByLabelText(/^Ime/);
    expect(imeInput).toHaveValue('Petar Petrović');
    await user.clear(imeInput);
    await user.type(imeInput, 'Petar Izmijenjeni');
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    await waitFor(() => expect(screen.getAllByText('Petar Izmijenjeni').length).toBeGreaterThan(0));
  });
});
