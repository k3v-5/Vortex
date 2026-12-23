import React from 'react';
import {
  IaveTagTransactionDto,
  TollClearanceDisputeDto,
  RegisterTollDisputeRequest,
  ResolveTollDisputeRequest,
  AssignTollToTripLiquidationRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';

interface TollBoothAndIaveDisputeAndLiquidationModalsProps {
  showDisputeModal: boolean;
  setShowDisputeModal: (show: boolean) => void;
  selectedTransactionForDispute: IaveTagTransactionDto | null;
  disputePayload: RegisterTollDisputeRequest;
  setDisputePayload: React.Dispatch<React.SetStateAction<RegisterTollDisputeRequest>>;
  handleRegisterDispute: (e: React.FormEvent) => Promise<void>;
  showResolveDisputeModal: boolean;
  setShowResolveDisputeModal: (show: boolean) => void;
  selectedDisputeForResolve: TollClearanceDisputeDto | null;
  resolveDisputePayload: ResolveTollDisputeRequest;
  setResolveDisputePayload: React.Dispatch<React.SetStateAction<ResolveTollDisputeRequest>>;
  handleResolveDispute: (e: React.FormEvent) => Promise<void>;
  showAssignLiquidationModal: boolean;
  setShowAssignLiquidationModal: (show: boolean) => void;
  selectedTransactionForLiquidation: IaveTagTransactionDto | null;
  assignLiquidationPayload: AssignTollToTripLiquidationRequest;
  setAssignLiquidationPayload: React.Dispatch<React.SetStateAction<AssignTollToTripLiquidationRequest>>;
  handleAssignLiquidation: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const TollBoothAndIaveDisputeAndLiquidationModals: React.FC<TollBoothAndIaveDisputeAndLiquidationModalsProps> = ({
  showDisputeModal,
  setShowDisputeModal,
  selectedTransactionForDispute,
  disputePayload,
  setDisputePayload,
  handleRegisterDispute,
  showResolveDisputeModal,
  setShowResolveDisputeModal,
  selectedDisputeForResolve,
  resolveDisputePayload,
  setResolveDisputePayload,
  handleResolveDispute,
  showAssignLiquidationModal,
  setShowAssignLiquidationModal,
  selectedTransactionForLiquidation,
  assignLiquidationPayload,
  setAssignLiquidationPayload,
  handleAssignLiquidation,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showDisputeModal && selectedTransactionForDispute && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisputeModal(false)}
          title="Registrar Aclaración / Disputa de Peaje"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterDispute} className="space-y-4">
            <VortexSelect
              label="Tipo de Controversia *"
              value={disputePayload.disputeType}
              onChange={(val) => setDisputePayload({ ...disputePayload, disputeType: val })}
              options={[
                { value: 'DuplicateCharge', label: 'Cobro Duplicado' },
                { value: 'WrongAxleCategory', label: 'Categoría Errónea de Eje' },
                { value: 'UnauthorizedCrossing', label: 'Cruce No Reconocido' },
                { value: 'TagCloned', label: 'Posible Tag Clonado' },
                { value: 'RateDiscrepancy', label: 'Discrepancia en Tarifa Oficial' },
              ]}
            />
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Monto Reclamado *"
                type="number"
                step="0.01"
                required
                value={disputePayload.claimedAmount.toString()}
                onChange={(val) => setDisputePayload({ ...disputePayload, claimedAmount: Number(val) || 0 })}
              />
              <VortexInput
                label="Ticket Concesionaria"
                value={disputePayload.concessionaireTicketNumber || ''}
                onChange={(val) => setDisputePayload({ ...disputePayload, concessionaireTicketNumber: val })}
              />
            </div>
            <div className="flex justify-end gap-3 pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDisputeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="secondary"
              >
                Registrar Aclaración
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showResolveDisputeModal && selectedDisputeForResolve && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowResolveDisputeModal(false)}
          title={`Dictaminar Aclaración ${selectedDisputeForResolve.disputeFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleResolveDispute} className="space-y-4">
            <VortexSelect
              label="Resolución *"
              value={resolveDisputePayload.status}
              onChange={(val) => setResolveDisputePayload({ ...resolveDisputePayload, status: val })}
              options={[
                { value: 'ApprovedRefund', label: 'Reembolso Aprobado' },
                { value: 'RejectedByConcessionaire', label: 'Rechazado por Concesionaria' },
                { value: 'Closed', label: 'Cerrado sin Bonificación' },
              ]}
            />
            <VortexInput
              label="Monto Reembolsado"
              type="number"
              step="0.01"
              value={(resolveDisputePayload.refundedAmount || 0).toString()}
              onChange={(val) => setResolveDisputePayload({ ...resolveDisputePayload, refundedAmount: Number(val) || 0 })}
            />
            <div className="flex justify-end gap-3 pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowResolveDisputeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                
                {t('Guardar Dictamen')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAssignLiquidationModal && selectedTransactionForLiquidation && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAssignLiquidationModal(false)}
          title={t('Asignar Cruce a Liquidación de Viaje')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAssignLiquidation} className="space-y-4">
            <VortexInput
              label="Folio / ID de Bitácora de Viaje *"
              type="number"
              required
              value={assignLiquidationPayload.tripAssignmentId.toString()}
              onChange={(val) => setAssignLiquidationPayload({ ...assignLiquidationPayload, tripAssignmentId: Number(val) || 0 })}
            />
            <VortexInput
              label="Monto a Imputar *"
              type="number"
              step="0.01"
              required
              value={assignLiquidationPayload.amountApplied.toString()}
              onChange={(val) => setAssignLiquidationPayload({ ...assignLiquidationPayload, amountApplied: Number(val) || 0 })}
            />
            <div className="flex justify-end gap-3 pt-2">
              <VortexButton
                variant="secondary"
                onClick={() => setShowAssignLiquidationModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                loading={loading} disabled={loading}
                variant="primary"
              >
                Asignar a Bitácora
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
