import { useMemo, useRef } from 'react';
import { debounce } from '../utils/format';

// Debounces calls to the latest version of `fn` without resetting the timer
// identity every render (avoids re-creating the debounce timer per keystroke).
export function useDebouncedCallback(fn, delay = 400) {
  const fnRef = useRef(fn);
  fnRef.current = fn;

  return useMemo(
    () => debounce((...args) => fnRef.current(...args), delay),
    [delay]
  );
}
