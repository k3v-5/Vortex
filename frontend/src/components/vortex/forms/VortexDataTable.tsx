import React from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexThemeTokens } from '../vortex-tokens';

export interface VortexDataTableColumn<T = any> {
  key?: string;
  id?: string;
  header: React.ReactNode;
  width?: string;
  align?: 'left' | 'center' | 'right';
  className?: string;
  sortable?: boolean;
  render?: (row: T, index: number) => React.ReactNode;
  accessor?: (keyof T & string) | ((row: T, index: number) => React.ReactNode);
}

export interface VortexDataTableProps<T = any> {
  columns?: VortexDataTableColumn<T>[];
  data?: T[];
  rowKey?: string | ((row: T, index: number) => string | number);
  keyExtractor?: (row: T, index: number) => string | number;
  dense?: boolean;
  onRowClick?: (row: T) => void;
  emptyMessage?: string;
  emptyText?: string;
  className?: string;
  tokens?: VortexThemeTokens;
  children?: React.ReactNode;
}

export function VortexDataTable<T = any>({
  columns,
  data,
  rowKey,
  keyExtractor,
  dense = false,
  onRowClick,
  emptyMessage,
  emptyText,
  className = '',
  tokens: propTokens,
  children,
}: VortexDataTableProps<T>): React.ReactElement {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const resolvedEmptyMessage = emptyText || emptyMessage || t('common.noData', 'Sin datos disponibles');

  if (children) {
    return (
      <div
        className={`w-full overflow-x-auto border rounded-[6px] font-mono ${className}`}
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
        }}
      >
        <table className="w-full text-xs border-collapse">{children}</table>
      </div>
    );
  }

  const safeData = data || [];
  const safeColumns = columns || [];

  const getRowKey = (row: T, idx: number): string | number => {
    const resolver = rowKey || keyExtractor;
    if (typeof resolver === 'function') return resolver(row, idx);
    if (typeof resolver === 'string' && row && (row as any)[resolver] !== undefined) {
      return (row as any)[resolver];
    }
    return idx;
  };

  const alignClasses = {
    left: 'text-left',
    center: 'text-center',
    right: 'text-right',
  };

  return (
    <div
      className={`w-full overflow-x-auto border rounded-[6px] font-mono ${className}`}
      style={{
        backgroundColor: tokens.bgSurface,
        borderColor: tokens.borderDefault,
      }}
    >
      <table className="w-full text-xs border-collapse">
        <thead>
          <tr
            className="border-b"
            style={{
              backgroundColor: tokens.bgElevated,
              borderColor: tokens.borderDefault,
            }}
          >
            {safeColumns.map((col, cIdx) => (
              <th
                key={col.key || col.id || `col-${cIdx}`}
                style={{ width: col.width, color: tokens.textSecondary }}
                className={`font-bold uppercase tracking-wider ${dense ? 'py-1.5 px-2 text-[10px]' : 'py-2.5 px-3 text-[11px]'} ${
                  alignClasses[col.align || 'left']
                } ${col.className || ''}`}
              >
                {col.header}
              </th>
            ))}
          </tr>
        </thead>
        <tbody className="divide-y" style={{ borderColor: tokens.borderDefault }}>
          {safeData.length === 0 ? (
            <tr>
              <td
                colSpan={safeColumns.length}
                className="py-8 text-center text-xs"
                style={{ color: tokens.textMuted }}
              >
                {resolvedEmptyMessage}
              </td>
            </tr>
          ) : (
            safeData.map((row, idx) => (
              <tr
                key={getRowKey(row, idx)}
                onClick={() => onRowClick && onRowClick(row)}
                className={`transition-colors ${onRowClick ? 'cursor-pointer hover:bg-vtx-subtle' : ''}`}
                style={{
                  color: tokens.textPrimary,
                }}
              >
                {safeColumns.map((col, cIdx) => {
                  const content = col.render
                    ? col.render(row, idx)
                    : typeof col.accessor === 'function'
                    ? col.accessor(row, idx)
                    : typeof col.accessor === 'string'
                    ? (row as any)?.[col.accessor]
                    : (row as any)?.[col.key || col.id || ''];
                  return (
                    <td
                      key={col.key || col.id || `cell-${cIdx}`}
                      className={`${dense ? 'py-1.5 px-2 text-[11px]' : 'py-2 px-3 text-xs'} ${
                        alignClasses[col.align || 'left']
                      } ${col.className || ''}`}
                    >
                      {content !== null && content !== undefined ? String(content) === '[object Object]' ? content : content : '-'}
                    </td>
                  );
                })}
              </tr>
            ))
          )}
        </tbody>
      </table>
    </div>
  );
}
