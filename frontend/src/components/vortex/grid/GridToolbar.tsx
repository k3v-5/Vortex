import React from 'react';
import { Columns3, FileSpreadsheet, Download } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexI18n } from '../VortexI18nContext';

export interface GridToolbarProps {
  title?: string;
  subtitle: string;
  processedCount: number;
  selectedCount: number;
  density: string;
  onDensityChange: (d: string) => void;
  showColManager: boolean;
  onToggleColManager: () => void;
  onExport: (format: 'CSV' | 'JSON') => void;
  tokens: VortexThemeTokens;
}

export const GridToolbar: React.FC<GridToolbarProps> = ({
  title,
  subtitle,
  processedCount,
  selectedCount,
  density,
  onDensityChange,
  showColManager,
  onToggleColManager,
  onExport,
  tokens,
}) => {
  const { t, isEnglish } = useVortexI18n();

  return (
    <div
      className="flex flex-wrap items-center justify-between gap-2 pb-2.5 border-b"
      style={{ borderColor: tokens.borderDefault }}
    >
      <div>
        <span
          className="text-[10px] font-mono uppercase tracking-wider"
          style={{ color: tokens.accentPrimary }}
        >
          {subtitle}
        </span>
        <h3 className="text-sm font-bold mt-0.5" style={{ color: tokens.textPrimary }}>
          {title ||
            (isEnglish
              ? `Master Registry (${processedCount} records · ${selectedCount} selected)`
              : `Padrón Maestro (${processedCount} registros · ${selectedCount} seleccionados)`)}
        </h3>
      </div>

      <div className="flex flex-wrap items-center gap-1.5">
        <div
          className="flex items-center p-0.5 rounded border"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          {[
            { id: 'compact', label: t('grid.compact', 'Compacto') },
            { id: 'standard', label: t('grid.standard', 'Estándar') },
            { id: 'comfortable', label: t('grid.comfortable', 'Cómodo') },
          ].map((d) => (
            <button
              key={d.id}
              type="button"
              onClick={() => onDensityChange(d.id)}
              data-vtx-tooltip={t('grid.densityTooltip', 'Densidad de tabla: {density}', { density: d.label })}
              className="vortex-interactive px-2 py-1 rounded text-[10px] font-mono font-semibold"
              style={{
                backgroundColor: density === d.id ? tokens.accentPrimary : 'transparent',
                color: density === d.id ? tokens.accentPrimaryFg : tokens.textSecondary,
              }}
            >
              {d.label}
            </button>
          ))}
        </div>

        <button
          type="button"
          onClick={onToggleColManager}
          data-vtx-tooltip={isEnglish ? 'Configure visible columns' : 'Configurar columnas visibles'}
          className="vortex-interactive px-2.5 py-1.5 rounded border text-[11px] font-mono font-semibold inline-flex items-center gap-1.5"
          style={{
            backgroundColor: showColManager ? tokens.accentPrimary : tokens.bgElevated,
            color: showColManager ? tokens.accentPrimaryFg : tokens.textPrimary,
            borderColor: tokens.borderDefault,
          }}
        >
          <Columns3 className="w-3.5 h-3.5" />
          <span>{t('grid.columns', 'Columnas')}</span>
        </button>

        <button
          type="button"
          onClick={() => onExport('CSV')}
          data-vtx-tooltip={isEnglish ? 'Export visible records to CSV' : 'Exportar registros visibles a CSV'}
          className="vortex-interactive px-2.5 py-1.5 rounded border text-[11px] font-mono font-semibold inline-flex items-center gap-1"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
            borderColor: tokens.borderDefault,
          }}
        >
          <FileSpreadsheet className="w-3.5 h-3.5" />
          <span>CSV</span>
        </button>
        <button
          type="button"
          onClick={() => onExport('JSON')}
          data-vtx-tooltip={isEnglish ? 'Export visible records to JSON' : 'Exportar registros visibles a JSON'}
          className="vortex-interactive px-2.5 py-1.5 rounded border text-[11px] font-mono font-semibold inline-flex items-center gap-1"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
            borderColor: tokens.borderDefault,
          }}
        >
          <Download className="w-3.5 h-3.5" />
          <span>JSON</span>
        </button>
      </div>
    </div>
  );
};
