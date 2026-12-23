import { useState, useEffect, useCallback } from 'react';
import { resolveScreen } from './screenRegistry';
import { ScreenResolutionResult } from '../types/screen-registry';

export interface ScreenRouterState {
  currentScreen: string;
  screenResolution: ScreenResolutionResult | null;
  navigateTo: (screenIdentifier: string, replace?: boolean) => void;
  setCurrentScreen: (screen: string) => void;
}

export function useScreenRouter(defaultScreen: string = 'dashboard'): ScreenRouterState {
  const getInitialScreen = (): string => {
    if (typeof window === 'undefined') return defaultScreen;
    const params = new URLSearchParams(window.location.search);
    const screenParam = params.get('screen') || params.get('view');
    return screenParam?.trim() || defaultScreen;
  };

  const [currentScreen, setCurrentScreenState] = useState<string>(getInitialScreen);

  useEffect(() => {
    const handlePopState = () => {
      const params = new URLSearchParams(window.location.search);
      const screenParam = params.get('screen') || params.get('view');
      setCurrentScreenState(screenParam?.trim() || defaultScreen);
    };

    const handleSessionReset = () => {
      setCurrentScreenState(defaultScreen);
    };

    window.addEventListener('popstate', handlePopState);
    window.addEventListener('vtx:session-reset', handleSessionReset);
    return () => {
      window.removeEventListener('popstate', handlePopState);
      window.removeEventListener('vtx:session-reset', handleSessionReset);
    };
  }, [defaultScreen]);

  const navigateTo = useCallback(
    (screenIdentifier: string, replace: boolean = false) => {
      if (!screenIdentifier) return;
      const clean = screenIdentifier.trim();
      setCurrentScreenState(clean);

      if (typeof window !== 'undefined') {
        const url = new URL(window.location.href);
        if (clean.toLowerCase() === 'dashboard') {
          url.searchParams.delete('screen');
          url.searchParams.delete('view');
        } else {
          url.searchParams.set('screen', clean);
        }

        const newUrl = url.pathname + (url.search ? url.search : '') + url.hash;
        if (replace) {
          window.history.replaceState({ screen: clean }, '', newUrl);
        } else {
          window.history.pushState({ screen: clean }, '', newUrl);
        }
      }
    },
    []
  );

  const setCurrentScreen = useCallback(
    (screen: string) => {
      navigateTo(screen);
    },
    [navigateTo]
  );

  const screenResolution = resolveScreen(currentScreen);

  return {
    currentScreen,
    screenResolution,
    navigateTo,
    setCurrentScreen,
  };
}
