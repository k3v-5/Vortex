import React from 'react';
import {
  Filter,
  Download,
  RefreshCw,
  Table as TableIcon,
} from 'lucide-react';
import { BrowserMetadata } from '../../../types/modular-engine';
import { VortexThemeTokens } from '../../vortex/vortex-tokens';
import { useVortexI18n, VortexBusinessRulesButton } from '../../vortex';
import { VortexButton } from '../../vortex/VortexCoreComponents';

export interface DynamicBrowserHeaderProps {
  browserKey: string;
  metadata: BrowserMetadata | null;
  customTitle?: string;
  totalCount: number;
  density: 'compact' | 'standard' | 'comfortable';
  onDensityChange: (d: 'compact' | 'standard' | 'comfortable') => void;
  hideFilters: boolean;
  showFiltersPanel: boolean;
  onToggleFiltersPanel: () => void;
  isLoading: boolean;
  isExporting: boolean;
  canExport: boolean;
  dataLength: number;
  onRefresh: () => void;
  onExportCsv: () => void;
  tokens: VortexThemeTokens;
}

export const DynamicBrowserHeader: React.FC<DynamicBrowserHeaderProps> = ({
  browserKey,
  metadata,
  customTitle,
  totalCount,
  density,
  onDensityChange,
  hideFilters,
  showFiltersPanel,
  onToggleFiltersPanel,
  isLoading,
  isExporting,
  canExport,
  dataLength,
  onRefresh,
  onExportCsv,
  tokens,
}) => {
  const { t } = useVortexI18n();

  return (
    <div
      className="px-4 py-3 border-b flex flex-wrap items-center justify-between gap-3"
      style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
    >
      <div className="flex items-center gap-2.5 min-w-0">
        <div
          className="p-2 rounded-[6px] border shrink-0"
          style={{
            backgroundColor: tokens.semanticCryoBg,
            color: tokens.semanticCryoText,
            borderColor: tokens.semanticCryoBorder,
          }}
        >
          <TableIcon className="w-4 h-4" />
        </div>
        <div className="min-w-0">
          <div className="flex items-center gap-2 flex-wrap">
            <span
              className="text-[10px] font-mono font-bold px-1.5 py-0.5 rounded"
              style={{
                backgroundColor: tokens.bgSurface,
                color: tokens.accentPrimary,
                border: `1px solid ${tokens.borderDefault}`,
              }}
            >
              BRW · {browserKey.toUpperCase()}
            </span>
            <h2
              className="text-sm font-bold tracking-tight truncate"
              style={{ color: tokens.textPrimary }}
            >
              {customTitle || metadata?.title || `${t('grid.browserTitle', 'Navegador')}: ${browserKey}`}
            </h2>
          </div>
          <p
            className="text-[11px] font-mono flex items-center gap-2 mt-0.5"
            style={{ color: tokens.textSecondary }}
          >
            <span>{t('grid.liveRecords', 'Live Operational Records')}</span>
            <span>&bull;</span>
            <span className="font-bold tabular-nums" style={{ color: tokens.accentPrimary }}>
              {totalCount} {t('grid.recordsFound', 'active records')}
            </span>
          </p>
        </div>
      </div>

      <div className="flex flex-wrap items-center gap-1.5">
        <VortexBusinessRulesButton
          screenKey={browserKey}
          moduleTitle={customTitle || metadata?.title || browserKey}
          size="sm"
          tokens={tokens}
        />

        <div
          className="flex items-center gap-0.5 p-0.5 rounded border"
          style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
        >
          {[
            { id: 'compact' as const, label: t('grid.compact', 'Compacta') },
            { id: 'standard' as const, label: t('grid.standard', 'Estándar') },
            { id: 'comfortable' as const, label: t('grid.comfortable', 'Cómoda') },
          ].map((d) => (
            <VortexButton
              key={d.id}
              variant={density === d.id ? 'primary' : 'ghost'}
              size="xs"
              onClick={() => onDensityChange(d.id)}
              data-vtx-tooltip={t('grid.densityTooltip', 'Densidad de tabla: {density}', {
                density: d.label,
              })}
              className="!min-h-[24px] !px-2 !py-0.5 !text-[10px] !font-mono !font-semibold !border-transparent"
              tokens={tokens}
            >
              {d.label}
            </VortexButton>
          ))}
        </div>

        {!hideFilters && metadata?.filters && metadata.filters.length > 0 && (
          <VortexButton
            variant={showFiltersPanel ? 'primary' : 'secondary'}
            size="sm"
            icon={Filter}
            tooltip={t('grid.toggleFiltersTooltip', 'Mostrar u ocultar panel de filtros')}
            onClick={onToggleFiltersPanel}
            tokens={tokens}
          >
            {t('common.filter', 'Filtros')}
          </VortexButton>
        )}

        <VortexButton
          variant="secondary"
          size="sm"
          icon={RefreshCw}
          tooltip={t('grid.refreshTooltip', 'Recargar registros del navegador')}
          loading={isLoading}
          onClick={onRefresh}
          tokens={tokens}
        >
          {t('common.refresh', 'Actualizar')}
        </VortexButton>

        {metadata?.allowExport !== false && (
          <VortexButton
            variant="cryo"
            size="sm"
            icon={Download}
            tooltip={t('grid.exportCsvTooltip', 'Exportar consulta actual a CSV')}
            requires="export"
            permissionScreenKey={browserKey}
            loading={isExporting}
            disabled={dataLength === 0 || !canExport}
            onClick={canExport ? onExportCsv : undefined}
            tokens={tokens}
          >
            {t('grid.exportExcel', 'Exportar CSV')}
          </VortexButton>
        )}
      </div>
    </div>
  );
};
