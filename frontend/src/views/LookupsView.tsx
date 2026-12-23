import React, { useState, useEffect } from 'react';
import { Sparkles, ExternalLink, CheckCircle2, Building } from 'lucide-react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { LookupItem } from '../types/modular-engine';
import {
  LookupPicker,
  useVortexTheme,
  VortexBlockShell,
  VortexErrorState,
  VortexSelect, useVortexI18n,
} from '../components/vortex';

interface LookupsViewProps {
  companyId?: number;
}

export const LookupsView: React.FC<LookupsViewProps> = ({ companyId: propCompanyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(propCompanyId || 1);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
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

  const [availableKeys, setAvailableKeys] = useState<string[]>([]);
  const [selectedKey, setSelectedKey] = useState<string>('');
  const [pickedItem, setPickedItem] = useState<LookupItem | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadLookups = () => {
    setError(null);
    api
      .getAvailableLookups()
      .then((keys: string[]) => {
        setAvailableKeys(keys);
        if (keys.length > 0 && !keys.includes(selectedKey)) {
          setSelectedKey(keys[0]);
        }
      })
      .catch((err: unknown) => {
        setError(err instanceof Error ? err.message : 'Error al cargar catálogos disponibles');
      });
  };

  useEffect(() => {
    loadLookups();
  }, [selectedKey]);

  return (
    <VortexBlockShell
      blockId="blk-generic-lookups"
      code="MST-12"
      title={t('Buscador Universal de Catálogos y Entidades')}
      subtitle={t('Búsqueda modal con debounce, exploración multicomponente en catálogos y navegación completa por teclado')}
      businessRulesKey="Master.LookupSelector"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-3">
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

          <div className="flex items-center gap-2">
            <span
              style={{ color: tokens.textSecondary }}
              className="text-xs font-semibold uppercase tracking-wider"
            >
              Catálogo:
            </span>
            <div className="w-56">
              <VortexSelect
                value={selectedKey}
                onChange={(val) => {
                  setSelectedKey(val);
                  setPickedItem(null);
                }}
                options={availableKeys.map((k) => ({ value: k, label: k }))}
                size="sm"
              />
            </div>
          </div>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <VortexErrorState
            title={t('Error en Catálogos Disponibles')}
            message={error}
            onRetry={loadLookups}
          />
        )}
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <div
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
            className="border p-6 rounded-xl shadow-sm space-y-5"
          >
            <h2
              style={{ color: tokens.textPrimary }}
              className="text-base font-bold flex items-center gap-2"
            >
              <Sparkles style={{ color: tokens.accentPrimary }} className="w-4 h-4" />
              <span>Selector Interactivo de Catálogo</span>
            </h2>
            <p style={{ color: tokens.textSecondary }} className="text-xs leading-relaxed">
              Haga clic en el campo para abrir el selector modal. Admite consultas con debounce, filtros por columna y navegación por teclado (Arriba, Abajo, Enter, Esc).
            </p>

            <div
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
              }}
              className="p-4 border rounded-xl space-y-3"
            >
              <LookupPicker
                key={`${selectedKey}-${selectedCompanyId}`}
                lookupKey={selectedKey}
                label={`Catálogo: ${selectedKey}`}
                companyId={selectedCompanyId}
                placeholder={t('Haga clic para buscar o seleccionar registro...')}
                onSelect={(item) => setPickedItem(item)}
              />
            </div>

            <div className="flex items-center gap-3 pt-2">
              <a
                href={`/popup-picker?key=${selectedKey}&companyId=${selectedCompanyId}`}
                target="_blank"
                rel="noopener noreferrer"
                style={{ color: tokens.accentPrimary }}
                className="inline-flex items-center gap-1.5 text-xs font-semibold hover:underline"
              >
                <ExternalLink className="w-3.5 h-3.5" />
                Abrir como Ventana Emergente
              </a>
            </div>
          </div>

          <div
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: tokens.borderDefault,
            }}
            className="border p-6 rounded-xl shadow-sm space-y-4"
          >
            <h2
              style={{ color: tokens.textPrimary }}
              className="text-base font-bold flex items-center gap-2"
            >
              <CheckCircle2 style={{ color: tokens.semanticOkText }} className="w-4 h-4" />
              <span>Detalles del Elemento Seleccionado</span>
            </h2>
            <p style={{ color: tokens.textSecondary }} className="text-xs">
              Estructura de datos normalizada retornada al seleccionar el elemento.
            </p>

            {pickedItem ? (
              <div
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                }}
                className="p-4 border rounded-xl space-y-3"
              >
                <div className="flex items-center justify-between border-b pb-2" style={{ borderColor: tokens.borderDefault }}>
                  <span style={{ color: tokens.textSecondary }} className="text-xs">
                    Identificador (ID):
                  </span>
                  <span
                    style={{ color: tokens.textPrimary }}
                    className="font-mono font-bold text-sm"
                  >
                    {pickedItem.id}
                  </span>
                </div>
                {pickedItem.code && (
                  <div className="flex items-center justify-between border-b pb-2" style={{ borderColor: tokens.borderDefault }}>
                    <span style={{ color: tokens.textSecondary }} className="text-xs">
                      Código / Clave:
                    </span>
                    <span
                      style={{ color: tokens.textPrimary }}
                      className="font-mono font-semibold text-xs"
                    >
                      {pickedItem.code}
                    </span>
                  </div>
                )}
                <div className="flex items-start justify-between border-b pb-2" style={{ borderColor: tokens.borderDefault }}>
                  <span style={{ color: tokens.textSecondary }} className="text-xs">
                    
                    {t('Descripción:')}
                  </span>
                  <span
                    style={{ color: tokens.textPrimary }}
                    className="font-semibold text-xs text-right max-w-[65%]"
                  >
                    {pickedItem.description}
                  </span>
                </div>
                {pickedItem.additionalData && Object.keys(pickedItem.additionalData).length > 0 && (
                  <div className="pt-2">
                    <span style={{ color: tokens.textSecondary }} className="text-[11px] font-semibold block mb-2">
                      Metadatos Extendidos:
                    </span>
                    <pre
                      style={{
                        backgroundColor: tokens.bgSurface,
                        borderColor: tokens.borderDefault,
                        color: tokens.textPrimary,
                      }}
                      className="p-3 border rounded-lg text-[10px] font-mono overflow-x-auto"
                    >
                      {JSON.stringify(pickedItem.additionalData, null, 2)}
                    </pre>
                  </div>
                )}
              </div>
            ) : (
              <div
                style={{
                  backgroundColor: tokens.bgElevated,
                  borderColor: tokens.borderDefault,
                  color: tokens.textMuted,
                }}
                className="p-8 border rounded-xl text-center text-xs italic"
              >
                Ningún elemento seleccionado. Utilice el selector de la izquierda para seleccionar una entidad.
              </div>
            )}
          </div>
        </div>
      </div>
    </VortexBlockShell>
  );
};
