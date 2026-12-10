import { render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse, mockFetchRoutes } from '../test/mockFetch';

async function renderPage() {
  const { default: DebtorsListPage } = await import('./DebtorsListPage.jsx');
  return render(
    <MemoryRouter>
      <DebtorsListPage />
    </MemoryRouter>
  );
}

describe('DebtorsListPage', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    localStorage.setItem('token', 'valid-token');
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  it('shows the empty state when there are no debtors', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor'), response: envelope({ items: [], totalCount: 0 }) },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Nema rezultata')).toBeInTheDocument());
  });

  it('shows debtor rows on a successful load', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      {
        test: (url) => url.includes('/debtor'),
        response: envelope({
          items: [{ duznikID: 1, ime: 'Petar Petrović', mjesto: 'Podgorica', ukupnoDugovanje: 150.5 }],
          totalCount: 1,
        }),
      },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Petar Petrović')).toBeInTheDocument());
    expect(screen.getByText('150.50')).toBeInTheDocument();
  });

  it('shows the initial prompt state when the request fails', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor'), response: errorResponse(500, 'Server error') },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Unesite kriterijume i kliknite Prikaži')).toBeInTheDocument());
  });
});
