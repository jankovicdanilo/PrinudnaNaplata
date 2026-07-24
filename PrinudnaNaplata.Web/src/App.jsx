import { Navigate, Route, Routes } from 'react-router-dom';
import { getToken } from './api/client';
import ProtectedRoute from './components/ProtectedRoute';
import LoginPage from './pages/LoginPage';
import ForgotPasswordPage from './pages/ForgotPasswordPage';
import ResetPasswordPage from './pages/ResetPasswordPage';
import ChangePasswordPage from './pages/ChangePasswordPage';
import DebtorsListPage from './pages/DebtorsListPage';
import DebtorPage from './pages/DebtorPage';
import CasesListPage from './pages/CasesListPage';
import CasePage from './pages/CasePage';

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<LoginPage />} />
      <Route path="/forgot-password" element={<ForgotPasswordPage />} />
      <Route path="/reset-password" element={<ResetPasswordPage />} />

      <Route
        path="/promjena-lozinke"
        element={
          <ProtectedRoute>
            <ChangePasswordPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/duznici"
        element={
          <ProtectedRoute>
            <DebtorsListPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/duznici/:id"
        element={
          <ProtectedRoute>
            <DebtorPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/partije"
        element={
          <ProtectedRoute>
            <CasesListPage />
          </ProtectedRoute>
        }
      />
      <Route
        path="/partije/:id"
        element={
          <ProtectedRoute>
            <CasePage />
          </ProtectedRoute>
        }
      />

      <Route path="*" element={<Navigate to={getToken() ? '/duznici' : '/'} replace />} />
    </Routes>
  );
}
