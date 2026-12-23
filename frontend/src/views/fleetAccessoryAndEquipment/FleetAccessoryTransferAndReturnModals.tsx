import React from 'react';
import {
  VehicleAccessoryAssignmentDto,
  TransferAccessoryRequest,
  ReturnAccessoryRequest,
} from '../../types/modular-engine';
import {
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

export interface FleetAccessoryTransferAndReturnModalsProps {
  showTransferModal: boolean;
  selectedAssignmentForTransfer: VehicleAccessoryAssignmentDto | null;
  transferForm: TransferAccessoryRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<TransferAccessoryRequest>>;
  onTransferSubmit: (e: React.FormEvent) => void;
  onCloseTransfer: () => void;

  showReturnModal: boolean;
  selectedAssignmentForReturn: VehicleAccessoryAssignmentDto | null;
  returnForm: ReturnAccessoryRequest;
  setReturnForm: React.Dispatch<React.SetStateAction<ReturnAccessoryRequest>>;
  onReturnSubmit: (e: React.FormEvent) => void;
  onCloseReturn: () => void;
}

export const FleetAccessoryTransferAndReturnModals: React.FC<FleetAccessoryTransferAndReturnModalsProps> = ({
  showTransferModal,
  selectedAssignmentForTransfer,
  transferForm,
  setTransferForm,
  onTransferSubmit,
  onCloseTransfer,
  showReturnModal,
  selectedAssignmentForReturn,
  returnForm,
  setReturnForm,
  onReturnSubmit,
  onCloseReturn,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showTransferModal && selectedAssignmentForTransfer && (
        <VortexModal
          isOpen={true}
          onClose={onCloseTransfer}
          title={<>Traspaso de Accesorio a Otra Unidad</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onTransferSubmit} className="space-y-3">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
              <div>
                <span className="font-semibold">Accesorio:</span> {selectedAssignmentForTransfer.accessoryName}
              </div>
              <div>
                <span className="font-semibold">Origen Actual:</span> {selectedAssignmentForTransfer.vehicleEcoNumber}
              </div>
              <div>
                <span className="font-semibold">{t('Serie:')}</span> {selectedAssignmentForTransfer.serialNumber}
              </div>
            </div>

            <VortexInput
              label="Nueva Eco Unidad Destino"
              required
              value={transferForm.newVehicleEcoNumber}
              onChange={(val) => setTransferForm({ ...transferForm, newVehicleEcoNumber: val })}
              placeholder="Ej. TR-108"
            />

            <VortexInput
              label="Nuevo Custodio / Operador"
              value={transferForm.newCustodianEmployeeName}
              onChange={(val) => setTransferForm({ ...transferForm, newCustodianEmployeeName: val })}
              placeholder={t('Ej. Rodrigo Silva Operador')}
            />

            <VortexTextarea
              label="Motivo del Traspaso"
              required
              rows={2}
              value={transferForm.reason}
              onChange={(val) => setTransferForm({ ...transferForm, reason: val })}
              placeholder={t('Ej. Reubicación para viaje refrigerado de exportación')}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseTransfer}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Confirmar Traspaso
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showReturnModal && selectedAssignmentForReturn && (
        <VortexModal
          isOpen={true}
          onClose={onCloseReturn}
          title={<>Devolución de Accesorio a Almacén</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={onReturnSubmit} className="space-y-3">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
              <div>
                <span className="font-semibold">Accesorio:</span> {selectedAssignmentForReturn.accessoryName}
              </div>
              <div>
                <span className="font-semibold">Unidad Remitente:</span> {selectedAssignmentForReturn.vehicleEcoNumber}
              </div>
            </div>

            <VortexInput
              label="Receptor en Almacén"
              required
              value={returnForm.receivedByWarehouseEmployee}
              onChange={(val) => setReturnForm({ ...returnForm, receivedByWarehouseEmployee: val })}
            />

            <VortexTextarea
              label="Motivo de Devolución"
              required
              rows={2}
              value={returnForm.reason}
              onChange={(val) => setReturnForm({ ...returnForm, reason: val })}
              placeholder={t('Ej. Unidad entra a taller de pintura / mantenimiento')}
            />

            <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="secondary"
                onClick={onCloseReturn}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Entrada a Almacén
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
