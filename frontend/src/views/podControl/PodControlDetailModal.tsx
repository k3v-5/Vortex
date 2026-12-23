import React from 'react';
import {
  PodTripMasterDto,
  PodAuditStatus,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton, useVortexI18n,
} from '../../components/vortex';
import {
  FileCheck2,
} from 'lucide-react';

interface PodControlDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  selectedDossier: PodTripMasterDto | null;
}

export const PodControlDetailModal: React.FC<PodControlDetailModalProps> = ({
  isOpen,
  onClose,
  selectedDossier,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !selectedDossier) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={
        <>
          <FileCheck2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
          Expediente POD: {selectedDossier.folio}
        </>
      }
      subtitle={<>Asignación: {selectedDossier.assignmentOrderFolio}</>}
      maxWidthClass="max-w-2xl"
    >
      <div className="mt-4 space-y-4 text-xs">
        <div className="grid grid-cols-2 gap-3 bg-[var(--vtx-bgElevated)] p-3 rounded-xl border border-[var(--vtx-borderStrong)]">
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Cliente:')}</span>
            <p className="font-semibold text-[var(--vtx-textPrimary)]">{selectedDossier.customerName}</p>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Destino:')}</span>
            <p className="text-[var(--vtx-textPrimary)]">{selectedDossier.deliveryDestinationCity}</p>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Muelle / Dirección:</span>
            <p className="text-[var(--vtx-textSecondary)]">{selectedDossier.deliveryAddress}</p>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Fecha Descarga:</span>
            <p className="text-[var(--vtx-textSecondary)]">
              {selectedDossier.actualDeliveryUtc
                ? new Date(selectedDossier.actualDeliveryUtc).toLocaleString('es-MX')
                : 'En tránsito'}
            </p>
          </div>
        </div>

        <div>
          <h4 className="font-bold text-[var(--vtx-textPrimary)] mb-2">Evidencias Adjuntas ({selectedDossier.files.length})</h4>
          <div className="space-y-2">
            {selectedDossier.files.map((f) => (
              <div
                key={f.id}
                className="p-2.5 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] flex items-center justify-between"
              >
                <div>
                  <p className="font-semibold text-[var(--vtx-textPrimary)]">{f.fileName}</p>
                  <p className="text-[11px] text-[var(--vtx-textMuted)]">
                    {f.documentTypeName} • Receptor: {f.recipientFullName || 'N/A'}
                  </p>
                </div>
                <span
                  className={`px-2 py-0.5 rounded text-[10px] font-semibold ${
                    f.auditStatus === PodAuditStatus.AprobadoParaFacturacion
                      ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                      : 'bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]'
                  }`}
                >
                  {f.auditStatus === PodAuditStatus.AprobadoParaFacturacion ? 'Aprobado' : 'Revisar'}
                </span>
              </div>
            ))}
          </div>
        </div>

        {selectedDossier.digitalSealSha256 && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl space-y-1.5 font-mono">
            <span className="text-[var(--vtx-semanticOkText)] font-bold block text-xs">Folio de Control de Facturación:</span>
            <p className="text-[11px] text-[var(--vtx-textSecondary)] break-all">{selectedDossier.digitalSealSha256}</p>
            <p className="text-[10px] text-[var(--vtx-textMuted)]">
              Liberado por {selectedDossier.liberatedByUsername} ({selectedDossier.liberatedForBillingAtUtc})
            </p>
          </div>
        )}
      </div>

      <div className="mt-6 pt-4 border-t border-[var(--vtx-borderDefault)] flex justify-end">
        <VortexButton variant="secondary" onClick={onClose}>
          
          {t('Cerrar')}
        </VortexButton>
      </div>
    </VortexModal>
  );
};
