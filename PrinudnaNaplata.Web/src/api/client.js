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

export async function apiFetch(url, options = {}) {
  if (!API_URL) {
    console.error('apiFetch error: VITE_API_URL is not configured');
    return null;
  }

  try {
    const response = await fetch(url, {
      ...options,
      headers: {
        Authorization: `Bearer ${getToken()}`,
        ...options.headers,
      },
      credentials: 'include',
    });

    if (response.status === 401) {
      clearSession();
      window.location.href = '/';
      return null;
    }

    if (!response.ok) {
      let message = `Request failed: ${response.status}`;
      let errorCode;
      try {
        const envelope = await response.json();
        message = envelope.message ?? message;
        errorCode = envelope.errorCode;
      } catch {
        /* no JSON body on this failure */
      }
      const error = new Error(message);
      error.errorCode = errorCode;
      throw error;
    }

    const json = await response.json();
    return json.data;
  } catch (error) {
    console.error('apiFetch error:', error);
    return null;
  }
}
