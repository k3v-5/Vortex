import React, { createContext, useContext, useState, useEffect, useCallback } from 'react';
import { ScreenFieldIssue } from '../../../types/support-copilot';

export interface LiveScreenSnapshot {
  activeTab?: string;
  activeFiltersSummary?: Record<string, string>;
  missingRequiredFields: string[];
  selectedEntityLabel?: string;
  updatedAtIso?: string;
}

const EMPTY_SNAPSHOT: LiveScreenSnapshot = {
  missingRequiredFields: [],
};

const SENSITIVE_KEY_PATTERN = /(rfc|curp|nss|password|token|secret|clabe|account|cuenta|salary|wage|sueldo)/i;
const SENSITIVE_VALUE_PATTERN = /(\b[A-Z&Ñ]{3,4}\d{6}[A-Z0-9]{3}\b|\b[A-Z]{4}\d{6}[HM][A-Z]{5}[0-9A-Z]\d\b|\b\d{18}\b)/i;

function sanitizeFiltersSummary(
  filters: Record<string, string> | undefined,
  fieldSensitivityMap?: Record<string, string>
): Record<string, string> | undefined {
  if (!filters) return undefined;
  const sanitized: Record<string, string> = {};
  for (const [key, rawValue] of Object.entries(filters)) {
    const tier = fieldSensitivityMap?.[key]?.toUpperCase();
    if (tier === 'PII' || tier === 'RESTRICTED' || SENSITIVE_KEY_PATTERN.test(key)) {
      sanitized[key] = '[REDACTADO]';
      continue;
    }
    if (typeof rawValue === 'string' && SENSITIVE_VALUE_PATTERN.test(rawValue)) {
      sanitized[key] = '[REDACTADO]';
      continue;
    }
    sanitized[key] = String(rawValue).slice(0, 120);
  }
  return sanitized;
}

function sanitizeLabel(label: string | undefined): string | undefined {
  if (!label) return undefined;
  if (SENSITIVE_VALUE_PATTERN.test(label)) return '[REGISTRO PROTEGIDO]';
  return label.slice(0, 140);
}

export interface ScreenDiagnosticContextValue {
  screenKey: string;
  screenTitle: string;
  issues: ScreenFieldIssue[];
  liveSnapshot: LiveScreenSnapshot;
  updateLiveSnapshot: (
    patch: Partial<LiveScreenSnapshot>,
    fieldSensitivityMap?: Record<string, string>
  ) => void;
  reportFieldStatus: (issue: ScreenFieldIssue, isValid: boolean) => void;
  clearScreenIssues: () => void;
  isDrawerOpen: boolean;
  openSupportDrawer: (initialPrompt?: string) => void;
  closeSupportDrawer: () => void;
  preloadedPrompt: string;
}

const ScreenDiagnosticContext = createContext<ScreenDiagnosticContextValue | null>(null);

export const useScreenDiagnostics = (): ScreenDiagnosticContextValue => {
  const ctx = useContext(ScreenDiagnosticContext);
  if (!ctx) {
    return {
      screenKey: 'General',
      screenTitle: 'Screen Diagnostics',
      issues: [],
      liveSnapshot: EMPTY_SNAPSHOT,
      updateLiveSnapshot: () => {},
      reportFieldStatus: () => {},
      clearScreenIssues: () => {},
      isDrawerOpen: false,
      openSupportDrawer: () => {},
      closeSupportDrawer: () => {},
      preloadedPrompt: '',
    };
  }
  return ctx;
};

export interface ScreenDiagnosticProviderProps {
  currentScreenKey: string;
  currentScreenTitle: string;
  children: React.ReactNode;
}

export const ScreenDiagnosticProvider: React.FC<ScreenDiagnosticProviderProps> = ({
  currentScreenKey,
  currentScreenTitle,
  children,
}) => {
  const [issuesMap, setIssuesMap] = useState<Map<string, ScreenFieldIssue>>(new Map());
  const [liveSnapshot, setLiveSnapshot] = useState<LiveScreenSnapshot>(EMPTY_SNAPSHOT);
  const [isDrawerOpen, setIsDrawerOpen] = useState(false);
  const [preloadedPrompt, setPreloadedPrompt] = useState('');

  // Clear issues and live snapshot when navigating between screens
  useEffect(() => {
    setIssuesMap(new Map());
    setLiveSnapshot(EMPTY_SNAPSHOT);
  }, [currentScreenKey]);

  const updateLiveSnapshot = useCallback(
    (patch: Partial<LiveScreenSnapshot>, fieldSensitivityMap?: Record<string, string>) => {
      setLiveSnapshot((prev) => ({
        ...prev,
        ...patch,
        activeFiltersSummary:
          patch.activeFiltersSummary !== undefined
            ? sanitizeFiltersSummary(patch.activeFiltersSummary, fieldSensitivityMap)
            : prev.activeFiltersSummary,
        selectedEntityLabel:
          patch.selectedEntityLabel !== undefined
            ? sanitizeLabel(patch.selectedEntityLabel)
            : prev.selectedEntityLabel,
        missingRequiredFields: patch.missingRequiredFields ?? prev.missingRequiredFields,
        updatedAtIso: new Date().toISOString(),
      }));
    },
    []
  );

  const reportFieldStatus = useCallback((issue: ScreenFieldIssue, isValid: boolean) => {
    setIssuesMap((prev) => {
      const next = new Map(prev);
      if (isValid) {
        next.delete(issue.fieldName);
      } else {
        next.set(issue.fieldName, issue);
      }
      return next;
    });
  }, []);

  const clearScreenIssues = useCallback(() => {
    setIssuesMap(new Map());
  }, []);

  const openSupportDrawer = useCallback((initialPrompt?: string) => {
    if (initialPrompt) setPreloadedPrompt(initialPrompt);
    setIsDrawerOpen(true);
  }, []);

  const closeSupportDrawer = useCallback(() => {
    setIsDrawerOpen(false);
    setPreloadedPrompt('');
  }, []);

  const issues = Array.from(issuesMap.values());

  return (
    <ScreenDiagnosticContext.Provider
      value={{
        screenKey: currentScreenKey,
        screenTitle: currentScreenTitle,
        issues,
        liveSnapshot,
        updateLiveSnapshot,
        reportFieldStatus,
        clearScreenIssues,
        isDrawerOpen,
        openSupportDrawer,
        closeSupportDrawer,
        preloadedPrompt,
      }}
    >
      {children}
    </ScreenDiagnosticContext.Provider>
  );
};
