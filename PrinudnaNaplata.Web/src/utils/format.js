export function formatDate(dateStr) {
  if (!dateStr) return '';
  return new Date(dateStr).toLocaleDateString('sr-RS');
}

export function debounce(fn, delay = 400) {
  let timer;
  return function (...args) {
    clearTimeout(timer);
    timer = setTimeout(() => fn(...args), delay);
  };
}

// Tri-state (Da/Ne/Prikaži sve) select filters store '' | 'true' | 'false'; convert to null | true | false.
export function boolFromSelect(val) {
  if (val === '' || val == null) return null;
  return val === 'true';
}
