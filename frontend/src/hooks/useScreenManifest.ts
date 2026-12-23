import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId } from '../api/client';
import type { EffectiveScreenManifestDto } from '../types/screen-control';

const manifestCache = new Map<string, EffectiveScreenManifestDto>();

export function useScreenManifest(screenKey?: string) {
  const companyId = getActiveCompanyId();
  const cacheKey = `${companyId}:${screenKey || ''}`;

  const [manifest, setManifest] = useState<EffectiveScreenManifestDto | null>(() =>
    screenKey ? manifestCache.get(cacheKey) || null : null
  );
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadManifest = useCallback(async (forceRefresh = false) => {
    if (!screenKey) {
      setManifest(null);
      return;
    }

    if (!forceRefresh && manifestCache.has(cacheKey)) {
      setManifest(manifestCache.get(cacheKey)!);
      return;
    }

    setLoading(true);
    setError(null);
    try {
      const data = await api.screenControl.getEffectiveManifest(screenKey);
      manifestCache.set(cacheKey, data);
      setManifest(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo cargar el manifiesto de pantalla.');
    } finally {
      setLoading(false);
    }
  }, [screenKey, cacheKey]);

  useEffect(() => {
    void loadManifest(false);
  }, [loadManifest]);

  return {
    manifest,
    loading,
    error,
    reload: () => loadManifest(true),
  };
}
