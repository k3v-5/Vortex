import React, { createContext, useContext, useState, useEffect, useRef, useCallback } from 'react';
import {
  api,
  setAccessToken,
  setActiveCompanyId as setClientCompanyId,
  getActiveCompanyId as getClientCompanyId,
  setActiveScreenKey,
  silentRefreshToken,
  onSessionExpired,
  CompanyDto,
  PermissionMatrixDto,
  UserInfoResponseDto,
} from '../api/client';
import { invalidateFiscalTaxRatesCache, loadFiscalTaxRates } from '../utils/fiscalTaxRates';

export type AuthUser = UserInfoResponseDto;

export function formatSessionAuthorizer(user: AuthUser | null | undefined): string {
  if (!user) return '';
  const username = (user.username || '').trim();
  const fullName = (user.fullName || '').trim();
  if (username && fullName && fullName.toLowerCase() !== username.toLowerCase()) {
    return `${username} — ${fullName}`;
  }
  return username || fullName;
}

export interface ScreenPermissions {
  canView: boolean;
  canCreate: boolean;
  canUpdate: boolean;
  canDelete: boolean;
  canExport: boolean;
  canExecute: boolean;
  isSuperAdmin?: boolean;
}

export interface AuthContextValue {
  user: AuthUser | null;
  currentUser: AuthUser | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  activeCompanyId: number;
  availableCompanies: CompanyDto[];
  permissions: Record<string, PermissionMatrixDto>;
  login: (username: string, password: string, companyId?: number) => Promise<void>;
  logout: () => Promise<void>;
  switchCompany: (companyId: number) => Promise<void>;
  refreshSession: () => Promise<boolean>;
}

const REFRESH_STORAGE_KEY = 'vtx_refresh_token';
const COOKIE_SESSION_HINT_KEY = 'vtx_cookie_session_hint';

function resetBrowserScreenUrl(): void {
  if (typeof window === 'undefined') return;
  try {
    const url = new URL(window.location.href);
    const hadScreen = url.searchParams.has('screen') || url.searchParams.has('view');
    if (hadScreen) {
      url.searchParams.delete('screen');
      url.searchParams.delete('view');
      const nextUrl = url.pathname + (url.search ? url.search : '') + url.hash;
      window.history.replaceState({ screen: 'dashboard' }, '', nextUrl);
    }
    window.dispatchEvent(new CustomEvent('vtx:session-reset'));
  } catch {
    // Ignore history API errors in non-browser environments
  }
}

const AuthContext = createContext<AuthContextValue | null>(null);

