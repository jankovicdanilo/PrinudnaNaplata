import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

describe('api client', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
    vi.resetModules();
    vi.unstubAllEnvs();
    vi.restoreAllMocks();
  });

  afterEach(() => {
    delete window.location;
    window.location = new URL('http://localhost/');
  });

  it('never fetches an undefined URL when the API address is missing', async () => {
    vi.stubEnv('VITE_API_URL', '');
    const { apiFetch } = await import('./client.js');
    const fetchSpy = vi.spyOn(global, 'fetch');

    const result = await apiFetch('undefined/case');

    expect(fetchSpy).not.toHaveBeenCalled();
    expect(result).toBeNull();
  });

  it('returns the data field from a successful envelope response', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    vi.spyOn(global, 'fetch').mockResolvedValue(
      new Response(JSON.stringify({ data: { foo: 'bar' }, success: true }), { status: 200 })
    );

    const result = await apiFetch('https://localhost:7206/api/case/1');

    expect(result).toEqual({ foo: 'bar' });
  });

  it('returns null and logs the envelope message/errorCode on a failed (non-ok) response', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    vi.spyOn(global, 'fetch').mockResolvedValue(
      new Response(
        JSON.stringify({ message: 'Partija nije pronadjena', errorCode: 'CASE_NOT_FOUND' }),
        { status: 404 }
      )
    );
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => {});

    const result = await apiFetch('https://localhost:7206/api/case/999');

    expect(result).toBeNull();
    const loggedError = errorSpy.mock.calls.find((call) => call[1] instanceof Error)?.[1];
    expect(loggedError?.message).toBe('Partija nije pronadjena');
    expect(loggedError?.errorCode).toBe('CASE_NOT_FOUND');
  });

  it('throws the envelope message/errorCode instead of returning null when throwOnError is set', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    vi.spyOn(global, 'fetch').mockResolvedValue(
      new Response(JSON.stringify({ message: 'Dužnik već postoji.', errorCode: 'DUPLICATE_CODE' }), { status: 409 })
    );

    await expect(
      apiFetch('https://localhost:7206/api/debtor', { method: 'POST', throwOnError: true })
    ).rejects.toMatchObject({ message: 'Dužnik već postoji.', errorCode: 'DUPLICATE_CODE' });
  });

  it('still redirects but throws instead of returning null on a 401 when throwOnError is set', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    localStorage.setItem('token', 'expired-token');
    vi.spyOn(global, 'fetch').mockResolvedValue(new Response(null, { status: 401 }));
    delete window.location;
    window.location = { href: '/partije' };

    await expect(
      apiFetch('https://localhost:7206/api/debtor', { throwOnError: true })
    ).rejects.toThrow();
    expect(localStorage.getItem('token')).toBeNull();
    expect(window.location.href).toBe('/');
  });

  it('falls back to a generic message when a failed response has no JSON body', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    vi.spyOn(global, 'fetch').mockResolvedValue(new Response(null, { status: 500 }));
    const errorSpy = vi.spyOn(console, 'error').mockImplementation(() => {});

    const result = await apiFetch('https://localhost:7206/api/case/999');

    expect(result).toBeNull();
    const loggedError = errorSpy.mock.calls.find((call) => call[1] instanceof Error)?.[1];
    expect(loggedError?.message).toBe('Request failed: 500');
  });

  it('clears the session and redirects to login on a 401', async () => {
    vi.stubEnv('VITE_API_URL', 'https://localhost:7206/api');
    const { apiFetch } = await import('./client.js');
    localStorage.setItem('token', 'expired-token');
    vi.spyOn(global, 'fetch').mockResolvedValue(new Response(null, { status: 401 }));
    delete window.location;
    window.location = { href: '/partije' };

    const result = await apiFetch('https://localhost:7206/api/case/1');

    expect(result).toBeNull();
    expect(localStorage.getItem('token')).toBeNull();
    expect(window.location.href).toBe('/');
  });

  it('respects rememberMe by storing the session in localStorage when true', async () => {
    const { setSession, getToken } = await import('./client.js');
    setSession('tok-1', 'ana', true);

    expect(localStorage.getItem('token')).toBe('tok-1');
    expect(sessionStorage.getItem('token')).toBeNull();
    expect(getToken()).toBe('tok-1');
  });

  it('respects rememberMe by storing the session in sessionStorage when false', async () => {
    const { setSession, getToken } = await import('./client.js');
    setSession('tok-2', 'ana', false);

    expect(sessionStorage.getItem('token')).toBe('tok-2');
    expect(localStorage.getItem('token')).toBeNull();
    expect(getToken()).toBe('tok-2');
  });

  it('clearSession removes the token from both storages', async () => {
    const { setSession, clearSession, getToken } = await import('./client.js');
    setSession('tok-3', 'ana', true);
    clearSession();

    expect(getToken()).toBeNull();
  });

  it('a later login without rememberMe replaces a previously remembered session, not just adds to it', async () => {
    const { setSession, getToken } = await import('./client.js');
    setSession('old-remembered-token', 'ana', true);

    setSession('new-token', 'ana', false);

    expect(getToken()).toBe('new-token');
    expect(localStorage.getItem('token')).toBeNull();
    expect(sessionStorage.getItem('token')).toBe('new-token');
  });
});
