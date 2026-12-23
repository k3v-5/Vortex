import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  BulkFuelStorageTankDto,
  BulkFuelTransferDto,
  CreateBulkFuelTransferRequest,
  ConfirmBulkFuelTransferRequest,
  ExecuteAnnex30ReconciliationRequest,
} from '../../types/modular-engine';

interface BulkFuelStorageTransferAndAnnex30ModalsProps {
  loading: boolean;
  tanks: BulkFuelStorageTankDto[];
  showCreateTransferModal: boolean;
  setShowCreateTransferModal: (open: boolean) => void;
  transferForm: CreateBulkFuelTransferRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<CreateBulkFuelTransferRequest>>;
  handleCreateTransfer: (e?: React.FormEvent) => Promise<void>;
  showConfirmTransferModal: boolean;
  setShowConfirmTransferModal: (open: boolean) => void;
  selectedTransfer: BulkFuelTransferDto | null;
  confirmTransferForm: ConfirmBulkFuelTransferRequest;
  setConfirmTransferForm: React.Dispatch<React.SetStateAction<ConfirmBulkFuelTransferRequest>>;
  handleConfirmTransfer: (e?: React.FormEvent) => Promise<void>;
  showExecuteReconciliationModal: boolean;
  setShowExecuteReconciliationModal: (open: boolean) => void;
  reconciliationForm: ExecuteAnnex30ReconciliationRequest;
  setReconciliationForm: React.Dispatch<React.SetStateAction<ExecuteAnnex30ReconciliationRequest>>;
  handleExecuteReconciliation: (e?: React.FormEvent) => Promise<void>;
}