export const AuthProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState<boolean>(false);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [activeCompanyId, setActiveCompanyIdState] = useState<number>(getClientCompanyId());
  const [availableCompanies, setAvailableCompanies] = useState<CompanyDto[]>([]);
  const [permissions, setPermissions] = useState<Record<string, PermissionMatrixDto>>({});

  const refreshTimerRef = useRef<ReturnType<typeof setTimeout> | null>(null);

  const clearRefreshTimer = useCallback(() => {
    if (refreshTimerRef.current) {
      clearTimeout(refreshTimerRef.current);
      refreshTimerRef.current = null;
    }
  }, []);

  const scheduleSilentRefresh = useCallback((expiresInSeconds: number = 900) => {
    clearRefreshTimer();
    // Refresh 60 seconds before token expiration (or 10s if short expiry)
    const delayMs = Math.max(10, expiresInSeconds - 60) * 1000;
    refreshTimerRef.current = setTimeout(async () => {
      try {
        const refreshed = await silentRefreshToken();
        if (refreshed) {
          const authMe = await api.getCurrentUser();
          setUser(authMe.user);
          setAvailableCompanies(authMe.availableCompanies || []);
          setPermissions(authMe.permissions || {});
          scheduleSilentRefresh(900);
        } else {
          clearAuthState();
        }
      } catch (err) {
        console.warn('Silent refresh error:', err);
        clearAuthState();
      }
    }, delayMs);
  }, [clearRefreshTimer]);

  const clearAuthState = useCallback(() => {
    clearRefreshTimer();
    setAccessToken(null);
    if (typeof window !== 'undefined' && window.localStorage) {
      window.localStorage.removeItem(REFRESH_STORAGE_KEY);
      window.localStorage.removeItem(COOKIE_SESSION_HINT_KEY);
    }
    setActiveScreenKey(null);
    resetBrowserScreenUrl();
    setUser(null);
    setIsAuthenticated(false);
    setClientCompanyId(null);
    setActiveCompanyIdState(0);
    setAvailableCompanies([]);
    setPermissions({});
    invalidateFiscalTaxRatesCache();
  }, [clearRefreshTimer]);

  const refreshSession = useCallback(async (): Promise<boolean> => {
    try {
      const refreshed = await silentRefreshToken();
      if (!refreshed) {
        clearAuthState();
        return false;
      }

      const authMe = await api.getCurrentUser();
      setUser(authMe.user);
      setIsAuthenticated(true);
      if (authMe.activeCompany && authMe.activeCompany.id) {
        setActiveCompanyIdState(authMe.activeCompany.id);
        setClientCompanyId(authMe.activeCompany.id);
      }
      setAvailableCompanies(authMe.availableCompanies || []);
      setPermissions(authMe.permissions || {});
      scheduleSilentRefresh(900);
      return true;
    } catch (err) {
      console.warn('Session refresh failed:', err);
      clearAuthState();
      return false;
    }
  }, [clearAuthState, scheduleSilentRefresh]);

  const login = useCallback(async (username: string, password: string, companyId?: number) => {
    const res = await api.login({ username, password, companyId });
    setAccessToken(res.accessToken);
    if (typeof window !== 'undefined' && window.localStorage) {
      if (res.refreshToken) {
        window.localStorage.setItem(REFRESH_STORAGE_KEY, res.refreshToken);
      } else {
        window.localStorage.removeItem(REFRESH_STORAGE_KEY);
      }
      if (res.refreshStrategy === 'cookie' || res.refreshStrategy === 'dual' || !res.refreshToken) {
        window.localStorage.setItem(COOKIE_SESSION_HINT_KEY, '1');
      }
    }

    const companyToUse = companyId || res.user.activeCompanyId || 0;
    setClientCompanyId(companyToUse > 0 ? companyToUse : null);
    setActiveCompanyIdState(companyToUse);

    const authMe = await api.getCurrentUser();
    setUser(authMe.user);
    setIsAuthenticated(true);
    if (authMe.activeCompany && authMe.activeCompany.id > 0) {
      setClientCompanyId(authMe.activeCompany.id);
      setActiveCompanyIdState(authMe.activeCompany.id);
    }
    setAvailableCompanies(authMe.availableCompanies || []);
    setPermissions(authMe.permissions || {});
    scheduleSilentRefresh(res.expiresIn || 900);
  }, [scheduleSilentRefresh]);

  const logout = useCallback(async () => {
    clearRefreshTimer();
    const storedToken = typeof window !== 'undefined' && window.localStorage
      ? window.localStorage.getItem(REFRESH_STORAGE_KEY)
      : null;

    try {
      await api.logout({ refreshToken: storedToken || '' });
    } catch (err) {
      console.warn('Logout API error:', err);
    } finally {
      clearAuthState();
    }
  }, [clearRefreshTimer, clearAuthState]);

  const switchCompany = useCallback(async (companyId: number) => {
    setClientCompanyId(companyId);
    setActiveCompanyIdState(companyId);

    try {
      const authMe = await api.getCurrentUser();
      setUser(authMe.user);
      setAvailableCompanies(authMe.availableCompanies || []);
      setPermissions(authMe.permissions || {});
    } catch (err) {
      console.error('Failed to reload user context on company switch:', err);
    }
  }, []);

  // Hydrate tenant fiscal tax rates whenever authenticated company changes
  useEffect(() => {
    if (isAuthenticated && activeCompanyId > 0) {
      void loadFiscalTaxRates(activeCompanyId);
    }
  }, [isAuthenticated, activeCompanyId]);

  // Handle session expiration broadcast from API client
  useEffect(() => {
    const unsubscribe = onSessionExpired(() => {
      clearAuthState();
    });
    return unsubscribe;
  }, [clearAuthState]);

  // Initial load: check for stored refresh token or cookie session hint
  useEffect(() => {
    let isMounted = true;
    const initializeAuth = async () => {
      const storedToken = typeof window !== 'undefined' && window.localStorage
        ? window.localStorage.getItem(REFRESH_STORAGE_KEY)
        : null;
      const hasCookieHint = typeof window !== 'undefined' && window.localStorage
        ? window.localStorage.getItem(COOKIE_SESSION_HINT_KEY) === '1'
        : false;

      if (storedToken || hasCookieHint) {
        await refreshSession();
      }

      if (isMounted) {
        setIsLoading(false);
      }
    };

    initializeAuth();

    return () => {
      isMounted = false;
      clearRefreshTimer();
    };
  }, [refreshSession, clearRefreshTimer]);

  const contextValue: AuthContextValue = {
    user,
    currentUser: user,
    isAuthenticated,
    isLoading,
    activeCompanyId,
    availableCompanies,
    permissions,
    login,
    logout,
    switchCompany,
    refreshSession,
  };

  return <AuthContext.Provider value={contextValue}>{children}</AuthContext.Provider>;
};

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used within an AuthProvider');
  }
  return context;
}
