import React, { useState, useEffect } from 'react';
import { Database, Sparkles, FileSpreadsheet, Building } from 'lucide-react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import {
  DynamicBrowserGrid,
  useVortexTheme,
  VortexBlockShell,
  VortexErrorState,
  VortexSelect,
 useVortexI18n, } from '../components/vortex';

interface BrowsersViewProps {
  companyId?: number;
}

export const BrowsersView: React.FC<BrowsersViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  const dynamicCompanyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const currentCompanyLabel =
    dynamicCompanyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa #${selectedCompanyId}`;

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    switchCompany(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [availableBrowsers, setAvailableBrowsers] = useState<string[]>([]);
  const [selectedKey, setSelectedKey] = useState<string>('');
  const [error, setError] = useState<string | null>(null);

  const loadBrowsers = () => {
    setError(null);
    api
      .getAvailableBrowsers()
      .then((keys: string[]) => {
        setAvailableBrowsers(keys);
        if (keys.length > 0 && !keys.includes(selectedKey)) {
          setSelectedKey(keys[0]);
        }
      })
      .catch((err: unknown) => {
        setError(err instanceof Error ? err.message : 'Error al cargar navegadores de consulta');
      });
  };

  useEffect(() => {
    loadBrowsers();
  }, [selectedKey]);

  return (
    <div className="space-y-6 animate-in fade-in duration-200">
      <VortexBlockShell
        blockId="blk-generic-browsers"
        code="BRW-01"
        title={t('Navegador Universal de Consultas (Browsers)')}
        subtitle={t('Exploración tabular dinámica de alto desempeño, filtrado multicolumna, paginación en servidor y exportación estándar.')}
        businessRulesKey="Master.GridBrowser"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentCompanyLabel}</span>
              </div>
            )}

            <div className="flex items-center gap-1.5">
              <span
                style={{ color: tokens.textSecondary }}
                className="text-xs font-semibold uppercase tracking-wider"
              >
                Navegador:
              </span>
              <div className="w-64">
                <VortexSelect
                  value={selectedKey}
                  onChange={(val) => setSelectedKey(val)}
                  options={availableBrowsers.map((b) => ({ value: b, label: b }))}
                  size="sm"
                />
              </div>
            </div>
          </div>
        }
      />

      <div className="grid grid-cols-1 md:grid-cols-3 gap-3">
        <div
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
          className="p-4 border rounded-xl flex items-center gap-3"
        >
          <Sparkles style={{ color: tokens.accentPrimary }} className="w-5 h-5 shrink-0" />
          <div className="text-xs">
            <span style={{ color: tokens.textSecondary }} className="block">
              Grilla Basada en Esquemas
            </span>
            <strong style={{ color: tokens.textPrimary }}>
              Columnas dinámicas, tipos de datos y formatos automáticos
            </strong>
          </div>
        </div>

        <div
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
          className="p-4 border rounded-xl flex items-center gap-3"
        >
          <Database style={{ color: tokens.semanticOkText }} className="w-5 h-5 shrink-0" />
          <div className="text-xs">
            <span style={{ color: tokens.textSecondary }} className="block">
              Flujo de Datos Optimizado
            </span>
            <strong style={{ color: tokens.textPrimary }}>
              Paginación server-side y streaming eficiente de registros
            </strong>
          </div>
        </div>

        <div
          style={{
            backgroundColor: tokens.bgSurface,
            borderColor: tokens.borderDefault,
          }}
          className="p-4 border rounded-xl flex items-center gap-3"
        >
          <FileSpreadsheet style={{ color: tokens.semanticWarnText }} className="w-5 h-5 shrink-0" />
          <div className="text-xs">
            <span style={{ color: tokens.textSecondary }} className="block">
              Exportación Universal
            </span>
            <strong style={{ color: tokens.textPrimary }}>
              Generación instantánea de reportes en Excel y CSV
            </strong>
          </div>
        </div>
      </div>

      {error && (
        <VortexErrorState
          title={t('Error en Navegadores de Consulta')}
          message={error}
          onRetry={loadBrowsers}
        />
      )}

      <DynamicBrowserGrid
        key={`${selectedKey}-${selectedCompanyId}`}
        browserKey={selectedKey}
        companyId={selectedCompanyId}
      />
    </div>
  );
};