export const BulkFuelStorageTransferAndAnnex30Modals: React.FC<BulkFuelStorageTransferAndAnnex30ModalsProps> = ({
  loading,
  tanks,
  showCreateTransferModal,
  setShowCreateTransferModal,
  transferForm,
  setTransferForm,
  handleCreateTransfer,
  showConfirmTransferModal,
  setShowConfirmTransferModal,
  selectedTransfer,
  confirmTransferForm,
  setConfirmTransferForm,
  handleConfirmTransfer,
  showExecuteReconciliationModal,
  setShowExecuteReconciliationModal,
  reconciliationForm,
  setReconciliationForm,
  handleExecuteReconciliation,
}) => {
  const { t: vt } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && transferForm.authorizedBy !== sessionAuthorizer) {
      setTransferForm({ ...transferForm, authorizedBy: sessionAuthorizer });
    }
  }, [sessionAuthorizer, transferForm.authorizedBy]);

  return (
    <>
      {showCreateTransferModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreateTransferModal(false)}
          title="Solicitud de Traspaso de Combustible"
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCreateTransferModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleCreateTransfer()}
                loading={loading}
              >
                Apartar Volumen & Enviar
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tanque Origen"
                value={String(transferForm.sourceTankId)}
                onChange={(val) => setTransferForm({ ...transferForm, sourceTankId: Number(val) })}
                options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} (${t.yardLocation})` }))}
                required
              />
              <VortexSelect
                label="Tanque Destino"
                value={String(transferForm.targetTankId)}
                onChange={(val) => setTransferForm({ ...transferForm, targetTankId: Number(val) })}
                options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} (${t.yardLocation})` }))}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Litros a Enviar"
                type="number"
                value={String(transferForm.transferredLitersSent ?? '')}
                onChange={(val) => setTransferForm({ ...transferForm, transferredLitersSent: Number(val) })}
                required
              />
              <VortexInput
                label="Temperatura Origen (°C)"
                type="number"
                value={String(transferForm.sourceTemperatureCelsius ?? '')}
                onChange={(val) => setTransferForm({ ...transferForm, sourceTemperatureCelsius: Number(val) })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Vehículo Nodriza / Placas"
                value={transferForm.transportVehiclePlate}
                onChange={(val) => setTransferForm({ ...transferForm, transportVehiclePlate: val })}
              />
              <VortexInput
                label="Chofer de Traslado"
                value={transferForm.driverName}
                onChange={(val) => setTransferForm({ ...transferForm, driverName: val })}
                required
              />
            </div>
            <VortexInput
              label={vt('Autorizado Por')}
              readOnly
              disabled
              value={sessionAuthorizer}
              required
            />
          </div>
        </VortexModal>
      )}

      {showConfirmTransferModal && selectedTransfer && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowConfirmTransferModal(false)}
          title={vt('Confirmar Recepción de Traspaso')}
          maxWidthClass="max-w-md"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowConfirmTransferModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                size="sm"
                onClick={() => handleConfirmTransfer()}
                loading={loading}
              >
                Acreditar Volumen a Destino
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="text-xs text-[color:var(--vtx-textMuted)] space-y-1">
              <div>{vt('Folio:')} <span className="font-bold text-[var(--vtx-textPrimary)]">{selectedTransfer.transferFolio}</span></div>
              <div>{vt('Origen:')} <span className="text-[color:var(--vtx-textPrimary)]">{selectedTransfer.sourceTankCode}</span> ➔ Destino: <span className="text-[color:var(--vtx-textPrimary)]">{selectedTransfer.targetTankCode}</span></div>
              <div>Litros Enviados: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedTransfer.transferredLitersSent.toLocaleString()} L</span></div>
            </div>
            <VortexInput
              label="Litros Físicos Recibidos en Tanque Destino"
              type="number"
              value={String(confirmTransferForm.transferredLitersReceived ?? '')}
              onChange={(val) => setConfirmTransferForm({ ...confirmTransferForm, transferredLitersReceived: Number(val) })}
              required
            />
            <VortexInput
              label="Temperatura Destino (°C)"
              type="number"
              value={String(confirmTransferForm.targetTemperatureCelsius ?? '')}
              onChange={(val) => setConfirmTransferForm({ ...confirmTransferForm, targetTemperatureCelsius: Number(val) })}
              required
            />
            <VortexInput
              label="Confirmado Por (Responsable Patio)"
              value={confirmTransferForm.confirmedBy}
              onChange={(val) => setConfirmTransferForm({ ...confirmTransferForm, confirmedBy: val })}
              required
            />
          </div>
        </VortexModal>
      )}

      {showExecuteReconciliationModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowExecuteReconciliationModal(false)}
          title={vt('Ejecutar Conciliación SAT Anexo 30 / 31')}
          maxWidthClass="max-w-lg"
          footer={
            <div className="flex justify-end gap-2">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowExecuteReconciliationModal(false)}
              >
                
                {vt('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => handleExecuteReconciliation()}
                loading={loading}
              >
                Calcular Balance Volumétrico
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-3 text-xs">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Tanque a Conciliar"
                value={String(reconciliationForm.storageTankId)}
                onChange={(val) => setReconciliationForm({ ...reconciliationForm, storageTankId: Number(val) })}
                options={tanks.map((t) => ({ value: String(t.id), label: `${t.tankCode} - ${t.tankName}` }))}
                required
              />
              <VortexInput
                label="Fecha de Corte"
                type="date"
                value={reconciliationForm.reconciliationDate}
                onChange={(val) => setReconciliationForm({ ...reconciliationForm, reconciliationDate: val })}
                required
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Inventario Cierre Sonda Veeder-Root (L)"
                type="number"
                value={String(reconciliationForm.physicalVeederRootClosingLiters ?? '')}
                onChange={(val) => setReconciliationForm({ ...reconciliationForm, physicalVeederRootClosingLiters: Number(val) })}
                required
              />
              <VortexInput
                label="Temperatura Promedio 24h (°C)"
                type="number"
                value={String(reconciliationForm.averageTemperatureCelsius ?? '')}
                onChange={(val) => setReconciliationForm({ ...reconciliationForm, averageTemperatureCelsius: Number(val) })}
                required
              />
            </div>
            <VortexTextarea
              label="Comentarios / Observaciones de Auditoría"
              rows={3}
              value={reconciliationForm.auditorComments}
              onChange={(val) => setReconciliationForm({ ...reconciliationForm, auditorComments: val })}
            />
          </div>
        </VortexModal>
      )}
    </>
  );
};
