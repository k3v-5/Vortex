// Vortex ERP - Base API Client & HTTP Transport
// Clean Code & SOLID modularity (< 400 lines)

import { telemetryClient } from '../services/telemetry/telemetryClient';
import type { AuthTokenResponseDto } from './apiTypes';

const REFRESH_STORAGE_KEY = 'vtx_refresh_token';
const COOKIE_SESSION_HINT_KEY = 'vtx_cookie_session_hint';
const API_BASE = '/api/v1';

let inMemoryAccessToken: string | null = null;
let activeCompanyId: number | null = null;

export function getActiveUiLanguage(): 'es' | 'en' {
  if (typeof window !== 'undefined' && window.localStorage) {
    const saved =
      window.localStorage.getItem('vortex_language') ||
      window.localStorage.getItem('vortex_i18n_lang');
    if (saved === 'en' || saved === 'es') return saved;
  }
  if (typeof document !== 'undefined' && document.documentElement?.lang === 'en') {
    return 'en';
  }
  return 'es';
}

const BACKEND_ERROR_CODE_MAP: Record<string, { es: string; en: string }> = {
  AUTH_INVALID_CREDENTIALS: {
    es: 'Usuario o contraseña inválidos.',
    en: 'Invalid username or password.',
  },
  AUTH_ACCOUNT_LOCKED: {
    es: 'La cuenta está bloqueada temporalmente por intentos fallidos. Contacte a soporte.',
    en: 'Account is temporarily locked due to failed attempts. Contact support.',
  },
  AUTH_COMPANY_ACCESS_DENIED: {
    es: 'No tienes acceso a la empresa solicitada.',
    en: 'You do not have access to the requested company.',
  },
  AUTH_ACCOUNT_INACTIVE: {
    es: 'La cuenta de usuario se encuentra inactiva.',
    en: 'The user account is inactive.',
  },
  AUTH_TOKEN_REVOKED: {
    es: 'Tu sesión fue revocada. Inicia sesión nuevamente.',
    en: 'Your session has been revoked. Please sign in again.',
  },
  AUTH_TOKEN_EXPIRED: {
    es: 'Tu sesión expiró. Inicia sesión nuevamente.',
    en: 'Your session has expired. Please sign in again.',
  },
  PERMISSION_DENIED: {
    es: 'No cuentas con permiso para ejecutar esta operación.',
    en: 'You do not have permission to perform this operation.',
  },
  'AUTH-403': {
    es: 'No cuentas con permiso para acceder a este recurso.',
    en: 'You do not have permission to access this resource.',
  },
  'AUTH-401': {
    es: 'Tu sesión no es válida o expiró. Inicia sesión nuevamente.',
    en: 'Your session is invalid or has expired. Please sign in again.',
  },
  TENANT_MISMATCH: {
    es: 'Acceso denegado: la empresa solicitada no corresponde a tu sesión activa.',
    en: 'Access denied: the requested company does not match your active session.',
  },
  CROSS_TENANT_FORBIDDEN: {
    es: 'Acceso denegado: operación entre empresas no autorizada.',
    en: 'Access denied: cross-company operation is not authorized.',
  },
  NOT_FOUND: {
    es: 'El registro o recurso solicitado no fue encontrado.',
    en: 'The requested record or resource was not found.',
  },
  ID_MISMATCH: {
    es: 'El identificador de la ruta no coincide con la solicitud enviada.',
    en: 'The route identifier does not match the submitted request.',
  },
  CONFLICT: {
    es: 'Ya existe un registro con los datos proporcionados o hay un conflicto de estado.',
    en: 'A record with the provided data already exists or there is a state conflict.',
  },
  RATE_LIMITED: {
    es: 'Se alcanzó el límite temporal de solicitudes. Intenta de nuevo en unos momentos.',
    en: 'Temporary request limit reached. Please try again shortly.',
  },
};

