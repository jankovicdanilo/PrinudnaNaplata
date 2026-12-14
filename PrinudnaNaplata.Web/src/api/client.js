export const API_URL = import.meta.env.VITE_API_URL;

const TOKEN_KEY = 'token';
const USERNAME_KEY = 'username';

export function getToken() {
  return localStorage.getItem(TOKEN_KEY) ?? sessionStorage.getItem(TOKEN_KEY);
}

export function getUsername() {
  return localStorage.getItem(USERNAME_KEY) ?? sessionStorage.getItem(USERNAME_KEY);
}

// "Remember me" determines where the session lives: localStorage survives
// browser restarts, sessionStorage clears when the tab/browser closes.
export function setSession(token, username, rememberMe) {
  clearSession();
  const storage = rememberMe ? localStorage : sessionStorage;
  storage.setItem(TOKEN_KEY, token);
  storage.setItem(USERNAME_KEY, username);
}

export function clearSession() {
  localStorage.removeItem(TOKEN_KEY);
  localStorage.removeItem(USERNAME_KEY);
  sessionStorage.removeItem(TOKEN_KEY);
  sessionStorage.removeItem(USERNAME_KEY);
}

// By default, failures are logged and resolve to `null` so most callers can
// stay simple. Pass `throwOnError: true` when the caller needs to show the
// server's actual message/errorCode/errors (e.g. form validation).
export async function apiFetch(url, options = {}) {
  if (!API_URL) {
    console.error('apiFetch error: VITE_API_URL is not configured');
    return null;
  }

  const { throwOnError, ...fetchOptions } = options;

  try {
    const response = await fetch(url, {
      ...fetchOptions,
      headers: {
        Authorization: `Bearer ${getToken()}`,
        ...fetchOptions.headers,
      },
      credentials: 'include',
    });

    if (response.status === 401) {
      clearSession();
      window.location.href = '/';
      if (throwOnError) throw new Error('Unauthorized');
      return null;
    }

    if (!response.ok) {
      let message = `Request failed: ${response.status}`;
      let errorCode;
      let errors;
      try {
        const envelope = await response.json();
        message = envelope.message ?? message;
        errorCode = envelope.errorCode;
        errors = envelope.errors;
      } catch {
        /* no JSON body on this failure */
      }
      const error = new Error(message);
      error.errorCode = errorCode;
      error.errors = errors;
      throw error;
    }

    const json = await response.json();
    return json.data;
  } catch (error) {
    if (throwOnError) throw error;
    console.error('apiFetch error:', error);
    return null;
  }
}
