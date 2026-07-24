import { useEffect, useRef, useState } from 'react';

// Minimal headless dropdown replacing Bootstrap's JS-driven dropdown
// (data-bs-toggle="dropdown"). `trigger` is rendered as the toggle;
// `children` is rendered inside the menu panel when open.
export default function Dropdown({ trigger, children, menuClassName = '' }) {
  const [open, setOpen] = useState(false);
  const ref = useRef(null);

  useEffect(() => {
    if (!open) return;
    function onClickOutside(e) {
      if (ref.current && !ref.current.contains(e.target)) setOpen(false);
    }
    document.addEventListener('mousedown', onClickOutside);
    return () => document.removeEventListener('mousedown', onClickOutside);
  }, [open]);

  return (
    <div className="relative" ref={ref}>
      <a
        href="#"
        onClick={(e) => {
          e.preventDefault();
          setOpen((o) => !o);
        }}
        style={{ color: '#fff', fontSize: 14, textDecoration: 'none', padding: 0 }}
      >
        {trigger}
      </a>
      {open && (
        <ul
          className={`absolute right-0 z-50 mt-2 min-w-[160px] list-none rounded-md border border-slate-200 bg-white py-1 text-sm shadow-lg ${menuClassName}`}
          onClick={() => setOpen(false)}
        >
          {children}
        </ul>
      )}
    </div>
  );
}
