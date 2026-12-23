import React from 'react';
import { FileText, Building, ShieldCheck, UploadCloud, Send, CheckCircle2, AlertTriangle } from 'lucide-react';
import {
  TripDocumentPackageDetailDto,
  DeliveryProofDocumentDto,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn, useVortexI18n,
} from '../../components/vortex';
import { getStatusBadge } from './podDocumentControlColumns';

interface PodDocumentControlDetailModalProps {
  isOpen: boolean;
  onClose: () => void;
  loadingDetail: boolean;
  packageDetail: TripDocumentPackageDetailDto | null;
  proofColumns: VortexDataTableColumn<DeliveryProofDocumentDto>[];
  onOpenUploadModal: () => void;
  onOpenReleaseModal: () => void;
}

export const PodDocumentControlDetailModal: React.FC<PodDocumentControlDetailModalProps> = ({
  isOpen,
  onClose,
  loadingDetail,
  packageDetail,
  proofColumns,
  onOpenUploadModal,
  onOpenReleaseModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={`Expediente Digital 360° - ${packageDetail?.package.folio || ''}`}
      maxWidthClass="max-w-5xl"
    >
      {loadingDetail || !packageDetail ? (
        <div className="p-8 flex justify-center items-center">
          <VortexSpinner size="md" />
        </div>
      ) : (
        <div className="space-y-6">
          <div className="p-4 rounded-lg bg-[var(--vtx-bgSubtle)] border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row md:items-center justify-between gap-4">
            <div>
              <div className="flex items-center gap-2">
                <span className="font-bold text-lg text-[var(--vtx-textPrimary)]">
                  {packageDetail.package.tripFolio}
                </span>
                {getStatusBadge(packageDetail.package.status)}
              </div>
              <div className="mt-1 text-xs text-[var(--vtx-textSecondary)]">
                
                {t('Cliente:')} <span className="font-medium text-[var(--vtx-textPrimary)]">{packageDetail.package.clientName}</span> | Ruta: {packageDetail.package.origin} → {packageDetail.package.destination}
              </div>
              <div className="text-xs text-[var(--vtx-textMuted)]">
                
                {t('Operador:')} {packageDetail.package.driverName} | Unidad: {packageDetail.package.tractorNumber}
              </div>
            </div>
            <div className="flex items-center gap-2">
              <VortexButton
                variant="primary"
                onClick={onOpenUploadModal}
                icon={UploadCloud}
              >
                Agregar Evidencia
              </VortexButton>
              {!packageDetail.package.isReleasedForBilling && (
                <VortexButton
                  variant="primary"
                  onClick={onOpenReleaseModal}
                  icon={Send}
                >
                  Liberar Factura
                </VortexButton>
              )}
            </div>
          </div>

          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <FileText className="w-4 h-4" />
              Evidencias Digitales Vinculadas ({packageDetail.proofDocuments.length})
            </h3>
            <VortexDataTable
              data={packageDetail.proofDocuments}
              columns={proofColumns}
              emptyMessage="Sin evidencias cargadas aún en este expediente."
            />
          </div>

          {packageDetail.clientRequirements.length > 0 && (
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
                <Building className="w-4 h-4" />
                Matriz de Requisitos Requeridos por el Cliente
              </h3>
              <div className="grid grid-cols-1 md:grid-cols-2 gap-2">
                {packageDetail.clientRequirements.map((req) => {
                  const isFulfilled = packageDetail.proofDocuments.some(
                    (p) => p.documentType === req.documentType && p.status === 'VALIDADO'
                  );
                  return (
                    <div
                      key={req.id}
                      className={`p-2.5 rounded-lg border text-xs flex items-center justify-between ${
                        isFulfilled
                          ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                          : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
                      }`}
                    >
                      <div className="flex items-center gap-2">
                        {isFulfilled ? (
                          <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] flex-shrink-0" />
                        ) : (
                          <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)] flex-shrink-0" />
                        )}
                        <div>
                          <span className="font-semibold">{req.requirementName}</span>
                          {req.isMandatoryForBilling && (
                            <span className="ml-1 text-[10px] font-bold uppercase">(Mandatorio)</span>
                          )}
                        </div>
                      </div>
                      <span className="text-[10px] font-medium">
                        {isFulfilled ? 'Aprobado' : 'Pendiente'}
                      </span>
                    </div>
                  );
                })}
              </div>
            </div>
          )}

          <div>
            <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] mb-2 flex items-center gap-2">
              <ShieldCheck className="w-4 h-4" />
              Bitácora de Eventos y Trazabilidad de Mesa de Control
            </h3>
            <div className="max-h-48 overflow-y-auto space-y-2 border border-[var(--vtx-borderDefault)] rounded-lg p-3 bg-[var(--vtx-bgSubtle)]/30 text-xs">
              {packageDetail.auditTrail.length === 0 ? (
                <p className="text-center text-[var(--vtx-textMuted)] py-2">Sin registros de auditoría.</p>
              ) : (
                packageDetail.auditTrail.map((audit) => (
                  <div key={audit.id} className="pb-2 border-b border-[var(--vtx-borderDefault)] last:border-0 last:pb-0">
                    <div className="flex items-center justify-between font-semibold text-[var(--vtx-textPrimary)]">
                      <span>{audit.action}</span>
                      <span className="text-[10px] text-[var(--vtx-textMuted)] font-normal">
                        {new Date(audit.eventTimestampUtc).toLocaleString()}
                      </span>
                    </div>
                    <p className="text-[var(--vtx-textSecondary)] mt-0.5">{audit.comments}</p>
                    <span className="text-[10px] text-[var(--vtx-textMuted)]">
                      Por: {audit.performedBy}
                    </span>
                  </div>
                ))
              )}
            </div>
          </div>
        </div>
      )}
    </VortexModal>
  );
};
