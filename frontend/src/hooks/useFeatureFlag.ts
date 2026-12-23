import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId } from '../api/client';
import type { EffectiveFeatureFlagsDto } from '../types/screen-control';

const flagsCache = new Map<number, EffectiveFeatureFlagsDto>();

export function clearFeatureFlagsCache(companyId?: number) {
  if (companyId && companyId > 0) {
    flagsCache.delete(companyId);
  } else {
    flagsCache.clear();
  }
}

export function useFeatureFlag(companyIdOverride?: number) {
  const companyId = companyIdOverride || getActiveCompanyId() || 1;
  const [flags, setFlags] = useState<EffectiveFeatureFlagsDto | null>(() => flagsCache.get(companyId) || null);
  const [loading, setLoading] = useState<boolean>(false);

  const reload = useCallback(async (forceRefresh = false) => {
    if (!forceRefresh && flagsCache.has(companyId)) {
      setFlags(flagsCache.get(companyId)!);
      return;
    }
    setLoading(true);
    try {
      const data = await api.screenControl.getEffectiveFlags();
      flagsCache.set(companyId, data);
      setFlags(data);
    } catch {
      // Keep graceful defaults when offline or unauthenticated
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void reload(false);
  }, [reload]);

  const isEnabled = useCallback(
    (flagKey: string, fallback = false): boolean => {
      const match = flags?.flags.find((f) => f.flagKey.toLowerCase() === flagKey.toLowerCase());
      return match ? match.isEnabled : fallback;
    },
    [flags]
  );

  const getFlagValue = useCallback(
    (flagKey: string, fallback = ''): string => {
      const match = flags?.flags.find((f) => f.flagKey.toLowerCase() === flagKey.toLowerCase());
      return match ? match.flagValue : fallback;
    },
    [flags]
  );

  return {
    flags,
    loading,
    llmMode: flags?.llmMode || 'LOCAL_LLM',
    ragEnabled: flags?.ragEnabled ?? true,
    uiFocusEnabled: flags?.uiFocusEnabled ?? true,
    visualGuidesEnabled: flags?.visualGuidesEnabled ?? true,
    allowRecordLevelLookup: flags?.allowRecordLevelLookup ?? true,
    piiMaskingRequired: flags?.piiMaskingRequired ?? true,
    isEnabled,
    getFlagValue,
    reload: () => reload(true),
  };
}