function localizeApiError(errorText: string, errorCode?: string, status?: number): string {
  const lang = getActiveUiLanguage();
  if (errorCode) {
    const normalizedCode = errorCode.trim().toUpperCase();
    const mapped = BACKEND_ERROR_CODE_MAP[normalizedCode];
    if (mapped) return mapped[lang];
  }

  const isTechnical =
    /^HTTP\s+\d+/i.test(errorText) ||
    /^(401|403|404|500|502|503|504)\b/i.test(errorText) ||
    /Access denied:\s*User lacks/i.test(errorText) ||
    /exception|stacktrace|sql|npgsql|deadlock|internal server error|not found/i.test(errorText);

  if (!isTechnical) {
    return errorText;
  }

  if (status === 403) {
    return lang === 'en'
      ? 'You do not have permission to access this resource.'
      : 'No cuentas con permiso para acceder a este recurso.';
  }
  if (status === 404) {
    return lang === 'en'
      ? 'The requested resource was not found.'
      : 'El recurso solicitado no fue encontrado.';
  }
  return lang === 'en'
    ? 'Could not load screen data. Please check your connection or try again.'
    : 'No se pudieron cargar los datos de la pantalla. Por favor verifique su conexión o intente nuevamente.';
}

function getSessionExpiredError(): Error {
  return new Error(
    getActiveUiLanguage() === 'en'
      ? 'Session expired or unauthorized. Please sign in again.'
      : 'Sesión expirada o no autorizada. Por favor inicia sesión nuevamente.'
  );
}

export function setAccessToken(token: string | null) {
  inMemoryAccessToken = token;
}

export function getAccessToken(): string | null {
  return inMemoryAccessToken;
}

export function setActiveCompanyId(id: number | null) {
  activeCompanyId = id != null && id > 0 ? id : null;
}

export function getActiveCompanyId(): number {
  return activeCompanyId ?? 0;
}

let activeScreenKey: string | null = null;

export function setActiveScreenKey(key: string | null) {
  activeScreenKey = key;
}

export function getActiveScreenKey(): string | null {
  return activeScreenKey;
}

type SessionExpiredListener = () => void;
const sessionExpiredListeners: Set<SessionExpiredListener> = new Set();

export function onSessionExpired(listener: SessionExpiredListener): () => void {
  sessionExpiredListeners.add(listener);
  return () => {
    sessionExpiredListeners.delete(listener);
  };
}

function clearStoredAuthHints() {
  if (typeof window !== 'undefined' && window.localStorage) {
    window.localStorage.removeItem(REFRESH_STORAGE_KEY);
    window.localStorage.removeItem(COOKIE_SESSION_HINT_KEY);
  }
}

function notifySessionExpired() {
  inMemoryAccessToken = null;
  activeCompanyId = null;
  activeScreenKey = null;
  clearStoredAuthHints();
  sessionExpiredListeners.forEach((fn) => {
    try {
      fn();
    } catch (e) {
      console.error('Error in session expired listener', e);
    }
  });
}

let refreshPromise: Promise<boolean> | null = null;

export async function silentRefreshToken(): Promise<boolean> {
  if (refreshPromise) {
    return refreshPromise;
  }

  refreshPromise = (async () => {
    try {
      const storedRefreshToken =
        typeof window !== 'undefined' && window.localStorage
          ? window.localStorage.getItem(REFRESH_STORAGE_KEY)
          : null;
      const hasCookieHint =
        typeof window !== 'undefined' && window.localStorage
          ? window.localStorage.getItem(COOKIE_SESSION_HINT_KEY) === '1'
          : false;

      if (!storedRefreshToken && !hasCookieHint) {
        return false;
      }

      const headers: Record<string, string> = {
        'Content-Type': 'application/json',
        Accept: 'application/json',
        'Accept-Language': getActiveUiLanguage(),
      };
      if (activeCompanyId !== null && activeCompanyId > 0) {
        headers['X-Company-Id'] = activeCompanyId.toString();
      }

      const res = await fetch(`${API_BASE}/auth/refresh`, {
        method: 'POST',
        credentials: 'include',
        headers,
        body: JSON.stringify({ refreshToken: storedRefreshToken || '' }),
      });

      if (!res.ok) {
        notifySessionExpired();
        return false;
      }

      const data: AuthTokenResponseDto = await res.json();
      if (data && data.accessToken) {
        inMemoryAccessToken = data.accessToken;
        if (typeof window !== 'undefined' && window.localStorage) {
          if (data.refreshToken) {
            window.localStorage.setItem(REFRESH_STORAGE_KEY, data.refreshToken);
          } else {
            window.localStorage.removeItem(REFRESH_STORAGE_KEY);
          }
          if (data.refreshStrategy === 'cookie' || data.refreshStrategy === 'dual' || !data.refreshToken) {
            window.localStorage.setItem(COOKIE_SESSION_HINT_KEY, '1');
          }
        }
        return true;
      }

      notifySessionExpired();
      return false;
    } catch {
      notifySessionExpired();
      return false;
    } finally {
      refreshPromise = null;
    }
  })();

  return refreshPromise;
}

