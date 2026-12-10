import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { envelope, errorResponse, mockFetchRoutes } from '../test/mockFetch';

const baseCase = {
  partijaID: 1,
  duznikID: 5,
  klijentID: 9,
  brojPartije: '12/2024',
  iznosDuga: 100,
  advTarifa: 0,
  sudskeTakse: 0,
  trenutniDug: 100,
};

function routesFor(caseResponse) {
  return [
    { test: (url) => url.includes('/client'), response: envelope([]) },
    { test: (url) => url.includes('/court'), response: envelope([]) },
    { test: (url) => url.includes('/debtor/5'), response: envelope({ duznikID: 5, ime: 'Petar Petrović' }) },
    { test: (url) => url.includes('/print-templates'), response: envelope([]) },
    { test: (url) => url.includes('/case/1') && !url.includes('print'), response: caseResponse },
  ];
}

async function renderPage() {
  const { default: CasePage } = await import('./CasePage.jsx');
  return render(
    <MemoryRouter initialEntries={['/partije/1']}>
      <Routes>
        <Route path="/partije" element={<div>Partije list</div>} />
        <Route path="/partije/:id" element={<CasePage />} />
      </Routes>
    </MemoryRouter>
  );
}

describe('CasePage', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    localStorage.setItem('token', 'valid-token');
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  it('shows the loading overlay while the case is being fetched', async () => {
    global.fetch = mockFetchRoutes(routesFor(new Promise(() => {})));
    const { container } = await renderPage();

    expect(container.querySelector('.loading-overlay.show')).toBeTruthy();
  });

  it('navigates back to the list when the case fails to load', async () => {
    global.fetch = mockFetchRoutes(routesFor(errorResponse(404, 'Not found')));
    await renderPage();

    await waitFor(() => expect(screen.getByText('Partije list')).toBeInTheDocument());
  });

  it('loads the case into the form', async () => {
    global.fetch = mockFetchRoutes(routesFor(envelope(baseCase)));
    await renderPage();

    await waitFor(() => expect(screen.getByDisplayValue('12/2024')).toBeInTheDocument());
  });

  it('shows a success toast after saving an edit', async () => {
    const routes = routesFor(envelope(baseCase));
    global.fetch = vi.fn((url, options) => {
      if (options?.method === 'PUT') return Promise.resolve(envelope(baseCase));
      const match = routes.find((r) => r.test(String(url)));
      return Promise.resolve(match ? match.response : errorResponse(404));
    });
    const user = userEvent.setup();
    await renderPage();

    const brojPartijeInput = await screen.findByDisplayValue('12/2024');
    await user.clear(brojPartijeInput);
    await user.type(brojPartijeInput, '99/2024');
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    expect(await screen.findByText('Sačuvano uspješno.')).toBeInTheDocument();
  });

  it('shows an error toast when saving fails', async () => {
    const routes = routesFor(envelope(baseCase));
    global.fetch = vi.fn((url, options) => {
      if (options?.method === 'PUT') return Promise.resolve(errorResponse(500, 'Server error'));
      const match = routes.find((r) => r.test(String(url)));
      return Promise.resolve(match ? match.response : errorResponse(404));
    });
    const user = userEvent.setup();
    await renderPage();

    await screen.findByDisplayValue('12/2024');
    await user.click(screen.getByRole('button', { name: /Sačuvaj/i }));

    expect(await screen.findByText('Greška pri čuvanju.')).toBeInTheDocument();
  });
});
