import React from 'react';
import { VortexThemeTokens } from '../vortex-tokens';
import { VortexStatusBadge } from '../core/VortexStatusBadge';
import { VortexGridColumnConfig } from './types';

export interface GridCellRendererProps {
  col: VortexGridColumnConfig;
  row: Record<string, any>;
  tokens: VortexThemeTokens;
}

export const renderGridCell = (
  col: VortexGridColumnConfig,
  row: Record<string, any>,
  tokens: VortexThemeTokens
): React.ReactNode => {
  const rawVal = row[col.key];

  if (col.render) {
    return col.render(row);
  }

  if (rawVal === null || rawVal === undefined || rawVal === '') {
    return <span style={{ color: tokens.textMuted }}>—</span>;
  }

  if (col.key === 'id' || col.key === 'ID' || col.key === 'Folio') {
    return (
      <span className="font-bold" style={{ color: tokens.accentPrimary }}>
        {String(rawVal)}
      </span>
    );
  }

  if (col.dataType === 'temp' || col.key === 'tempReturn') {
    const num = Number(rawVal);
    return (
      <span
        className="tabular-nums font-bold"
        style={{
          color: num < 0 ? tokens.semanticCryoText : tokens.textPrimary,
        }}
      >
        {num.toFixed(1)} °C
      </span>
    );
  }

  if (col.dataType === 'weight' || col.key === 'grossKg') {
    const over = row.maxKg ? Number(rawVal) > Number(row.maxKg) : false;
    return (
      <span
        className="tabular-nums"
        style={{
          color: over ? tokens.semanticCritText : tokens.textPrimary,
        }}
      >
        {Number(rawVal).toLocaleString()} kg
      </span>
    );
  }

  if (col.dataType === 'currency' || col.key === 'cpk') {
    const num = Number(rawVal);
    return (
      <span className="tabular-nums font-semibold">
        {isNaN(num)
          ? String(rawVal)
          : `$${num.toLocaleString('es-MX', {
              minimumFractionDigits: 2,
              maximumFractionDigits: 2,
            })}`}
      </span>
    );
  }

  if (col.dataType === 'percent' || col.key === 'ebitdaMargin') {
    return (
      <span
        className="tabular-nums font-bold"
        style={{ color: tokens.semanticOkText }}
      >
        {rawVal}%
      </span>
    );
  }

  if (col.dataType === 'badge' || col.key === 'status' || col.key === 'Estatus') {
    return (
      <VortexStatusBadge
        status={String(rawVal)}
        size="sm"
        tokens={tokens}
      />
    );
  }

  if (col.dataType === 'date') {
    const d = new Date(String(rawVal));
    return isNaN(d.getTime()) ? String(rawVal) : d.toLocaleDateString('es-MX');
  }

  if (col.dataType === 'boolean') {
    return rawVal ? (
      <span style={{ color: tokens.semanticOkText }} className="font-bold">
        ✓ Sí
      </span>
    ) : (
      <span style={{ color: tokens.textMuted }}>✕ No</span>
    );
  }

  return String(rawVal);
};
