import React, { createContext, useContext, useState, useEffect, useMemo } from 'react';
import {
  VORTEX_NORDIC_THEME,
  VortexColorMode,
  VortexThemeTokens,
  VortexRbacRole,
  RBAC_ROLES,
} from './vortex-tokens';

interface VortexThemeContextValue {
  theme: typeof VORTEX_NORDIC_THEME;
  colorMode: VortexColorMode;
  setColorMode: (mode: VortexColorMode) => void;
  toggleColorMode: () => void;
  tokens: VortexThemeTokens;
  activeRoleId: string;
  setActiveRoleId: (roleId: string) => void;
  currentRole: VortexRbacRole;
  userPermissions: string[];
  reducedMotion: boolean;
  setReducedMotion: React.Dispatch<React.SetStateAction<boolean>>;
}

const VortexThemeContext = createContext<VortexThemeContextValue>({
  theme: VORTEX_NORDIC_THEME,
  colorMode: 'dark',
  setColorMode: () => {},
  toggleColorMode: () => {},
  tokens: VORTEX_NORDIC_THEME.dark,
  activeRoleId: 'DIRECTOR_ALL',
  setActiveRoleId: () => {},
  currentRole: RBAC_ROLES.DIRECTOR_ALL,
  userPermissions: RBAC_ROLES.DIRECTOR_ALL.permissions,
  reducedMotion: false,
  setReducedMotion: () => {},
});

export function VortexGlobalStyles({
  tokens,
  reducedMotion = false,
}: {
  tokens: VortexThemeTokens;
  reducedMotion?: boolean;
}) {
  return (
    <style>{`
      @import url('https://fonts.googleapis.com/css2?family=JetBrains+Mono:wght@400;500;600;700&family=Plus+Jakarta+Sans:wght@400;500;600;700&display=swap');
      .tabular-nums { font-variant-numeric: tabular-nums; }
      .no-scrollbar::-webkit-scrollbar { display: none; }
      .no-scrollbar { -ms-overflow-style: none; scrollbar-width: none; }
      @keyframes vortexShimmer {
        0% { background-position: -200% 0; }
        100% { background-position: 200% 0; }
      }
      @keyframes vortexViewEnter {
        0% { opacity: 0; transform: translateY(5px); }
        100% { opacity: 1; transform: translateY(0); }
      }
      @keyframes vortexPulseBar {
        0%, 100% { transform: scaleY(0.35); opacity: 0.5; }
        50% { transform: scaleY(1); opacity: 1; }
      }
      @keyframes vortexToastProgress {
        from { width: 100%; }
        to { width: 0%; }
      }
      .vortex-skeleton {
        background: linear-gradient(90deg, ${tokens.bgSubtle} 25%, ${tokens.bgElevated} 50%, ${tokens.bgSubtle} 75%);
        background-size: 200% 100%;
        animation: ${reducedMotion ? 'none' : 'vortexShimmer 1.5s cubic-bezier(0.4, 0, 0.2, 1) infinite'};
      }
      .vortex-view-enter {
        animation: ${reducedMotion ? 'none' : 'vortexViewEnter 0.24s cubic-bezier(0.16, 1, 0.3, 1) forwards'};
      }
      .vortex-smooth-card {
        transition: ${
          reducedMotion
            ? 'none'
            : 'background-color 180ms cubic-bezier(0.16, 1, 0.3, 1), border-color 180ms cubic-bezier(0.16, 1, 0.3, 1), transform 180ms cubic-bezier(0.16, 1, 0.3, 1), box-shadow 180ms cubic-bezier(0.16, 1, 0.3, 1)'
        };
      }
      .vortex-interactive {
        transition: ${
          reducedMotion
            ? 'none'
            : 'all 160ms cubic-bezier(0.16, 1, 0.3, 1)'
        };
      }
      .vortex-interactive:hover:not(:disabled) {
        filter: brightness(1.04);
      }
      .vortex-interactive:active:not(:disabled) {
        transform: scale(0.98);
      }
      .vortex-interactive:focus-visible {
        outline: 2px solid ${tokens.accentPrimary};
        outline-offset: 2px;
      }
      .vortex-sidebar-transition {
        transition: ${
          reducedMotion
            ? 'none'
            : 'width 300ms cubic-bezier(0.16, 1, 0.3, 1), min-width 300ms cubic-bezier(0.16, 1, 0.3, 1), opacity 240ms cubic-bezier(0.16, 1, 0.3, 1), transform 300ms cubic-bezier(0.16, 1, 0.3, 1)'
        };
      }
      .vortex-accordion-shell {
        display: grid;
        grid-template-rows: 0fr;
        opacity: 0;
        transition: ${
          reducedMotion
            ? 'none'
            : 'grid-template-rows 280ms cubic-bezier(0.16, 1, 0.3, 1), opacity 220ms cubic-bezier(0.16, 1, 0.3, 1)'
        };
      }
      .vortex-accordion-shell[data-open="true"] {
        grid-template-rows: 1fr;
        opacity: 1;
      }
      .vortex-mobile-sheet-transition {
        transition: ${
          reducedMotion
            ? 'none'
            : 'max-height 320ms cubic-bezier(0.16, 1, 0.3, 1), opacity 240ms cubic-bezier(0.16, 1, 0.3, 1), transform 280ms cubic-bezier(0.16, 1, 0.3, 1)'
        };
      }
      @media (prefers-reduced-motion: reduce) {
        .vortex-skeleton,
        .vortex-view-enter,
        .vortex-smooth-card,
        .vortex-interactive,
        .vortex-sidebar-transition,
        .vortex-accordion-shell,
        .vortex-mobile-sheet-transition {
          animation: none !important;
          transition: none !important;
        }
      }
    `}</style>
  );
}

