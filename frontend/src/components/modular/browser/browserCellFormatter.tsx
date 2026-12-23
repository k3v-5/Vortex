import React from 'react';
import { BrowserColumn } from '../../../types/modular-engine';
import { VortexThemeTokens } from '../../vortex/vortex-tokens';
import { VortexStatusBadge } from '../../vortex/VortexCoreComponents';

export const formatBrowserCellValue = (
  val: unknown,
  column: BrowserColumn,
  tokens: VortexThemeTokens
): React.ReactNode => {
  if (val === null || val === undefined || val === '') {
    return <span style={{ color: tokens.textMuted }}>—</span>;
  }

  switch (column.dataType) {
    case 'currency': {
      const num = typeof val === 'number' ? val : Number(val);
      return (
        <span className="font-mono tabular-nums font-semibold" style={{ color: tokens.textPrimary }}>
          {isNaN(num)
            ? String(val)
            : `$${num.toLocaleString('es-MX', {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2,
              })}`}
        </span>
      );
    }
    case 'date': {
      try {
        const d = new Date(String(val));
        return (
          <span className="font-mono tabular-nums">
            {isNaN(d.getTime()) ? String(val) : d.toLocaleDateString('es-MX')}
          </span>
        );
      } catch {
        return String(val);
      }
    }
    case 'badge': {
      return <VortexStatusBadge status={String(val)} size="sm" tokens={tokens} />;
    }
    case 'boolean':
      return val ? (
        <span className="font-mono font-bold" style={{ color: tokens.semanticOkText }}>
          ✓ Sí
        </span>
      ) : (
        <span className="font-mono" style={{ color: tokens.textMuted }}>
          ✕ No
        </span>
      );
    default:
      return String(val);
  }
};
