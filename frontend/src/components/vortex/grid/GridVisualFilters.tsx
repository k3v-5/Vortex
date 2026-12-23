import React from 'react';
import { SlidersHorizontal } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexI18n } from '../VortexI18nContext';

export interface GridVisualFiltersProps {
  advCryoOnly: boolean;
  advHighMargin: boolean;
  advOverweightOnly: boolean;
  onToggleCryo: () => void;
  onToggleHighMargin: () => void;
  onToggleOverweight: () => void;
  onClearFilters: () => void;
  tokens: VortexThemeTokens;
}

export const GridVisualFilters: React.FC<GridVisualFiltersProps> = ({
  advCryoOnly,
  advHighMargin,
  advOverweightOnly,
  onToggleCryo,
  onToggleHighMargin,
  onToggleOverweight,
  onClearFilters,
  tokens,
}) => {
  const { isEnglish } = useVortexI18n();

  return (
    <div
      className="flex flex-wrap items-center justify-between gap-2 p-2.5 rounded border"
      style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
    >
      <div className="flex flex-wrap items-center gap-1.5">
        <span
          className="text-[10px] font-mono uppercase font-bold flex items-center gap-1 mr-1"
          style={{ color: tokens.textSecondary }}
        >
          <SlidersHorizontal className="w-3 h-3" />
          {isEnglish ? 'Advanced Visual Filters:' : 'Filtros Visuales Avanzados:'}
        </span>

        <button
          type="button"
          onClick={onToggleCryo}
          className="vortex-interactive px-2 py-1 rounded text-[11px] font-mono font-semibold border"
          style={{
            backgroundColor: advCryoOnly ? tokens.semanticCryoBg : tokens.bgSurface,
            color: advCryoOnly ? tokens.semanticCryoText : tokens.textSecondary,
            borderColor: advCryoOnly ? tokens.semanticCryoBorder : tokens.borderDefault,
          }}
        >
          ❄ {isEnglish ? 'Freezing (< 0°C)' : 'Congelación (< 0°C)'}
        </button>

        <button
          type="button"
          onClick={onToggleHighMargin}
          className="vortex-interactive px-2 py-1 rounded text-[11px] font-mono font-semibold border"
          style={{
            backgroundColor: advHighMargin ? tokens.semanticOkBg : tokens.bgSurface,
            color: advHighMargin ? tokens.semanticOkText : tokens.textSecondary,
            borderColor: advHighMargin ? tokens.semanticOkBorder : tokens.borderDefault,
          }}
        >
          ▲ EBITDA ≥ 30%
        </button>

        <button
          type="button"
          onClick={onToggleOverweight}
          className="vortex-interactive px-2 py-1 rounded text-[11px] font-mono font-semibold border"
          style={{
            backgroundColor: advOverweightOnly ? tokens.semanticWarnBg : tokens.bgSurface,
            color: advOverweightOnly ? tokens.semanticWarnText : tokens.textSecondary,
            borderColor: advOverweightOnly ? tokens.semanticWarnBorder : tokens.borderDefault,
          }}
        >
          ⚖ {isEnglish ? 'Gross Mass > 40,000 kg' : 'Masa Bruta > 40,000 kg'}
        </button>
      </div>

      {(advCryoOnly || advHighMargin || advOverweightOnly) && (
        <button
          type="button"
          onClick={onClearFilters}
          className="text-[11px] font-mono underline"
          style={{ color: tokens.accentPrimary }}
        >
          {isEnglish ? 'Clear rules' : 'Limpiar reglas'}
        </button>
      )}
    </div>
  );
};
