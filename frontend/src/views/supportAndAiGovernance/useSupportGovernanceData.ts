import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  SupportGovernanceDashboard,
  TenantCopilotSettings,
} from '../../types/support-copilot';

export function useSupportGovernanceData(selectedCompanyId: number) {
  const [dashboard, setDashboard] = useState<SupportGovernanceDashboard | null>(null);
  const [settings, setSettings] = useState<TenantCopilotSettings | null>(null);
  const [isLoading, setIsLoading] = useState<boolean>(false);
  const [isSavingSettings, setIsSavingSettings] = useState<boolean>(false);
  const [saveSettingsSuccess, setSaveSettingsSuccess] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setIsLoading(true);
      setError(null);
      const [dashData, settingsData] = await Promise.all([
        api.supportCopilot.getGovernanceDashboard(),
        api.supportCopilot.getTenantCopilotSettings(),
      ]);
      setDashboard(dashData);
      setSettings(settingsData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos del tablero de gobernanza.');
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  const handleSaveSettings = async () => {
    if (!settings) return;
    setIsSavingSettings(true);
    setError(null);
    try {
      const updated = await api.supportCopilot.updateTenantCopilotSettings(settings);
      setSettings(updated);
      setSaveSettingsSuccess(true);
      setTimeout(() => setSaveSettingsSuccess(false), 3000);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar configuración de políticas de IA.');
    } finally {
      setIsSavingSettings(false);
    }
  };

  return {
    dashboard,
    settings,
    setSettings,
    isLoading,
    isSavingSettings,
    saveSettingsSuccess,
    error,
    setError,
    loadData,
    handleSaveSettings,
  };
}
