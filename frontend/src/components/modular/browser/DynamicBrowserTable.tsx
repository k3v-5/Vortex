import React from 'react';
import {
  ArrowUpDown,
  ArrowUp,
  ArrowDown,
  Pin,
} from 'lucide-react';
import { BrowserColumn } from '../../../types/modular-engine';
import { VortexThemeTokens } from '../../vortex/vortex-tokens';
import { useVortexI18n } from '../../vortex';
import {
  VortexSpinner,
  VortexEmptyState,
} from '../../vortex/VortexCoreComponents';
import { VortexDataTable, VortexIconButton } from '../../vortex/VortexFormPrimitives';
import { formatBrowserCellValue } from './browserCellFormatter';

export interface DynamicBrowserTableProps {
  columns?: BrowserColumn[];
  data: Record<string, unknown>[];
  isLoading: boolean;
  sortColumn?: string;
  sortDescending: boolean;
  pinnedFields: string[];
  rowPadClass: string;
  onSort: (column: BrowserColumn) => void;
  onTogglePin: (field: string, e: React.MouseEvent) => void;
  onRowClick?: (row: Record<string, unknown>) => void;
  onRefresh: () => void;
  tokens: VortexThemeTokens;
}

export const DynamicBrowserTable: React.FC<DynamicBrowserTableProps> = ({
  columns,
  data,
  isLoading,
  sortColumn,
  sortDescending,
  pinnedFields,
  rowPadClass,
  onSort,
  onTogglePin,
  onRowClick,
  onRefresh,
  tokens,
}) => {
  const { t } = useVortexI18n();

  return (
    <div className="flex-1 overflow-x-auto relative">
      {isLoading && (
        <div
          className="absolute inset-0 backdrop-blur-[1px] flex items-center justify-center z-10"
          style={{ backgroundColor: 'color-mix(in srgb, var(--vtx-bgCanvas) 35%, transparent)' }}
        >
          <div
            className="px-4 py-2 rounded-[6px] border shadow-xl"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderStrong }}
          >
            <VortexSpinner variant="radar" size="sm" label={t('common.syncing', 'Syncing records...')} tokens={tokens} />
          </div>
        </div>
      )}

      <VortexDataTable tokens={tokens} className="rounded-none border-0">
        <thead>
          <tr
            className="border-b uppercase text-[10px] font-mono tracking-wider select-none"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
              color: tokens.textMuted,
            }}
          >
            {columns?.map((col) => {
              const isSorted = sortColumn === col.field;
              const isPinned = pinnedFields.includes(col.field);
              const alignmentClass =
                col.alignment === 'center'
                  ? 'text-center'
                  : col.alignment === 'right'
                  ? 'text-right'
                  : 'text-left';

              return (
                <th
                  key={col.field}
                  onClick={() => onSort(col)}
                  style={{
                    backgroundColor: tokens.bgElevated,
                    borderRight: `1px solid ${tokens.borderDefault}`,
                  }}
                  className={`px-3.5 py-2.5 cursor-pointer transition-colors ${alignmentClass} ${
                    isPinned ? 'sticky left-0 z-20' : ''
                  }`}
                >
                  <div className="flex items-center justify-between gap-1.5">
                    <span
                      className="font-bold truncate"
                      style={{
                        color: isSorted ? tokens.accentPrimary : tokens.textSecondary,
                      }}
                    >
                      {col.header}
                    </span>
                    <div className="flex items-center gap-1 shrink-0">
                      {isSorted ? (
                        sortDescending ? (
                          <ArrowDown className="w-3 h-3" style={{ color: tokens.accentPrimary }} />
                        ) : (
                          <ArrowUp className="w-3 h-3" style={{ color: tokens.accentPrimary }} />
                        )
                      ) : (
                        <ArrowUpDown className="w-3 h-3 opacity-60" />
                      )}
                      <VortexIconButton
                        icon={Pin}
                        variant={isPinned ? 'primary' : 'ghost'}
                        size="xs"
                        ariaLabel={isPinned ? t('grid.unpinColumn', 'Unpin column') : t('grid.pinColumn', 'Pin column')}
                        title={isPinned ? t('grid.unpinColumn', 'Unpin column') : t('grid.pinColumn', 'Pin column')}
                        onClick={(e) => onTogglePin(col.field, e)}
                        tokens={tokens}
                      />
                    </div>
                  </div>
                </th>
              );
            })}
          </tr>
        </thead>

        <tbody className="divide-y font-mono" style={{ borderColor: tokens.borderDefault }}>
          {data.length === 0 && !isLoading ? (
            <tr>
              <td colSpan={columns?.length || 1} className="p-4">
                <VortexEmptyState
                  title={t('grid.emptyTitle', 'No records matching current filters')}
                  description={t('grid.emptySubtitle', 'Adjust search criteria or refresh to synchronize.')}
                  actionLabel={t('common.refresh', 'Refresh Catalog')}
                  onAction={onRefresh}
                  tokens={tokens}
                />
              </td>
            </tr>
          ) : (
            data.map((row, rowIdx) => (
              <tr
                key={String(row.Id || row.ID || rowIdx)}
                onClick={() => onRowClick?.(row)}
                className={`transition-colors ${onRowClick ? 'cursor-pointer' : ''}`}
                style={{ backgroundColor: tokens.bgSurface }}
              >
                {columns?.map((col) => {
                  const isPinned = pinnedFields.includes(col.field);
                  const alignmentClass =
                    col.alignment === 'center'
                      ? 'text-center'
                      : col.alignment === 'right'
                      ? 'text-right'
                      : 'text-left';

                  return (
                    <td
                      key={col.field}
                      style={{
                        color: tokens.textPrimary,
                        backgroundColor: isPinned ? tokens.bgSurface : undefined,
                      }}
                      className={`${rowPadClass} ${alignmentClass} ${
                        isPinned ? 'sticky left-0 z-10 font-bold' : ''
                      }`}
                    >
                      {formatBrowserCellValue(row[col.field], col, tokens)}
                    </td>
                  );
                })}
              </tr>
            ))
          )}
        </tbody>
      </VortexDataTable>
    </div>
  );
};
