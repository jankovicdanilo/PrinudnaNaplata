import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes, useParams } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse, mockFetchRoutes } from '../test/mockFetch';

function DebtorDestination() {
  const { id } = useParams();
  return <div>Dužnik {id}</div>;
}

async function renderPage() {
  const { default: DebtorsListPage } = await import('./DebtorsListPage.jsx');
  return render(
    <MemoryRouter initialEntries={['/duznici']}>
      <Routes>
        <Route path="/duznici" element={<DebtorsListPage />} />
        <Route path="/duznici/:id" element={<DebtorDestination />} />
      </Routes>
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
    expect(screen.getByRole('columnheader', { name: 'Ukupan dug' })).toHaveClass('text-right');
    expect(screen.getByText('150.50')).toHaveClass('text-right');
  });

  it('shows the initial prompt state when the request fails', async () => {
    global.fetch = mockFetchRoutes([
      { test: (url) => url.includes('/client'), response: envelope([]) },
      { test: (url) => url.includes('/debtor'), response: errorResponse(500, 'Server error') },
    ]);
    await renderPage();

    await waitFor(() => expect(screen.getByText('Unesite kriterijume i kliknite Prikaži')).toBeInTheDocument());
  });

  it('opens the create form from the "Dodaj dužnika" button and navigates to the new debtor after saving', async () => {
    global.fetch = vi.fn((url, options) => {
      if (options?.method === 'POST') {
        return Promise.resolve(envelope({ duznikID: 42, zavedenKodPov: '123', ime: 'Novi Dužnik' }));
      }
      if (String(url).includes('/client')) return Promise.resolve(envelope([]));
      if (String(url).includes('/debtor?')) return Promise.resolve(envelope({ items: [], totalCount: 0 }));
      return Promise.resolve(errorResponse(404));
    });
    const user = userEvent.setup();
    await renderPage();

    await user.click(screen.getByRole('button', { name: /Dodaj dužnika/i }));
    await user.type(screen.getByLabelText(/Zaveden kod pov\./), '123');
    await user.type(screen.getByLabelText(/Ime/), 'Novi Dužnik');
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    await waitFor(() => expect(screen.getByText('Dužnik 42')).toBeInTheDocument());
  });
});
