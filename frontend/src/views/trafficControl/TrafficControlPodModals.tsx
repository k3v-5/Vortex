import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateFleetEquipmentPlacementRequest,
  TripProofOfDeliveryDocumentDto,
  SubmitTripProofOfDeliveryRequest,
  AuditProofOfDeliveryRequest,
} from '../../types/modular-engine';

export interface TrafficControlPodModalsProps {
  showPlacementModal: boolean;
  onClosePlacementModal: () => void;
  placementForm: CreateFleetEquipmentPlacementRequest;
  setPlacementForm: React.Dispatch<React.SetStateAction<CreateFleetEquipmentPlacementRequest>>;
  onSubmitPlacement: (e: React.FormEvent) => void;

  showPodModal: boolean;
  onClosePodModal: () => void;
  podForm: SubmitTripProofOfDeliveryRequest;
  setPodForm: React.Dispatch<React.SetStateAction<SubmitTripProofOfDeliveryRequest>>;
  onSubmitPod: (e: React.FormEvent) => void;

  showAuditModal: boolean;
  onCloseAuditModal: () => void;
  auditForm: AuditProofOfDeliveryRequest;
  setAuditForm: React.Dispatch<React.SetStateAction<AuditProofOfDeliveryRequest>>;
  onSubmitAudit: (e: React.FormEvent) => void;
  selectedPod: TripProofOfDeliveryDocumentDto | null;
}

