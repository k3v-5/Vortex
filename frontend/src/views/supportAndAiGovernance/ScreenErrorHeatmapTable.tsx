import React from 'react';
import { Flame } from 'lucide-react';
import { VortexDataTable, useVortexTheme } from '../../components/vortex';
import { ScreenErrorHeatmapItem } from '../../types/support-copilot';

interface ScreenErrorHeatmapTableProps {
  heatmapData: ScreenErrorHeatmapItem[];
}

export const ScreenErrorHeatmapTable: React.FC<ScreenErrorHeatmapTableProps> = ({
  heatmapData,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div
      className="rounded-2xl border overflow-hidden"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      <div
        className="p-4 border-b flex items-center justify-between"
        style={{ borderColor: tokens.borderDefault }}
      >
        <div>
          <h3 className="text-sm font-bold font-mono uppercase" style={{ color: tokens.textPrimary }}>
            Mapa de Calor de Errores por Pantalla y Campo
          </h3>
          <p className="text-xs font-mono mt-0.5" style={{ color: tokens.textMuted }}>
            Identifica qué pantallas e inputs generan la mayor cantidad de validaciones y solicitudes de soporte
          </p>
        </div>
        <Flame className="w-5 h-5 text-[var(--vtx-semanticWarnText)]" />
      </div>

      <VortexDataTable
        columns={[
          {
            key: 'screenKey',
            header: 'Pantalla',
            render: (item: ScreenErrorHeatmapItem) => (
              <span className="font-bold">{item.screenKey}</span>
            ),
          },
          {
            key: 'fieldName',
            header: 'Campo',
            render: (item: ScreenErrorHeatmapItem) => (
              <span>
                {item.fieldLabel} <span className="opacity-50 font-normal">({item.fieldName})</span>
              </span>
            ),
          },
          {
            key: 'ruleType',
            header: 'Tipo de Regla',
            render: (item: ScreenErrorHeatmapItem) => (
              <span
                className="px-1.5 py-0.5 rounded text-[10px] font-bold uppercase"
                style={{ backgroundColor: tokens.semanticWarnBg, color: tokens.semanticWarnText }}
              >
                {item.ruleType}
              </span>
            ),
          },
          {
            key: 'occurrenceCount',
            header: 'Frecuencia',
            align: 'right',
            render: (item: ScreenErrorHeatmapItem) => (
              <span className="font-bold">{item.occurrenceCount}</span>
            ),
          },
          {
            key: 'escalatedCount',
            header: 'Escalado a Chat',
            align: 'right',
            render: (item: ScreenErrorHeatmapItem) => (
              <span style={{ color: tokens.semanticWarnText }}>{item.escalatedCount}</span>
            ),
          },
          {
            key: 'escalationRatePercentage',
            header: 'Tasa de Escalamiento',
            align: 'right',
            render: (item: ScreenErrorHeatmapItem) => (
              <span
                className="font-bold"
                style={{
                  color:
                    item.escalationRatePercentage > 50
                      ? tokens.semanticCritText
                      : tokens.semanticOkText,
                }}
              >
                {item.escalationRatePercentage}%
              </span>
            ),
          },
          {
            key: 'lastOccurredAtUtc',
            header: 'Última Detección',
            align: 'right',
            render: (item: ScreenErrorHeatmapItem) => (
              <span style={{ color: tokens.textMuted }}>
                {new Date(item.lastOccurredAtUtc).toLocaleDateString('es-MX')}
              </span>
            ),
          },
        ]}
        data={heatmapData}
        emptyMessage="No se han acumulado registros de telemetría de errores."
      />
    </div>
  );
};
