import { render, screen, waitFor } from '@testing-library/react';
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
});
