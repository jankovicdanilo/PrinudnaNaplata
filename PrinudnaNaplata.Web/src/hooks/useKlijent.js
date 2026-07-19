import { useEffect, useState } from 'react';
import { API_URL, apiFetch } from '../api/client';

export function getSelectedKlijentId() {
  return parseInt(localStorage.getItem('selectedKlijent'), 10) || 0;
}

export function useKlijent(onChange) {
  const [klijenti, setKlijenti] = useState([]);
  const [selected, setSelectedState] = useState(
    localStorage.getItem('selectedKlijent') || '0'
  );

  useEffect(() => {
    apiFetch(`${API_URL}/client`).then((data) => {
      if (!data) return;
      setKlijenti(
        data.filter((k) => k.klijentID !== 0 && k.naziv?.toLowerCase() !== 'svi klijenti')
      );
    });
  }, []);

  function setSelected(value) {
    setSelectedState(value);
    localStorage.setItem('selectedKlijent', value);
    onChange?.();
  }

  return { klijenti, selected, setSelected };
}
