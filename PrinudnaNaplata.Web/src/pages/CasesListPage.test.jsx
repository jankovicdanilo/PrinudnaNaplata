import { render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse, mockFetchRoutes } from '../test/mockFetch';

async function renderPage() {
  const { default: CasesListPage } = await import('./CasesListPage.jsx');
  return render(
    <MemoryRouter>
      <CasesListPage />
    </MemoryRouter>
  );
}

describe('CasesListPage', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    localStorage.setItem('token', 'valid-token');
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  it('shows the loading prompt while the initial search is still in flight', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/court'), response: envelope([]) },
      { test: (url) => url.includes('/case'), response: new Promise(() => {}) },
    ]);
    await renderPage();

    expect(screen.getByText('Unesite kriterijume i kliknite Prikaži')).toBeInTheDocument();
  });

  it('shows the empty state when the search returns no cases', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/court'), response: envelope([]) },
      { test: (url) => url.includes('/case'), response: envelope({ items: [], totalCount: 0 }) },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Nema rezultata')).toBeInTheDocument());
  });

  it('shows case rows on a successful load', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/court'), response: envelope([]) },
      {
        test: (url) => url.includes('/case'),
        response: envelope({
          items: [{ partijaID: 1, brojPartije: '12/2024', duznikIme: 'Petar Petrović', sudskeTakse: 10 }],
          totalCount: 1,
        }),
      },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('12/2024')).toBeInTheDocument());
    expect(screen.getByRole('columnheader', { name: 'Sudske takse' })).toHaveClass('text-right');
    expect(screen.getByText('10.00')).toHaveClass('text-right');
  });

  it('stays in the no-results state when the search fails', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/court'), response: envelope([]) },
      { test: (url) => url.includes('/case'), response: errorResponse(500, 'Server error') },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Unesite kriterijume i kliknite Prikaži')).toBeInTheDocument());
  });
});
