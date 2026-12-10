import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

async function renderLoginPage() {
  const { default: LoginPage } = await import('./LoginPage.jsx');
  return render(
    <MemoryRouter initialEntries={['/']}>
      <Routes>
        <Route path="/" element={<LoginPage />} />
        <Route path="/duznici" element={<div>Duznici page</div>} />
      </Routes>
    </MemoryRouter>
  );
}

describe('LoginPage', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    vi.resetModules();
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
  });

  afterEach(() => {
    vi.unstubAllEnvs();
    vi.restoreAllMocks();
  });

  it('stores the session in localStorage and navigates on successful login when remember me is checked', async () => {
    vi.spyOn(global, 'fetch').mockResolvedValue(
      new Response(JSON.stringify({ token: 'tok-123', username: 'ana' }), { status: 200 })
    );
    const user = userEvent.setup();
    await renderLoginPage();

    await user.type(screen.getByPlaceholderText('Unesite korisničko ime'), 'ana');
    await user.type(screen.getByPlaceholderText('Unesite lozinku'), 'secret');
    await user.click(screen.getByLabelText('Zapamti me'));
    await user.click(screen.getByRole('button', { name: /Prijavi se/i }));

    await waitFor(() => expect(screen.getByText('Duznici page')).toBeInTheDocument());
    expect(localStorage.getItem('token')).toBe('tok-123');
    expect(sessionStorage.getItem('token')).toBeNull();
  });

  it('stores the session in sessionStorage when remember me is not checked', async () => {
    vi.spyOn(global, 'fetch').mockResolvedValue(
      new Response(JSON.stringify({ token: 'tok-456', username: 'ana' }), { status: 200 })
    );
    const user = userEvent.setup();
    await renderLoginPage();

    await user.type(screen.getByPlaceholderText('Unesite korisničko ime'), 'ana');
    await user.type(screen.getByPlaceholderText('Unesite lozinku'), 'secret');
    await user.click(screen.getByRole('button', { name: /Prijavi se/i }));

    await waitFor(() => expect(screen.getByText('Duznici page')).toBeInTheDocument());
    expect(sessionStorage.getItem('token')).toBe('tok-456');
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('shows an error message on a rejected (401) login', async () => {
    vi.spyOn(global, 'fetch').mockResolvedValue(new Response('Invalid credentials', { status: 401 }));
    const user = userEvent.setup();
    await renderLoginPage();

    await user.type(screen.getByPlaceholderText('Unesite korisničko ime'), 'ana');
    await user.type(screen.getByPlaceholderText('Unesite lozinku'), 'wrong');
    await user.click(screen.getByRole('button', { name: /Prijavi se/i }));

    expect(await screen.findByText('Pogrešno korisničko ime ili lozinka')).toBeInTheDocument();
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('shows a connection error and never calls fetch when the API address is missing', async () => {
    vi.stubEnv('VITE_API_URL', '');
    const fetchSpy = vi.spyOn(global, 'fetch');
    const user = userEvent.setup();
    await renderLoginPage();

    await user.type(screen.getByPlaceholderText('Unesite korisničko ime'), 'ana');
    await user.type(screen.getByPlaceholderText('Unesite lozinku'), 'secret');
    await user.click(screen.getByRole('button', { name: /Prijavi se/i }));

    expect(await screen.findByText('Greška pri povezivanju sa serverom')).toBeInTheDocument();
    expect(fetchSpy).not.toHaveBeenCalled();
  });
});
