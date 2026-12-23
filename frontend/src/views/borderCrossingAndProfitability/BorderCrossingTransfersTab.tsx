import React from 'react';
import {
  AlertTriangle,
  ArrowRightLeft,
  MapPin,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexEmptyState, useVortexI18n,
} from '../../components/vortex';
import { BorderCrossingTransferItem } from './types';

interface BorderCrossingTransfersTabProps {
  transfers: BorderCrossingTransferItem[];
  statusFilter: string;
  setStatusFilter: (filter: string) => void;
  setShowTransferModal: (show: boolean) => void;
  handleUpdateTransferStatus: (id: number, nextStatus: string) => Promise<void>;
  setSelectedTransferForDryRun: (tr: BorderCrossingTransferItem | null) => void;
  setShowDryRunModal: (show: boolean) => void;
}

export const BorderCrossingTransfersTab: React.FC<BorderCrossingTransfersTabProps> = ({
  transfers,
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
    <div className="space-y-4">
      <div
        className="flex items-center justify-between p-3 rounded-lg border"
        style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
      >
        <div className="flex items-center gap-2 flex-wrap">
          <span className="text-xs font-semibold uppercase tracking-wider" style={{ color: tokens.textSecondary }}>
            Filtrar Estatus:
          </span>
          {(['ALL', 'PROGRAMADO', 'EN_TRANSITO', 'EN_ADUANA', 'COMPLETADO', 'MOVIMIENTO_EN_FALSO'] as const).map(st => (
            <VortexButton
              key={st}
              variant={statusFilter === st ? 'primary' : 'ghost'}
              size="xs"
              onClick={() => setStatusFilter(st)}
            >
              {st === 'ALL' ? 'Todos' : st}
            </VortexButton>
          ))}
        </div>
        <span className="text-xs font-medium" style={{ color: tokens.textSecondary }}>
          {transfers.length} cruce(s) encontrados
        </span>
      </div>

      {transfers.length === 0 ? (
        <VortexEmptyState
          title="No se encontraron movimientos transfer registrados"
          description="No hay cruces internacionales activos o programados para los criterios seleccionados."
          actionLabel="Programar el primer cruce internacional"
          onAction={() => setShowTransferModal(true)}
        />
      ) : (
        <div className="grid grid-cols-1 gap-4">
          {transfers.map(tr => (
            <div
              key={tr.id}
              className={`bg-[var(--vtx-bgSurface)] rounded-xl border p-5 shadow-sm transition hover:shadow-md ${
                tr.isDryRun ? 'border-[var(--vtx-semanticCritBorder)] bg-[var(--vtx-semanticCritBg)]' : 'border-[var(--vtx-borderDefault)]'
              }`}
            >
              <div className="flex flex-col lg:flex-row lg:items-center justify-between gap-4 pb-4 border-b border-[var(--vtx-borderDefault)]">
                <div className="flex items-center gap-3">
                  <div className={`p-3 rounded-xl ${
                    tr.isDryRun ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
                    tr.status === 'COMPLETADO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
                    tr.status === 'EN_ADUANA' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
                    'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
                  }`}>
                    <ArrowRightLeft className="w-6 h-6" />
                  </div>
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="font-bold text-lg text-[var(--vtx-textPrimary)]">{tr.folio}</span>
                      <span className={`px-2.5 py-0.5 rounded-full text-xs font-semibold ${
                        tr.status === 'COMPLETADO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
                        tr.status === 'EN_ADUANA' ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]' :
                        tr.status === 'EN_TRANSITO' ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' :
                        tr.status === 'MOVIMIENTO_EN_FALSO' ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' :
                        'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]'
                      }`}>
                        {tr.status}
                      </span>
                      <span className="px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
                        {tr.movementType}
                      </span>
                    </div>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                      Orden Ligada: <span className="font-semibold text-[var(--vtx-textSecondary)]">{tr.orderFolio || 'Sin Orden'}</span> • Pedimento/Entry: <span className="font-mono text-[var(--vtx-textSecondary)]">{tr.entryNumberOrPedimento}</span>
                    </p>
                  </div>
                </div>

                <div className="flex items-center gap-4">
                  <div className="text-right">
                    <span className="text-xs text-[var(--vtx-textMuted)] block">Tarifa Transfer</span>
                    <span className="font-bold text-[var(--vtx-textPrimary)] text-base">
                      ${tr.crossingCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {tr.currency}
                    </span>
                    <span className="text-xs text-[var(--vtx-textMuted)] block">
                      (~${tr.crossingCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN)
                    </span>
                  </div>

                  {!tr.isDryRun && tr.status !== 'COMPLETADO' && (
                    <div className="flex items-center gap-2">
                      {tr.status === 'PROGRAMADO' && (
                        <VortexButton
                          variant="primary"
                          size="xs"
                          onClick={() => handleUpdateTransferStatus(tr.id, 'EN_TRANSITO')}
                        >
                          Iniciar Cruce
                        </VortexButton>
                      )}
                      {tr.status === 'EN_TRANSITO' && (
                        <VortexButton
                          variant="secondary"
                          size="xs"
                          onClick={() => handleUpdateTransferStatus(tr.id, 'EN_ADUANA')}
                        >
                          Arribo a Aduana
                        </VortexButton>
                      )}
                      {tr.status === 'EN_ADUANA' && (
                        <VortexButton
                          variant="primary"
                          size="xs"
                          onClick={() => handleUpdateTransferStatus(tr.id, 'COMPLETADO')}
                        >
                          Completar Cruce
                        </VortexButton>
                      )}

                      <VortexButton
                        variant="danger"
                        size="xs"
                        onClick={() => {
                          setSelectedTransferForDryRun(tr);
                          setShowDryRunModal(true);
                        }}
                      >
                        Movimiento en Falso
                      </VortexButton>
                    </div>
                  )}
                </div>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-4 gap-3 py-3 text-xs border-b border-[var(--vtx-borderDefault)]">
                <div>
                  <span className="text-[var(--vtx-textMuted)] block font-medium">{t('Puente Internacional')}</span>
                  <span className="text-[var(--vtx-textPrimary)] font-semibold flex items-center gap-1 mt-0.5">
                    <MapPin className="w-3.5 h-3.5 text-[var(--vtx-semanticCryoText)]" />
                    {tr.borderPortName}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block font-medium">Origen / Destino</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium mt-0.5 block truncate">
                    {tr.originLocation} &rarr; {tr.destinationLocation}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block font-medium">Tracto / Remolque</span>
                  <span className="text-[var(--vtx-textPrimary)] font-mono font-semibold mt-0.5 block">
                    {tr.tractorEconomicNumber} / {tr.trailerEconomicNumber}
                  </span>
                </div>
                <div>
                  <span className="text-[var(--vtx-textMuted)] block font-medium">Operador & Modalidad</span>
                  <span className="text-[var(--vtx-textPrimary)] font-medium mt-0.5 block truncate">
                    {tr.operatorName} ({tr.isInHouseTractor ? 'Flota Propia' : tr.transferVendorName})
                  </span>
                </div>
              </div>

              <div className="pt-3">
                <span className="text-xs font-semibold text-[var(--vtx-textMuted)] uppercase tracking-wider block mb-2">
                  Trazabilidad de Tramos Binacionales:
                </span>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-2">
                  {tr.segments.map((seg, idx) => (
                    <div
                      key={seg.id || idx}
                      className={`p-2.5 rounded-lg border text-xs flex items-center justify-between ${
                        seg.status === 'COMPLETADO'
                          ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                          : seg.status === 'EN_CURSO'
                          ? 'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-semanticCryoText)] font-semibold'
                          : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)] text-[var(--vtx-textSecondary)]'
                      }`}
                    >
                      <div className="flex items-center gap-2">
                        <span className="w-5 h-5 rounded-full bg-[var(--vtx-bgSurface)] flex items-center justify-center font-bold text-[10px] border">
                          {seg.sequenceNumber}
                        </span>
                        <span className="truncate">{seg.segmentName}</span>
                      </div>
                      <span className={`text-[10px] uppercase font-bold px-1.5 py-0.5 rounded ${
                        seg.status === 'COMPLETADO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' :
                        seg.status === 'EN_CURSO' ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]' :
                        'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                      }`}>
                        {seg.status}
                      </span>
                    </div>
                  ))}
                </div>
              </div>

              {tr.isDryRun && (
                <div className="mt-3 p-3 bg-[var(--vtx-semanticCritBg)] rounded-lg border border-[var(--vtx-semanticCritBorder)] text-xs text-[var(--vtx-semanticCritText)] flex items-center justify-between">
                  <div className="flex items-center gap-2">
                    <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                    <span><strong>Movimiento en Falso:</strong> {tr.dryRunReason}</span>
                  </div>
                  <span className="font-bold text-[var(--vtx-semanticCritText)]">
                    Cargo al Cliente: ${tr.dryRunChargeAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                  </span>
                </div>
              )}
            </div>
          ))}
        </div>
      )}
    </div>
  );
};
