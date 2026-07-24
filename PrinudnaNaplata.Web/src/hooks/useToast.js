import { useState } from 'react';

export function useToast() {
  const [toast, setToast] = useState(null);

  function showToast(type) {
    setToast(type);
    setTimeout(() => setToast(null), 3000);
  }

  return [toast, showToast];
}