export const VortexThemeProvider: React.FC<{
  children: React.ReactNode;
  initialMode?: VortexColorMode;
  defaultColorMode?: VortexColorMode;
  defaultRoleId?: string;
}> = ({ children, initialMode, defaultColorMode, defaultRoleId = 'DIRECTOR_ALL' }) => {
  const [colorMode, setColorModeState] = useState<VortexColorMode>(() => {
    if (initialMode) return initialMode;
    if (typeof window !== 'undefined') {
      const saved = window.localStorage.getItem('vortex_nordic_color_mode');
      if (saved === 'light' || saved === 'dark') return saved;
    }
    return defaultColorMode || 'dark';
  });

  const [activeRoleId, setActiveRoleId] = useState<string>(defaultRoleId);
  const [reducedMotion, setReducedMotion] = useState<boolean>(false);

  const tokens = useMemo(
    () => (colorMode === 'light' ? VORTEX_NORDIC_THEME.light : VORTEX_NORDIC_THEME.dark),
    [colorMode]
  );

  const currentRole = useMemo(
    () => RBAC_ROLES[activeRoleId] || RBAC_ROLES.DIRECTOR_ALL,
    [activeRoleId]
  );

  const setColorMode = (mode: VortexColorMode) => {
    setColorModeState(mode);
    if (typeof window !== 'undefined') {
      window.localStorage.setItem('vortex_nordic_color_mode', mode);
    }
  };

  const toggleColorMode = () => {
    setColorMode(colorMode === 'light' ? 'dark' : 'light');
  };

  useEffect(() => {
    if (typeof document === 'undefined') return;
    const root = document.documentElement;
    root.setAttribute('data-theme', colorMode);
    if (colorMode === 'dark') {
      root.classList.add('dark');
      root.classList.remove('light');
    } else {
      root.classList.add('light');
      root.classList.remove('dark');
    }

    Object.entries(tokens).forEach(([key, value]) => {
      if (key !== 'modeName') {
        root.style.setProperty(`--vtx-${key}`, String(value));
      }
    });
  }, [colorMode, tokens]);

  const contextValue = useMemo<VortexThemeContextValue>(
    () => ({
      theme: VORTEX_NORDIC_THEME,
      colorMode,
      setColorMode,
      toggleColorMode,
      tokens,
      activeRoleId,
      setActiveRoleId,
      currentRole,
      userPermissions: currentRole.permissions,
      reducedMotion,
      setReducedMotion,
    }),
    [colorMode, tokens, activeRoleId, currentRole, reducedMotion]
  );

  return (
    <VortexThemeContext.Provider value={contextValue}>
      <VortexGlobalStyles tokens={tokens} reducedMotion={reducedMotion} />
      {children}
    </VortexThemeContext.Provider>
  );
};

export function useVortexTheme(): VortexThemeContextValue {
  return useContext(VortexThemeContext);
}
