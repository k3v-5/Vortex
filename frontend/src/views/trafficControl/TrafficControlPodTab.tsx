import React from 'react';
import { PlusCircle } from 'lucide-react';
import {
  VortexBlockShell,
  VortexEmptyState,
  VortexDataTable,
  VortexStatusBadge,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { TripProofOfDeliveryDocumentDto } from '../../types/modular-engine';

interface TrafficControlPodTabProps {
  podDocuments: TripProofOfDeliveryDocumentDto[];
  onOpenPodModal: () => void;
  onOpenAuditModal: (pod: TripProofOfDeliveryDocumentDto) => void;
}

export const TrafficControlPodTab: React.FC<TrafficControlPodTabProps> = ({
  podDocuments,
  onOpenPodModal,
  onOpenAuditModal,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexBlockShell
      title={t('Auditoría y Confirmación Documental POD de Entrega')}
      subtitle="Verificación de evidencias firmadas y selladas requeridas para el cierre y liquidación del viaje."
      headerExtra={
        <VortexButton
          variant="primary"
          onClick={onOpenPodModal}
          icon={PlusCircle}
        >
          Cargar Evidencia POD
        </VortexButton>
      }
    >
      {podDocuments.length === 0 ? (
        <VortexEmptyState
          title={t('No hay documentos POD registrados')}
          description="Registra cartas porte selladas, firmas digitales o tickets de báscula de entrega."
        />
      ) : (
        <VortexDataTable<TripProofOfDeliveryDocumentDto>
          data={podDocuments}
          keyExtractor={(pod) => String(pod.id)}
          columns={[
            {
              header: 'Viaje / Carta Porte',
              key: 'tripFolio',
              render: (pod) => (
                <div>
                  <span className="font-semibold text-[var(--vtx-textPrimary)] block">{pod.tripFolio}</span>
                  <span className="text-xs text-[var(--vtx-textSecondary)]">CP: {pod.waybillFolio}</span>
                </div>
              ),
            },
            {
              header: 'Tipo Documento',
              key: 'documentType',
              render: (pod) => (
                <span className="inline-block px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgSurface)] text-[var(--vtx-textPrimary)] border border-[var(--vtx-borderDefault)] font-mono">
                  {pod.documentType}
                </span>
              ),
            },
            {
              header: 'Receptor',
              key: 'receivedByName',
              render: (pod) => (
                <span className="text-xs text-[var(--vtx-textPrimary)] font-medium">
                  {pod.receivedByName}
                </span>
              ),
            },
            {
              header: 'Fecha Recepción',
              key: 'receivedDateUtc',
              render: (pod) => (
                <span className="text-xs text-[var(--vtx-textSecondary)]">
                  {new Date(pod.receivedDateUtc).toLocaleDateString()}
                </span>
              ),
            },
            {
              header: 'Firmado / Sellado',
              key: 'isSignedPod',
              render: (pod) => (
                <div className="flex items-center gap-1.5 text-xs">
                  {pod.isSignedPod ? (
                    <span className="text-[var(--vtx-semanticOkText)] font-medium">✓ Firma</span>
                  ) : (
                    <span className="text-[var(--vtx-semanticCritText)]">✗ Sin Firma</span>
                  )}
                  {pod.hasStamp && <span className="text-[var(--vtx-semanticCryoText)] font-medium">✓ Sello</span>}
                </div>
              ),
            },
            {
              header: 'Estatus Auditoría',
              key: 'validationStatus',
              render: (pod) => (
                <VortexStatusBadge
                  status={pod.validationStatus}
                  labelOverride={pod.validationStatus}
                />
              ),
            },
            {
              header: 'Auditor / Notas',
              key: 'auditedBy',
              render: (pod) => (
                <div className="text-xs max-w-xs">
                  {pod.auditedBy && (
                    <span className="font-semibold text-[var(--vtx-textPrimary)] block">{pod.auditedBy}</span>
                  )}
                  <span className="text-[var(--vtx-textSecondary)] truncate block">
                    {pod.auditNotes || 'Sin notas'}
                  </span>
                </div>
              ),
            },
            {
              header: 'Acciones',
              key: 'id',
              render: (pod) => (
                <div className="text-right">
                  {pod.validationStatus === 'PENDIENTE_AUDITORIA' && (
                    <VortexButton
                      variant="secondary"
                      size="sm"
                      onClick={() => onOpenAuditModal(pod)}
                    >
                      
                      {t('Auditar')}
                    </VortexButton>
                  )}
                </div>
              ),
            },
          ]}
        />
      )}
    </VortexBlockShell>
  );
};
