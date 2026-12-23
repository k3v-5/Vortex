import React from 'react';
import {
  TrendingUp,
  AlertOctagon,
  AlertTriangle,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexDataTable,
  VortexEmptyState,
 useVortexI18n, } from '../../components/vortex';
import {
  BorderCrossingTabType,
  BorderCrossingTransferItem,
  ProfitabilityExecutiveSummary,
} from './types';
import { dryRunColumns, profitabilityColumns } from './borderCrossingColumns';
import { BorderCrossingTransfersTab } from './BorderCrossingTransfersTab';

interface BorderCrossingTabsContentProps {
  activeTab: BorderCrossingTabType;
  transfers: BorderCrossingTransferItem[];
  dryRunTransfers: BorderCrossingTransferItem[];
  profitabilitySummary: ProfitabilityExecutiveSummary | null;
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  setShowTransferModal: (show: boolean) => void;
  handleUpdateTransferStatus: (id: number, nextStatus: string) => Promise<void>;
  setSelectedTransferForDryRun: (tr: BorderCrossingTransferItem | null) => void;
  setShowDryRunModal: (show: boolean) => void;
}

export const BorderCrossingTabsContent: React.FC<BorderCrossingTabsContentProps> = ({
  activeTab,
  transfers,
  dryRunTransfers,
  profitabilitySummary,
  statusFilter,
  setStatusFilter,
  setShowTransferModal,
  handleUpdateTransferStatus,
  setSelectedTransferForDryRun,
  setShowDryRunModal,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {activeTab === 'transfers' && (
        <BorderCrossingTransfersTab
          transfers={transfers}
          statusFilter={statusFilter}
          setStatusFilter={setStatusFilter}
          setShowTransferModal={setShowTransferModal}
          handleUpdateTransferStatus={handleUpdateTransferStatus}
          setSelectedTransferForDryRun={setSelectedTransferForDryRun}
          setShowDryRunModal={setShowDryRunModal}
        />
      )}

      {activeTab === 'dryrun' && (
        <div className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Total Eventos de Falso Flete</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticCritText)] mt-1 block">{dryRunTransfers.length}</span>
              <span className="text-xs text-[var(--vtx-textMuted)] mt-1 block">Cancelaciones imputables a cliente o aduana</span>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Importe Total Recuperado / Penalizado</span>
              <span className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1 block">
                ${dryRunTransfers.reduce((acc, t) => acc + t.dryRunChargeAmount, 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </span>
              <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium mt-1 block">Facturado como cobro compensatorio</span>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Estatus de Penalización Aplicada</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticCryoText)] mt-1 block">Regulada por Contrato</span>
              <span className="text-xs text-[var(--vtx-textMuted)] mt-1 block">Conforme a términos convenidos con cliente y transportista transfer</span>
            </div>
          </div>

          <div className="rounded-xl border shadow-xs overflow-hidden" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
            <div className="p-4 border-b flex items-center justify-between" style={{ borderColor: tokens.borderDefault }}>
              <h3 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Bitácora de Incidentes de Falso Flete Internacional</h3>
              <span className="text-xs" style={{ color: tokens.textSecondary }}>{dryRunTransfers.length} registro(s)</span>
            </div>

            {dryRunTransfers.length === 0 ? (
              <VortexEmptyState
                title={t('No hay movimientos en falso registrados')}
                description="No se han registrado cancelaciones o penalizaciones de falso flete para esta empresa."
              />
            ) : (
              <VortexDataTable
                columns={dryRunColumns}
                data={dryRunTransfers}
                rowKey="id"
              />
            )}
          </div>
        </div>
      )}

      {activeTab === 'profitability' && profitabilitySummary && (
        <div className="space-y-6">
          <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">{t('Margen Bruto Promedio')}</span>
              <div className="flex items-baseline gap-2 mt-1">
                <span className={`text-3xl font-extrabold ${
                  profitabilitySummary.averageMarginPercent >= 20
                    ? 'text-[var(--vtx-semanticOkText)]'
                    : 'text-[var(--vtx-semanticWarnText)]'
                }`}>
                  {profitabilitySummary.averageMarginPercent.toFixed(1)}%
                </span>
                <span className="text-xs font-semibold text-[var(--vtx-textMuted)]">
                  Meta: 20.0%
                </span>
              </div>
              <span className="text-xs text-[var(--vtx-textMuted)] mt-1 block">
                {profitabilitySummary.totalTripsAnalyzed} viaje(s) auditados
              </span>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Ingreso Total de Flete</span>
              <span className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1 block">
                ${profitabilitySummary.totalRevenueMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </span>
              <span className="text-xs text-[var(--vtx-textMuted)] mt-1 block">
                Promedio por Km: ${profitabilitySummary.averageRevenuePerKm.toFixed(2)}/km
              </span>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Costos Directos Totales</span>
              <span className="text-2xl font-bold text-[var(--vtx-textPrimary)] mt-1 block">
                ${profitabilitySummary.totalDirectCostsMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </span>
              <span className="text-xs text-[var(--vtx-textMuted)] mt-1 block">
                Costo por Km: ${profitabilitySummary.averageCostPerKm.toFixed(2)}/km
              </span>
            </div>

            <div className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
              <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block">Utilidad Bruta Acumulada</span>
              <span className="text-2xl font-bold text-[var(--vtx-semanticOkText)] mt-1 block">
                ${profitabilitySummary.totalGrossProfitMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
              </span>
              <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium mt-1 block">
                Margen Neto: ${(profitabilitySummary.averageRevenuePerKm - profitabilitySummary.averageCostPerKm).toFixed(2)}/km
              </span>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] p-4 rounded-xl flex items-center justify-between">
              <div>
                <span className="text-xs font-semibold text-[var(--vtx-semanticOkText)] uppercase block">Viajes Altamente Rentables</span>
                <span className="text-2xl font-extrabold text-[var(--vtx-semanticOkText)] mt-0.5 block">{profitabilitySummary.highlyProfitableTripsCount}</span>
                <span className="text-[11px] text-[var(--vtx-semanticOkText)]">Margen bruto superando &gt;25%</span>
              </div>
              <TrendingUp className="w-8 h-8 text-[var(--vtx-semanticOkText)] opacity-60" />
            </div>

            <div className="bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] p-4 rounded-xl flex items-center justify-between">
              <div>
                <span className="text-xs font-semibold text-[var(--vtx-semanticWarnText)] uppercase block">Viajes con Margen Bajo</span>
                <span className="text-2xl font-extrabold text-[var(--vtx-semanticWarnText)] mt-0.5 block">{profitabilitySummary.lowMarginTripsCount}</span>
                <span className="text-[11px] text-[var(--vtx-semanticWarnText)]">Margen por debajo de la meta corporativa</span>
              </div>
              <AlertTriangle className="w-8 h-8 text-[var(--vtx-semanticWarnText)] opacity-60" />
            </div>

            <div className="bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] p-4 rounded-xl flex items-center justify-between">
              <div>
                <span className="text-xs font-semibold text-[var(--vtx-semanticCritText)] uppercase block">Viajes Deficitarios</span>
                <span className="text-2xl font-extrabold text-[var(--vtx-semanticCritText)] mt-0.5 block">{profitabilitySummary.deficitTripsCount}</span>
                <span className="text-[11px] text-[var(--vtx-semanticCritText)]">Costos directos superiores a los ingresos</span>
              </div>
              <AlertOctagon className="w-8 h-8 text-[var(--vtx-semanticCritText)] opacity-60" />
            </div>
          </div>

          <div className="rounded-xl border shadow-xs overflow-hidden" style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}>
            <div className="p-4 border-b flex items-center justify-between" style={{ borderColor: tokens.borderDefault }}>
              <h3 className="font-bold text-sm" style={{ color: tokens.textPrimary }}>Auditoría Individual de Rentabilidad por Viaje</h3>
              <span className="text-xs" style={{ color: tokens.textSecondary }}>{profitabilitySummary.recentTrips.length} viaje(s)</span>
            </div>

            {profitabilitySummary.recentTrips.length === 0 ? (
              <VortexEmptyState
                title="No hay viajes auditados"
                description="Aún no se han registrado viajes evaluados para esta empresa."
              />
            ) : (
              <VortexDataTable
                columns={profitabilityColumns}
                data={profitabilitySummary.recentTrips}
                rowKey="id"
              />
            )}
          </div>
        </div>
      )}
    </>
  );
};
