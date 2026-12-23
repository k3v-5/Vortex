import React from 'react';
import { RotateCcw } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexEmptyState,
  VortexEnterpriseDataGrid,
  type VortexDataGridColumn,
  type VortexThemeTokens,
 useVortexI18n, } from '../../components/vortex';
import type { CargoLasherReceiptDto } from '../../types/modular-engine';

interface TripSettlementLashersTabProps {
  tokens: VortexThemeTokens;
  loading: boolean;
  lasherReceipts: CargoLasherReceiptDto[];
  columns: VortexDataGridColumn<CargoLasherReceiptDto>[];
  onRefresh: () => void;
}

export const TripSettlementLashersTab: React.FC<TripSettlementLashersTabProps> = ({
  tokens,
  loading,
  lasherReceipts,
  columns,
  onRefresh,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell title={t('Control de Recibos y Maniobras de Amarradores de Carga')}>
      <div className="mb-4 flex items-center justify-between">
        <p className="text-sm text-[var(--vtx-textMuted)]">
          Registro unitario de maniobras de aseguramiento y amarre de carga con cálculo de retención fiscal y agrupación para nómina.
        </p>
        <VortexButton variant="ghost" onClick={onRefresh}>
          <RotateCcw className="w-4 h-4" />
        </VortexButton>
      </div>

      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner tokens={tokens} size="lg" />
        </div>
      ) : lasherReceipts.length === 0 ? (
        <VortexEmptyState
          tokens={tokens}
          title="Sin recibos de maniobra"
          description="No hay registros de maniobras ni amarres de carga generados en este periodo."
        />
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          data={lasherReceipts}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