export async function request<T>(endpoint: string, options?: RequestInit & { _isRetry?: boolean }): Promise<T> {
  const customHeaders: Record<string, string> = {
    'Content-Type': 'application/json',
    Accept: 'application/json',
    'Accept-Language': getActiveUiLanguage(),
  };
  if (activeCompanyId !== null && activeCompanyId > 0) {
    customHeaders['X-Company-Id'] = activeCompanyId.toString();
  }

  if (activeScreenKey) {
    customHeaders['X-Screen-Key'] = activeScreenKey;
  }

  if (inMemoryAccessToken) {
    customHeaders['Authorization'] = `Bearer ${inMemoryAccessToken}`;
  }

  const response = await fetch(`${API_BASE}${endpoint}`, {
    credentials: 'include',
    ...options,
    headers: {
      ...customHeaders,
      ...options?.headers,
    },
  });

  if (response.status === 401 && !options?._isRetry && !endpoint.startsWith('/auth/')) {
    const refreshed = await silentRefreshToken();
    if (refreshed) {
      return request<T>(endpoint, { ...options, _isRetry: true });
    } else {
      notifySessionExpired();
      throw getSessionExpiredError();
    }
  }

  if (!response.ok) {
    let errorText = `HTTP ${response.status} ${response.statusText}`;
    let errorCode: string | undefined;
    let traceId: string | undefined = response.headers.get('X-Correlation-Id') || undefined;
    try {
      const errorJson = await response.json();
      if (errorJson) {
        if (typeof errorJson.error === 'string') {
          errorText = errorJson.error;
        } else if (typeof errorJson.detail === 'string') {
          errorText = errorJson.detail;
        } else if (typeof errorJson.title === 'string') {
          errorText = errorJson.title;
        }

        if (typeof errorJson.code === 'string') {
          errorCode = errorJson.code;
        } else if (typeof errorJson.errorCode === 'string') {
          errorCode = errorJson.errorCode;
        }

        if (typeof errorJson.traceId === 'string') {
          traceId = errorJson.traceId;
        }
      }
    } catch {
      // Non-JSON response
    }

    if (!endpoint.includes('/telemetry/')) {
      telemetryClient.recordEvent({
        eventType: 'api_http_error',
        componentName: 'ApiClient',
        screenKey: activeScreenKey || undefined,
        details: JSON.stringify({
          endpoint,
          status: response.status,
          statusText: response.statusText,
          errorText,
          errorCode,
          traceId,
        }),
      });
    }

    const userFacingMessage = localizeApiError(errorText, errorCode, response.status);

    const err = new Error(userFacingMessage) as Error & {
      status?: number;
      code?: string;
      traceId?: string;
      technicalDetails?: string;
      rawError?: string;
    };
    err.status = response.status;
    err.code = errorCode;
    err.rawError = errorText;
    err.technicalDetails = `[Vortex API Error] ${endpoint} -> ${response.status} ${response.statusText} (${errorText})`;
    if (traceId) {
      err.traceId = traceId;
    }
    console.error(err.technicalDetails, { traceId, endpoint, status: response.status, errorCode });
    throw err;
  }

  return response.json();
}

export async function fetchWithAuth(endpoint: string, options?: RequestInit & { _isRetry?: boolean }): Promise<Response> {
  const customHeaders: Record<string, string> = {
    'Accept-Language': getActiveUiLanguage(),
  };
  if (activeCompanyId !== null && activeCompanyId > 0) {
    customHeaders['X-Company-Id'] = activeCompanyId.toString();
  }

  if (activeScreenKey) {
    customHeaders['X-Screen-Key'] = activeScreenKey;
  }

  if (inMemoryAccessToken) {
    customHeaders['Authorization'] = `Bearer ${inMemoryAccessToken}`;
  }

  const response = await fetch(`${API_BASE}${endpoint}`, {
    credentials: 'include',
    ...options,
    headers: {
      ...customHeaders,
      ...options?.headers,
    },
  });

  if (response.status === 401 && !options?._isRetry && !endpoint.startsWith('/auth/')) {
    const refreshed = await silentRefreshToken();
    if (refreshed) {
      return fetchWithAuth(endpoint, { ...options, _isRetry: true });
    } else {
      notifySessionExpired();
      throw getSessionExpiredError();
    }
  }

  return response;
}
