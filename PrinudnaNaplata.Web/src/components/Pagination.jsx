export default function Pagination({ totalCount, pageSize, currentPage, onPageChange }) {
  const totalPages = Math.ceil(totalCount / pageSize);
  if (totalPages <= 1) return null;

  const delta = 2;
  const left = Math.max(2, currentPage - delta);
  const right = Math.min(totalPages - 1, currentPage + delta);

  const Btn = ({ label, page, disabled = false, active = false }) => (
    <button
      className={`page-btn ${active ? 'active' : ''} ${disabled ? 'disabled' : ''}`}
      disabled={disabled}
      onClick={() => onPageChange(page)}
    >
      {label}
    </button>
  );

  const pages = [];
  for (let i = left; i <= right; i++) pages.push(i);

  return (
    <div id="pagination" className="mt-2 flex flex-wrap gap-1">
      <Btn label="«" page={1} disabled={currentPage === 1} />
      <Btn label="‹" page={currentPage - 1} disabled={currentPage === 1} />

      <Btn label={1} page={1} active={currentPage === 1} />

      {left > 2 && <span className="page-ellipsis">...</span>}

      {pages.map((p) => (
        <Btn key={p} label={p} page={p} active={p === currentPage} />
      ))}

      {right < totalPages - 1 && <span className="page-ellipsis">...</span>}

      <Btn label={totalPages} page={totalPages} active={currentPage === totalPages} />

      <Btn label="›" page={currentPage + 1} disabled={currentPage === totalPages} />
      <Btn label="»" page={totalPages} disabled={currentPage === totalPages} />
    </div>
  );
}
