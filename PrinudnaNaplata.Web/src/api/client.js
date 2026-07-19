export const API_URL = import.meta.env.VITE_API_URL;

export function getToken() {
  return localStorage.getItem('token');
}

export async function apiFetch(url, options = {}) {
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
      window.location.href = '/';
      return null;
    }

    if (!response.ok) {
      throw new Error(`Request failed: ${response.status}`);
    }

    const json = await response.json();
    return json.data;
  } catch (error) {
    console.error('apiFetch error:', error);
    return null;
  }
}