export const TrafficControlPodModals: React.FC<TrafficControlPodModalsProps> = ({
  showPlacementModal,
  onClosePlacementModal,
  placementForm,
  setPlacementForm,
  onSubmitPlacement,
  showPodModal,
  onClosePodModal,
  podForm,
  setPodForm,
  onSubmitPod,
  showAuditModal,
  onCloseAuditModal,
  auditForm,
  setAuditForm,
  onSubmitAudit,
  selectedPod,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showPlacementModal && (
        <VortexModal
          isOpen={showPlacementModal}
          onClose={onClosePlacementModal}
          title="Programar Colocación de Remolque / Equipo"
        >
          <form onSubmit={onSubmitPlacement} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Folio de Colocación"
                value={placementForm.placementFolio}
                onChange={(val) => setPlacementForm((prev) => ({ ...prev, placementFolio: val }))}
                placeholder="COL-2026-001"
                required
              />
              <VortexInput
                label="ID Cliente Destino"
                type="number"
                min={1}
                value={placementForm.customerId ? String(placementForm.customerId) : ''}
                onChange={(val) =>
                  setPlacementForm((prev) => ({ ...prev, customerId: Number(val) || 0 }))
                }
                required
              />
              <VortexInput
                label="Cliente Destino"
                value={placementForm.customerName}
                onChange={(val) => setPlacementForm((prev) => ({ ...prev, customerName: val }))}
                placeholder="Nombre de la planta o cliente"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Patio / Origen"
                value={placementForm.originLocationName}
                onChange={(val) => setPlacementForm((prev) => ({ ...prev, originLocationName: val }))}
                required
              />
              <VortexInput
                label="Destino de Colocación"
                value={placementForm.destinationLocationName}
                onChange={(val) =>
                  setPlacementForm((prev) => ({ ...prev, destinationLocationName: val }))
                }
                placeholder="Rampa 5 Cedis"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Remolque / Caja')}
                value={placementForm.trailerCode}
                onChange={(val) => setPlacementForm((prev) => ({ ...prev, trailerCode: val }))}
                placeholder="R-53-01"
                required
              />
              <VortexInput
                label="Tractor de Maniobra"
                value={placementForm.unitCode}
                onChange={(val) => setPlacementForm((prev) => ({ ...prev, unitCode: val }))}
                placeholder="T-100 (Opcional)"
              />
            </div>

            <VortexInput
              label="Tarifa de Maniobra"
              type="number"
              value={placementForm.tariffAmount.toString()}
              onChange={(val) =>
                setPlacementForm((prev) => ({ ...prev, tariffAmount: parseFloat(val) || 0 }))
              }
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onClosePlacementModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Programar Colocación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPodModal && (
        <VortexModal
          isOpen={showPodModal}
          onClose={onClosePodModal}
          title={t('Carga de Evidencia Documental POD')}
        >
          <form onSubmit={onSubmitPod} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Folio de Viaje')}
                value={podForm.tripFolio}
                onChange={(val) => setPodForm((prev) => ({ ...prev, tripFolio: val }))}
                placeholder="VIAJE-2026-XXXX"
                required
              />
              <VortexInput
                label="Folio Carta Porte"
                value={podForm.waybillFolio}
                onChange={(val) => setPodForm((prev) => ({ ...prev, waybillFolio: val }))}
                placeholder="CP-001"
                required
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label={t('Tipo de Documento')}
                value={podForm.documentType}
                onChange={(val) => setPodForm((prev) => ({ ...prev, documentType: val }))}
                options={[
                  { value: 'POD', label: 'POD' },
                  { value: 'SELLO_REMISION', label: 'SELLO_REMISION' },
                  { value: 'CARTA_PORTE_FIRMADA', label: 'CARTA_PORTE_FIRMADA' },
                  { value: 'TICKET_BASCULA', label: 'TICKET_BASCULA' },
                  { value: 'HOJA_DE_INSPECCION', label: 'HOJA_DE_INSPECCION' },
                ]}
              />
              <VortexInput
                label="Recibido Por (Firma)"
                value={podForm.receivedByName}
                onChange={(val) => setPodForm((prev) => ({ ...prev, receivedByName: val }))}
                placeholder="Nombre de quien recibe en destino"
                required
              />
            </div>

            <VortexInput
              label="Ruta / URI del Archivo Digital"
              value={podForm.fileStorageUri}
              onChange={(val) => setPodForm((prev) => ({ ...prev, fileStorageUri: val }))}
              placeholder="https://storage.vortex.com/pods/2026/04/pod.pdf"
              required
            />

            <div className="flex items-center gap-6 p-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-md">
              <VortexCheckbox
                checked={podForm.isSignedPod}
                onChange={(checked) => setPodForm((prev) => ({ ...prev, isSignedPod: checked }))}
                label="Documento Firmado"
              />
              <VortexCheckbox
                checked={podForm.hasStamp}
                onChange={(checked) => setPodForm((prev) => ({ ...prev, hasStamp: checked }))}
                label="Sello Físico / Digital"
              />
            </div>

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onClosePodModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Subir Evidencia
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuditModal && (
        <VortexModal
          isOpen={showAuditModal}
          onClose={onCloseAuditModal}
          title={`Auditar Evidencia POD: ${selectedPod?.tripFolio}`}
        >
          <form onSubmit={onSubmitAudit} className="space-y-4">
            <VortexSelect
              label="Resultado de Auditoría"
              value={auditForm.validationStatus}
              onChange={(val) => setAuditForm((prev) => ({ ...prev, validationStatus: val }))}
              options={[
                { value: 'APROBADO', label: 'APROBADO' },
                { value: 'RECHAZADO', label: 'RECHAZADO' },
              ]}
            />

            <VortexInput
              label={t('Auditor Responsable')}
              value={auditForm.auditedBy}
              onChange={(val) => setAuditForm((prev) => ({ ...prev, auditedBy: val }))}
              required
            />

            <VortexTextarea
              label="Observaciones y Motivo (en caso de rechazo)"
              value={auditForm.auditNotes}
              onChange={(val) => setAuditForm((prev) => ({ ...prev, auditNotes: val }))}
              placeholder="Sello borroso, falta firma del receptor o documento ilegible..."
            />

            <div className="flex justify-end gap-2 pt-2">
              <VortexButton variant="ghost" type="button" onClick={onCloseAuditModal}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant={auditForm.validationStatus === 'APROBADO' ? 'primary' : 'danger'}
                type="submit"
              >
                Confirmar Dictamen
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
