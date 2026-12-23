import React from 'react';
import {
  PodTripMasterDto,
  PodAuditStatus,
} from '../../types/modular-engine';
import {
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  ShieldCheck,
  AlertTriangle,
  Clock,
  MapPin,
  XCircle,
  Eye,
  PlusCircle,
  Stamp,
  Lock,
} from 'lucide-react';

interface PodControlDossiersTabProps {
  filteredDossiers: PodTripMasterDto[];
  selectedDossier: PodTripMasterDto | null;
  setSelectedDossier: (d: PodTripMasterDto) => void;
  onOpenUpload: (d: PodTripMasterDto) => void;
  onOpenDetail: (d: PodTripMasterDto) => void;
  onOpenDiscrepancy: (d: PodTripMasterDto) => void;
  onOpenLiberate: (d: PodTripMasterDto) => void;
}

export const PodControlDossiersTab: React.FC<PodControlDossiersTabProps> = ({
  filteredDossiers,
  selectedDossier,
  setSelectedDossier,
  onOpenUpload,
  onOpenDetail,
  onOpenDiscrepancy,
  onOpenLiberate,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="mt-4 grid grid-cols-1 lg:grid-cols-3 gap-4">
      <div className="lg:col-span-2 space-y-3">
        {filteredDossiers.map((dossier) => {
          const isSelected = selectedDossier?.id === dossier.id;
          return (
            <div
              key={dossier.id}
              onClick={() => setSelectedDossier(dossier)}
              className={`p-4 rounded-xl border transition-all cursor-pointer ${
                isSelected
                  ? 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-semanticOkBorder)] shadow-lg ring-1 ring-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderDefault)] hover:border-[var(--vtx-borderStrong)] hover:bg-[var(--vtx-bgElevated)]'
              }`}
            >
              <div className="flex items-center justify-between mb-2">
                <div className="flex items-center gap-2">
                  <span className="font-mono text-xs font-bold text-[var(--vtx-textPrimary)] px-2 py-0.5 bg-[var(--vtx-bgSubtle)] rounded">
                    {dossier.folio}
                  </span>
                  <span className="text-xs text-[var(--vtx-textMuted)]">
                    
                    {t('Viaje:')} <span className="text-[var(--vtx-textPrimary)] font-mono">{dossier.assignmentOrderFolio}</span>
                  </span>
                  <span className="text-xs text-[var(--vtx-textMuted)] font-mono">({dossier.tripTrackingFolio})</span>
                </div>

                <div className="flex items-center gap-1.5">
                  {dossier.isLiberatedForBilling ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)] flex items-center gap-1">
                      <ShieldCheck className="w-3 h-3" /> LIBERADO FACTURA
                    </span>
                  ) : dossier.hasDiscrepancy ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] flex items-center gap-1">
                      <AlertTriangle className="w-3 h-3" /> MERMA / DISCREPANCIA
                    </span>
                  ) : dossier.status === PodAuditStatus.RechazadoPorIlegible ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] flex items-center gap-1">
                      <XCircle className="w-3 h-3" /> ILEGIBLE
                    </span>
                  ) : dossier.status === PodAuditStatus.EnAuditoriaCalidad ? (
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)] flex items-center gap-1">
                      <Clock className="w-3 h-3" /> EN AUDITORÍA
                    </span>
                  ) : (
                    <span className="px-2 py-0.5 rounded-full text-[10px] font-semibold bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)] flex items-center gap-1">
                      <Clock className="w-3 h-3" /> PENDIENTE RECEPCIÓN
                    </span>
                  )}
                </div>
              </div>

              <div className="text-sm font-semibold text-[var(--vtx-textPrimary)]">{dossier.customerName}</div>
              <div className="text-xs text-[var(--vtx-textMuted)] flex items-center gap-1 mt-1">
                <MapPin className="w-3.5 h-3.5 text-[var(--vtx-textMuted)]" />
                <span>{dossier.deliveryDestinationCity}</span>
                <span className="text-[var(--vtx-textSecondary)]">•</span>
                <span className="text-[var(--vtx-textMuted)]">{dossier.deliveryAddress}</span>
              </div>

              <div className="flex items-center justify-between mt-3 pt-3 border-t border-[var(--vtx-borderStrong)] text-xs">
                <div className="flex items-center gap-4 text-[var(--vtx-textMuted)]">
                  <span>Evidencias: <strong className="text-[var(--vtx-textPrimary)]">{dossier.files.length}</strong></span>
                  <span>Discrepancias: <strong className={dossier.discrepancies.length > 0 ? 'text-[var(--vtx-semanticCritText)]' : 'text-[var(--vtx-textSecondary)]'}>{dossier.discrepancies.length}</strong></span>
                </div>

                <div className="flex items-center gap-2">
                  <VortexButton
                    size="xs"
                    variant="secondary"
                    icon={PlusCircle}
                    onClick={(e) => {
                      e?.stopPropagation();
                      onOpenUpload(dossier);
                    }}
                  >
                    Subir Evidencia
                  </VortexButton>
                  <VortexButton
                    size="xs"
                    variant="ghost"
                    icon={Eye}
                    onClick={(e) => {
                      e?.stopPropagation();
                      onOpenDetail(dossier);
                    }}
                  >
                    
                    {t('Detalle')}
                  </VortexButton>
                </div>
              </div>
            </div>
          );
        })}
      </div>

      <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 h-fit">
        {selectedDossier ? (
          <div className="space-y-4">
            <div className="flex items-center justify-between pb-3 border-b border-[var(--vtx-borderStrong)]">
              <div>
                <span className="text-xs text-[var(--vtx-textMuted)]">Expediente Seleccionado</span>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)] font-mono">{selectedDossier.folio}</h3>
              </div>
              {selectedDossier.isLiberatedForBilling ? (
                <div className="p-2 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-[var(--vtx-semanticOkText)]" title={t('Liberado con Sello Digital')}>
                  <Stamp className="w-5 h-5" />
                </div>
              ) : (
                <div className="p-2 bg-[var(--vtx-semanticWarnBg)] border border-[var(--vtx-semanticWarnBorder)] rounded-lg text-[var(--vtx-semanticWarnText)]" title="Pendiente de Liberación">
                  <Lock className="w-5 h-5" />
                </div>
              )}
            </div>

            <div className="space-y-2 text-xs">
              <div>
                <span className="text-[var(--vtx-textMuted)]">{t('Cliente:')}</span>
                <p className="font-semibold text-[var(--vtx-textPrimary)]">{selectedDossier.customerName}</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Orden de Asignación:</span>
                <p className="font-mono text-[var(--vtx-semanticOkText)]">{selectedDossier.assignmentOrderFolio}</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Destino de Descarga:</span>
                <p className="text-[var(--vtx-textPrimary)]">{selectedDossier.deliveryDestinationCity} ({selectedDossier.deliveryAddress})</p>
              </div>
              <div>
                <span className="text-[var(--vtx-textMuted)]">Fecha Descarga Registrada:</span>
                <p className="text-[var(--vtx-textSecondary)]">
                  {selectedDossier.actualDeliveryUtc
                    ? new Date(selectedDossier.actualDeliveryUtc).toLocaleString('es-MX')
                    : 'En tránsito'}
                </p>
              </div>
              {selectedDossier.digitalSealSha256 && (
                <div className="p-2.5 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderStrong)] font-mono text-[10px] break-all">
                  <span className="text-[var(--vtx-semanticOkText)] font-bold block mb-1 flex items-center gap-1">
                    <ShieldCheck className="w-3.5 h-3.5" /> Sello Digital Criptográfico Control:
                  </span>
                  <span className="text-[var(--vtx-textMuted)]">{selectedDossier.digitalSealSha256}</span>
                  <span className="text-[var(--vtx-textMuted)] block mt-1">
                    Liberado por: {selectedDossier.liberatedByUsername}{' '}
                    {selectedDossier.dualSupervisorApprover ? `& ${selectedDossier.dualSupervisorApprover}` : ''}
                  </span>
                </div>
              )}
            </div>

            <div className="pt-3 border-t border-[var(--vtx-borderStrong)] space-y-2">
              <VortexButton
                className="w-full justify-center"
                variant="secondary"
                icon={PlusCircle}
                onClick={() => onOpenUpload(selectedDossier)}
              >
                Adjuntar Remisión / Evidencia
              </VortexButton>

              <VortexButton
                className="w-full justify-center"
                variant="danger"
                icon={AlertTriangle}
                onClick={() => onOpenDiscrepancy(selectedDossier)}
              >
                Registrar Merma / Faltante
              </VortexButton>

              {!selectedDossier.isLiberatedForBilling && (
                <VortexButton
                  className="w-full justify-center"
                  variant="primary"
                  icon={Stamp}
                  onClick={() => onOpenLiberate(selectedDossier)}
                >
                  Liberar para Facturación (Control)
                </VortexButton>
              )}
            </div>
          </div>
        ) : (
          <div className="text-center py-12 text-[var(--vtx-textMuted)] text-xs">
            Selecciona un expediente de la lista para ver su resumen y auditar evidencias.
          </div>
        )}
      </div>
    </div>
  );
};
