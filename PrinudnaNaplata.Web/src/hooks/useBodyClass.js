import { useEffect } from 'react';

export function useBodyClass(className) {
  useEffect(() => {
    document.body.className = className;
    return () => {
      document.body.className = '';
    };
  }, [className]);
}
