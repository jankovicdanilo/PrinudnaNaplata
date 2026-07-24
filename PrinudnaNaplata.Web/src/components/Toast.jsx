// `type`: 'success' | 'error' | null
export default function Toast({ type }) {
  if (!type) return null;
  return type === 'success' ? (
    <div className="alert alert-success alert-toast" style={{ display: 'block' }}>
      <i className="bi bi-check-circle"></i> Sačuvano uspješno.
    </div>
  ) : (
    <div className="alert alert-danger alert-toast" style={{ display: 'block' }}>
      <i className="bi bi-x-circle"></i> Greška pri čuvanju.
    </div>
  );
}
