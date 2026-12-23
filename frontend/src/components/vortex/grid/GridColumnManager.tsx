import React from 'react';
import { Pin } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexGridColumnConfig } from './types';

export interface GridColumnManagerProps {
  columns: VortexGridColumnConfig[];
  onToggleVisible: (key: string) => void;
  onMoveColumn: (index: number, direction: number) => void;
  onTogglePin: (key: string) => void;
  onRestoreDefaults: () => void;
  tokens: VortexThemeTokens;
}

export const GridColumnManager: React.FC<GridColumnManagerProps> = ({
  columns,
  onToggleVisible,
  onMoveColumn,
  onTogglePin,
  onRestoreDefaults,
  tokens,
}) => {
  const { isEnglish } = useVortexI18n();

  return (
    <div
      className="p-3 rounded border space-y-2.5 vortex-view-enter"
      style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.accentPrimary }}
    >
      <div className="flex items-center justify-between text-xs font-mono">
        <span className="font-bold" style={{ color: tokens.textPrimary }}>
          {isEnglish
            ? 'Column Manager (Order, Sticky Pin, Visibility · Drag column right edge to resize)'
            : 'Configurador de Columnas (Orden, Fijar Sticky, Visibilidad · Arrastra el borde derecho de cada columna para redimensionar)'}
        </span>
        <button
          type="button"
          onClick={onRestoreDefaults}
          className="text-[11px] underline"
          style={{ color: tokens.accentPrimary }}
        >
          {isEnglish ? 'Restore defaults' : 'Restaurar por defecto'}
        </button>
      </div>
      <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
        {columns.map((col, idx) => (
          <div
            key={col.key}
            className="p-2 rounded border flex items-center justify-between gap-1 text-[11px] font-mono min-w-0"
            style={{
              backgroundColor: tokens.bgSurface,
              borderColor: col.pinned ? tokens.accentPrimary : tokens.borderDefault,
            }}
          >
            <label className="flex items-center gap-1.5 truncate cursor-pointer">
              <input
                type="checkbox"
                checked={col.visible !== false}
                onChange={() => onToggleVisible(col.key)}
              />
              <span className="truncate font-semibold">{col.label}</span>
            </label>
            <div className="flex items-center gap-1 shrink-0">
              <button
                type="button"
                title={isEnglish ? 'Move left' : 'Mover a la izquierda'}
                disabled={idx === 0}
                onClick={() => onMoveColumn(idx, -1)}
                className="px-1 rounded border disabled:opacity-30"
                style={{ borderColor: tokens.borderDefault }}
              >
                ←
              </button>
              <button
                type="button"
                title={isEnglish ? 'Move right' : 'Mover a la derecha'}
                disabled={idx === columns.length - 1}
                onClick={() => onMoveColumn(idx, 1)}
                className="px-1 rounded border disabled:opacity-30"
                style={{ borderColor: tokens.borderDefault }}
              >
                →
              </button>
              <button
                type="button"
                title={isEnglish ? 'Pin / Unpin column' : 'Fijar / Desfijar columna'}
                onClick={() => onTogglePin(col.key)}
                className="p-1 rounded border"
                style={{
                  backgroundColor: col.pinned ? tokens.accentPrimary : 'transparent',
                  color: col.pinned ? tokens.accentPrimaryFg : tokens.textSecondary,
                  borderColor: tokens.borderDefault,
                }}
              >
                <Pin className="w-3 h-3" />
              </button>
              <span
                className="px-1.5 py-0.5 rounded text-[10px] tabular-nums"
                style={{ backgroundColor: tokens.bgElevated, color: tokens.textMuted }}
              >
                {col.width}px
              </span>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
};
