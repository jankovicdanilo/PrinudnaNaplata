import { render, screen } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { beforeEach, describe, expect, it } from 'vitest';
import ProtectedRoute from './ProtectedRoute';

function renderProtected() {
  return render(
    <MemoryRouter initialEntries={['/duznici']}>
      <Routes>
        <Route path="/" element={<div>Login page</div>} />
        <Route
          path="/duznici"
          element={
            <ProtectedRoute>
              <div>Secret content</div>
            </ProtectedRoute>
          }
        />
      </Routes>
    </MemoryRouter>
  );
}

describe('ProtectedRoute', () => {
  beforeEach(() => {
    localStorage.clear();
    sessionStorage.clear();
  });

  it('renders children when a token is present', () => {
    localStorage.setItem('token', 'valid-token');
    renderProtected();

    expect(screen.getByText('Secret content')).toBeInTheDocument();
  });

  it('redirects to login when there is no token', () => {
    renderProtected();

    expect(screen.getByText('Login page')).toBeInTheDocument();
    expect(screen.queryByText('Secret content')).not.toBeInTheDocument();
  });
});
