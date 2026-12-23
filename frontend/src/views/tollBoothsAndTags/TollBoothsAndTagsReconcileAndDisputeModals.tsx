import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  TollCrossRecordDto,
  ReconcileTollCrossDto,
  AssociateSatInvoiceUuidDto,
  TollDisputeClaimDto,
  CreateTollDisputeClaimDto,
  ResolveTollDisputeClaimDto,
} from '../../types/modular-engine';

interface TollBoothsAndTagsReconcileAndDisputeModalsProps {
  showReconcileCrossModal: boolean;
  setShowReconcileCrossModal: (val: boolean) => void;
  selectedCross: TollCrossRecordDto | null;
  handleReconcileCross: (e: React.FormEvent) => void;
  reconcileDto: ReconcileTollCrossDto;
  setReconcileDto: React.Dispatch<React.SetStateAction<ReconcileTollCrossDto>>;
  modalReconcileFolioId: string;
  modalReconcileDriverId: string;
  modalReconcileVehicleId: string;

  showAssociateUuidModal: boolean;
  setShowAssociateUuidModal: (val: boolean) => void;
  handleAssociateUuid: (e: React.FormEvent) => void;
  associateUuidDto: AssociateSatInvoiceUuidDto;
  setAssociateUuidDto: React.Dispatch<React.SetStateAction<AssociateSatInvoiceUuidDto>>;
  modalAssociateUuidId: string;

  showCreateDisputeModal: boolean;
  setShowCreateDisputeModal: (val: boolean) => void;
  handleCreateDispute: (e: React.FormEvent) => void;
  createDisputeDto: CreateTollDisputeClaimDto;
  setCreateDisputeDto: React.Dispatch<React.SetStateAction<CreateTollDisputeClaimDto>>;
  modalDisputeReasonId: string;
  modalDisputeAmountId: string;
  modalDisputeTicketId: string;
  modalDisputeNotesId: string;

  showResolveDisputeModal: boolean;
  setShowResolveDisputeModal: (val: boolean) => void;
  selectedDispute: TollDisputeClaimDto | null;
  handleResolveDispute: (e: React.FormEvent) => void;
  resolveDisputeDto: ResolveTollDisputeClaimDto;
  setResolveDisputeDto: React.Dispatch<React.SetStateAction<ResolveTollDisputeClaimDto>>;
  modalResolveStatusId: string;
  modalResolveRefundId: string;
  modalResolveNotesId: string;
}

