import React from 'react';
import { Pin, ArrowUpDown, ExternalLink } from 'lucide-react';
import { VortexThemeTokens } from '../vortex-tokens';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexGridColumnConfig } from './types';
import { renderGridCell } from './GridCellRenderer';

export interface GridTableProps {
  processedRows: Record<string, any>[];
  visibleColumns: VortexGridColumnConfig[];
  selectedIds: any[];
  activeFocusId?: string | number;
  rowPadClass: string;
  sortConfig: { key: string; asc: boolean };
  resizingCol: { key: string; width: number } | null;
  getRowId: (r: Record<string, any>, idx: number) => any;
  onToggleSelectAll: () => void;
  onToggleRowSelection: (id: any) => void;
  onSortChange: (key: string) => void;
  onTogglePinColumn: (key: string) => void;
  onStartColumnResize: (e: any, col: VortexGridColumnConfig) => void;
  onResetColumnWidth: (key: string) => void;
  onSelectRow?: (id: any, row: any) => void;
  onSelectUnit?: (id: any) => void;
  onDrillDownRow?: (row: any) => void;
  onDrillDownUnit?: (row: any) => void;
  tokens: VortexThemeTokens;
}

export const GridTable: React.FC<GridTableProps> = ({
  processedRows,
  visibleColumns,
  selectedIds,
  activeFocusId,
  rowPadClass,
  sortConfig,
  resizingCol,
  getRowId,
  onToggleSelectAll,
  onToggleRowSelection,
  onSortChange,
  onTogglePinColumn,
  onStartColumnResize,
  onResetColumnWidth,
  onSelectRow,
  onSelectUnit,
  onDrillDownRow,
  onDrillDownUnit,
  tokens,
}) => {
  const { isEnglish, t } = useVortexI18n();

  return (
    <div
      className="overflow-x-auto border rounded-[6px]"
      style={{ borderColor: tokens.borderDefault }}
    >
      <table className="w-full text-left border-collapse">
        <thead>
          <tr
            className="border-b text-[10px] font-mono uppercase select-none"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textMuted,
            }}
          >
            <th
              className="py-2.5 px-2.5 w-10 sticky left-0 z-20"
              style={{ backgroundColor: tokens.bgElevated }}
            >
              <input
                type="checkbox"
                checked={
                  processedRows.length > 0 && selectedIds.length === processedRows.length
                }
                onChange={onToggleSelectAll}
                aria-label={isEnglish ? 'Select all rows' : 'Seleccionar todas las filas'}
              />
            </th>
            {visibleColumns.map((col, colIdx) => {
              let leftOffset = 38;
              if (col.pinned) {
                for (let i = 0; i < colIdx; i++) {
                  if (visibleColumns[i].pinned) leftOffset += visibleColumns[i].width || 160;
                }
              }
              const isResizingThis = resizingCol?.key === col.key;

              return (
                <th
                  key={col.key}
                  style={{
                    width: col.width,
                    minWidth: col.width,
                    maxWidth: col.width,
                    left: col.pinned ? leftOffset : undefined,
                    backgroundColor: isResizingThis ? tokens.bgSubtle : tokens.bgElevated,
                    borderRight: `1px solid ${
                      isResizingThis ? tokens.accentPrimary : tokens.borderDefault
                    }`,
                    boxShadow: col.pinned
                      ? '2px 0 5px -2px color-mix(in srgb, var(--vtx-textPrimary) 18%, transparent)'
                      : undefined,
                  }}
                  className={`py-2.5 pl-2.5 pr-4 relative group ${
                    col.pinned ? 'sticky z-20' : ''
                  }`}
                >
                  <div className="flex items-center justify-between gap-1">
                    <button
                      type="button"
                      onClick={() => onSortChange(col.key)}
                      className="inline-flex items-center gap-1 font-bold hover:opacity-80 truncate"
                      style={{
                        color:
                          sortConfig.key === col.key
                            ? tokens.accentPrimary
                            : tokens.textSecondary,
                      }}
                    >
                      <span className="truncate">{col.label}</span>
                      <ArrowUpDown className="w-3 h-3 opacity-70 shrink-0" />
                    </button>

                    <div className="flex items-center gap-1 shrink-0">
                      {isResizingThis && (
                        <span
                          className="px-1 py-0.2 rounded text-[9px] font-mono font-bold tabular-nums"
                          style={{
                            backgroundColor: tokens.accentPrimary,
                            color: tokens.accentPrimaryFg,
                          }}
                        >
                          {col.width}px
                        </span>
                      )}
                      <button
                        type="button"
                        onClick={() => onTogglePinColumn(col.key)}
                        title={
                          col.pinned
                            ? t('grid.unpinColumn', 'Desfijar columna')
                            : (isEnglish ? 'Pin column to left' : 'Fijar columna a la izquierda')
                        }
                        className="p-0.5 rounded opacity-75 hover:opacity-100"
                        style={{
                          color: col.pinned ? tokens.accentPrimary : tokens.textMuted,
                        }}
                      >
                        <Pin className="w-3 h-3" />
                      </button>
                    </div>
                  </div>

                  <div
                    role="separator"
                    aria-orientation="vertical"
                    aria-label={
                      isEnglish
                        ? `Drag to resize column ${col.label}`
                        : `Arrastrar para redimensionar columna ${col.label}`
                    }
                    title={
                      isEnglish
                        ? 'Drag to adjust width · Double click to reset'
                        : 'Arrastra para ajustar ancho · Doble clic para restaurar'
                    }
                    onMouseDown={(e) => onStartColumnResize(e, col)}
                    onTouchStart={(e) => onStartColumnResize(e, col)}
                    onDoubleClick={() => onResetColumnWidth(col.key)}
                    className="absolute top-0 right-0 bottom-0 w-2.5 cursor-col-resize flex items-center justify-center z-30 group/handle"
                  >
                    <span
                      className={`w-[2px] h-full transition-colors ${
                        isResizingThis ? 'opacity-100' : 'opacity-0 group-hover:opacity-100'
                      }`}
                      style={{ backgroundColor: tokens.accentPrimary }}
                    />
                  </div>
                </th>
              );
            })}
            {(onDrillDownRow || onDrillDownUnit) && (
              <th className="py-2.5 px-2.5 text-right">Drill-Down</th>
            )}
          </tr>
        </thead>

        <tbody className="divide-y font-mono" style={{ borderColor: tokens.borderDefault }}>
          {processedRows.map((row, rIdx) => {
            const rId = getRowId(row, rIdx);
            const isSelected = selectedIds.includes(rId);
            const isFocused = activeFocusId !== undefined && rId === activeFocusId;

            return (
              <tr
                key={String(rId)}
                onClick={() => {
                  if (onSelectRow) onSelectRow(rId, row);
                  if (onSelectUnit) onSelectUnit(rId);
                }}
                className="cursor-pointer transition-colors"
                style={{
                  backgroundColor: isSelected
                    ? tokens.semanticCryoBg
                    : isFocused
                    ? tokens.bgElevated
                    : tokens.bgSurface,
                }}
              >
                <td
                  className="px-2.5 sticky left-0 z-10"
                  style={{
                    backgroundColor: isSelected ? tokens.semanticCryoBg : tokens.bgSurface,
                  }}
                  onClick={(e) => e.stopPropagation()}
                >
                  <input
                    type="checkbox"
                    checked={isSelected}
                    onChange={() => onToggleRowSelection(rId)}
                    aria-label={isEnglish ? `Select ${rId}` : `Seleccionar ${rId}`}
                  />
                </td>

                {visibleColumns.map((col, colIdx) => {
                  let leftOffset = 38;
                  if (col.pinned) {
                    for (let i = 0; i < colIdx; i++) {
                      if (visibleColumns[i].pinned) leftOffset += visibleColumns[i].width || 160;
                    }
                  }

                  const cellContent = renderGridCell(col, row, tokens);
                  const isResizingThis = resizingCol?.key === col.key;

                  return (
                    <td
                      key={col.key}
                      style={{
                        width: col.width,
                        minWidth: col.width,
                        maxWidth: col.width,
                        left: col.pinned ? leftOffset : undefined,
                        backgroundColor: col.pinned
                          ? isSelected
                            ? tokens.semanticCryoBg
                            : tokens.bgSurface
                          : undefined,
                        borderRight: isResizingThis
                          ? `1px dashed ${tokens.accentPrimary}`
                          : undefined,
                        boxShadow: col.pinned
                          ? '2px 0 5px -2px color-mix(in srgb, var(--vtx-textPrimary) 12%, transparent)'
                          : undefined,
                        color: tokens.textPrimary,
                      }}
                      className={`${rowPadClass} truncate ${
                        col.pinned ? 'sticky z-10' : ''
                      }`}
                    >
                      {cellContent}
                    </td>
                  );
                })}

                {(onDrillDownRow || onDrillDownUnit) && (
                  <td
                    className={`${rowPadClass} text-right`}
                    onClick={(e) => e.stopPropagation()}
                  >
                    <button
                      type="button"
                      onClick={() => {
                        if (onDrillDownRow) onDrillDownRow(row);
                        if (onDrillDownUnit) onDrillDownUnit(row);
                      }}
                      className="vortex-interactive px-2 py-1 rounded text-[10px] font-mono font-bold inline-flex items-center gap-1 border"
                      style={{
                        backgroundColor: tokens.bgElevated,
                        color: tokens.accentPrimary,
                        borderColor: tokens.borderDefault,
                      }}
                    >
                      <span>Drill-Down</span>
                      <ExternalLink className="w-3 h-3" />
                    </button>
                  </td>
                )}
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
};
