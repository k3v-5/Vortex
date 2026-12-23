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
import type { TreasurySettlementBankLayoutDto } from '../../types/modular-engine';

interface TripSettlementTreasuryTabProps {
  tokens: VortexThemeTokens;
  loading: boolean;
  treasuryLayouts: TreasurySettlementBankLayoutDto[];
  columns: VortexDataGridColumn<TreasurySettlementBankLayoutDto>[];
  onRefresh: () => void;
}

export const TripSettlementTreasuryTab: React.FC<TripSettlementTreasuryTabProps> = ({
  tokens,
  loading,
  treasuryLayouts,
  columns,
  onRefresh,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell title={t('Dispersión Bancaria por Layouts de Tesorería')}>
      <div className="mb-4 flex items-center justify-between">
        <p className="text-sm text-[var(--vtx-textMuted)]">
          Archivos compilados de dispersión masiva con firma digital criptográfica MD5 para portales bancarios de tesorería (BBVA MultiCash, Santander SPID, Banorte).
        </p>
        <VortexButton variant="ghost" onClick={onRefresh}>
          <RotateCcw className="w-4 h-4" />
        </VortexButton>
      </div>

      {loading ? (
        <div className="py-12 flex justify-center">
          <VortexSpinner tokens={tokens} size="lg" />
        </div>
      ) : treasuryLayouts.length === 0 ? (
        <VortexEmptyState
          tokens={tokens}
          title="Sin layouts generados"
          description="Genere un layout bancario seleccionando liquidaciones autorizadas para dispersión."
        />
      ) : (
        <VortexEnterpriseDataGrid
          tokens={tokens}
          data={treasuryLayouts}
          columns={columns}
          rowKey="id"
        />
      )}
    </VortexBlockShell>
  );
};