export const TollBoothsAndTagsReconcileAndDisputeModals: React.FC<TollBoothsAndTagsReconcileAndDisputeModalsProps> = ({
  showReconcileCrossModal,
  setShowReconcileCrossModal,
  selectedCross,
  handleReconcileCross,
  reconcileDto,
  setReconcileDto,
  modalReconcileFolioId,
  modalReconcileDriverId,
  modalReconcileVehicleId,
  showAssociateUuidModal,
  setShowAssociateUuidModal,
  handleAssociateUuid,
  associateUuidDto,
  setAssociateUuidDto,
  modalAssociateUuidId,
  showCreateDisputeModal,
  setShowCreateDisputeModal,
  handleCreateDispute,
  createDisputeDto,
  setCreateDisputeDto,
  modalDisputeReasonId,
  modalDisputeAmountId,
  modalDisputeTicketId,
  modalDisputeNotesId,
  showResolveDisputeModal,
  setShowResolveDisputeModal,
  selectedDispute,
  handleResolveDispute,
  resolveDisputeDto,
  setResolveDisputeDto,
  modalResolveStatusId,
  modalResolveRefundId,
  modalResolveNotesId,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showReconcileCrossModal && selectedCross && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowReconcileCrossModal(false)}
          title={`Conciliar Cruce ${selectedCross.crossFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReconcileCross} className="space-y-3">
            <VortexInput
              id={modalReconcileFolioId}
              label="Folio Orden de Asignación / Viaje *"
              required
              value={reconcileDto.tripAssignmentFolio}
              onChange={(val) => setReconcileDto({ ...reconcileDto, tripAssignmentFolio: val })}
              placeholder="ASIG-2026-0001"
            />

            <VortexInput
              id={modalReconcileDriverId}
              label={t('Nombre del Operador')}
              value={reconcileDto.driverFullName || ''}
              onChange={(val) => setReconcileDto({ ...reconcileDto, driverFullName: val })}
            />

            <VortexInput
              id={modalReconcileVehicleId}
              label={t('Económico Unidad')}
              value={reconcileDto.vehicleEconomicNumber || ''}
              onChange={(val) => setReconcileDto({ ...reconcileDto, vehicleEconomicNumber: val })}
            />

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowReconcileCrossModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Conciliar Cruce
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAssociateUuidModal && selectedCross && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAssociateUuidModal(false)}
          title={t('Asociar Factura Fiscal CFDI 4.0')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAssociateUuid} className="space-y-3">
            <VortexInput
              id={modalAssociateUuidId}
              label="UUID Fiscal SAT (36 caracteres) *"
              required
              maxLength={36}
              value={associateUuidDto.satInvoiceUuid}
              onChange={(val) => setAssociateUuidDto({ ...associateUuidDto, satInvoiceUuid: val })}
              placeholder="A1B2C3D4-E5F6-7890-ABCD-EF1234567890"
            />

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAssociateUuidModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
              >
                Vincular Factura
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCreateDisputeModal && selectedCross && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateDisputeModal(false)}
          title={`Iniciar Disputa de Cargo (${selectedCross.crossFolio})`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateDispute} className="space-y-3">
            <VortexSelect
              id={modalDisputeReasonId}
              label="Motivo del Reclamo *"
              value={createDisputeDto.disputeReason}
              onChange={(val) => setCreateDisputeDto({ ...createDisputeDto, disputeReason: val })}
              options={[
                { value: 'DOBLE_CARGO', label: 'Doble cargo por lectura en carril contiguo' },
                { value: 'TAG_CLONADO', label: 'Sospecha de tag clonado o adulterado' },
                { value: 'TARIFA_INCORRECTA_EJE', label: 'Tarifa incorrecta por sensor de eje defectuoso' },
                { value: 'CRUCE_NO_RECONOCIDO', label: 'Cruce no reconocido fuera de horario/ruta' },
              ]}
            />

            <VortexInput
              id={modalDisputeAmountId}
              label="Monto en Disputa ($ MXN) *"
              type="number"
              step="0.01"
              required
              value={createDisputeDto.claimAmount.toString()}
              onChange={(val) => setCreateDisputeDto({ ...createDisputeDto, claimAmount: parseFloat(val) || 0 })}
            />

            <VortexInput
              id={modalDisputeTicketId}
              label="Ticket / Folio de Concesionaria"
              value={createDisputeDto.concessionaireTicketNumber || ''}
              onChange={(val) => setCreateDisputeDto({ ...createDisputeDto, concessionaireTicketNumber: val })}
              placeholder="CAPUFE-TKT-991122"
            />

            <VortexTextarea
              id={modalDisputeNotesId}
              label="Observaciones y Justificación"
              value={createDisputeDto.resolutionNotes || ''}
              onChange={(val) => setCreateDisputeDto({ ...createDisputeDto, resolutionNotes: val })}
              rows={2}
            />

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowCreateDisputeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="danger"
              >
                Reportar Disputa
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveDisputeModal && selectedDispute && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowResolveDisputeModal(false)}
          title={`Resolución de Reclamación ${selectedDispute.claimFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleResolveDispute} className="space-y-3">
            <VortexSelect
              id={modalResolveStatusId}
              label="Dictamen de Resolución *"
              value={resolveDisputeDto.claimStatus}
              onChange={(val) => setResolveDisputeDto({ ...resolveDisputeDto, claimStatus: val })}
              options={[
                { value: 'BONIFICADO_FAVOR', label: 'Bonificado a Favor (Reintegrar saldo en Tag)' },
                { value: 'RECHAZADO', label: 'Rechazado por Concesionaria (Cargo en firme)' },
              ]}
            />

            {resolveDisputeDto.claimStatus === 'BONIFICADO_FAVOR' && (
              <VortexInput
                id={modalResolveRefundId}
                label="Monto a Bonificar / Reintegrar ($ MXN) *"
                type="number"
                step="0.01"
                required
                value={resolveDisputeDto.refundAmount.toString()}
                onChange={(val) => setResolveDisputeDto({ ...resolveDisputeDto, refundAmount: parseFloat(val) || 0 })}
              />
            )}

            <VortexTextarea
              id={modalResolveNotesId}
              label="Notas de Resolución y Oficio Concesionaria *"
              required
              value={resolveDisputeDto.resolutionNotes}
              onChange={(val) => setResolveDisputeDto({ ...resolveDisputeDto, resolutionNotes: val })}
              rows={3}
              placeholder="Oficio de resolución favorable de CAPUFE por nota de crédito..."
            />

            <div className="flex justify-end gap-2 pt-4 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowResolveDisputeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Aplicar Resolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
