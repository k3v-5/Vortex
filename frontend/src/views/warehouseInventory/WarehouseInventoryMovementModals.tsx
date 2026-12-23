import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import { WarehouseInventoryState } from './useWarehouseInventoryState';
import { Send } from 'lucide-react';

interface WarehouseInventoryMovementModalsProps {
  state: WarehouseInventoryState;
  handleRegisterExpressIssue: (e: React.FormEvent) => Promise<void>;
  handleCreateTransfer: (e: React.FormEvent) => Promise<void>;
  handleConfirmTransferSubmit: (e: React.FormEvent) => Promise<void>;
}

export const WarehouseInventoryMovementModals: React.FC<WarehouseInventoryMovementModalsProps> = ({
  state,
  handleRegisterExpressIssue,
  handleCreateTransfer,
  handleConfirmTransferSubmit,
}) => {
  const { t } = useVortexI18n();
  const {
    stores,
    showExpressIssueModal,
    setShowExpressIssueModal,
    showTransferModal,
    setShowTransferModal,
    showConfirmTransferModal,
    setShowConfirmTransferModal,
    selectedTransferForConfirm,
    confirmReceiverEmployeeId,
    setConfirmReceiverEmployeeId,
    confirmReceiverName,
    setConfirmReceiverName,
    confirmNotes,
    setConfirmNotes,
    expressForm,
    setExpressForm,
    transferForm,
    setTransferForm,
  } = state;

  return (
    <>
      {showExpressIssueModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowExpressIssueModal(false)}
          title="Registrar Vale de Salida Express"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterExpressIssue} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Almacén Origen"
                value={String(expressForm.sourceWarehouseId)}
                onChange={(val) => setExpressForm({ ...expressForm, sourceWarehouseId: Number(val) })}
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
              <VortexInput
                label="Vehículo / Eco"
                required
                value={expressForm.vehicleEcoNumber}
                onChange={(val) => setExpressForm({ ...expressForm, vehicleEcoNumber: val.toUpperCase() })}
                className="font-mono font-bold"
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('ID Unidad')}
                type="number"
                min={1}
                required
                value={String(expressForm.vehicleUnitId)}
                onChange={(val) => setExpressForm({ ...expressForm, vehicleUnitId: Number(val) || 0 })}
              />
              <VortexInput
                label="ID Empleado Solicitante"
                type="number"
                min={1}
                required
                value={String(expressForm.requesterEmployeeId)}
                onChange={(val) => setExpressForm({ ...expressForm, requesterEmployeeId: Number(val) || 0 })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Mecánico Solicitante"
                required
                value={expressForm.requesterName}
                onChange={(val) => setExpressForm({ ...expressForm, requesterName: val })}
              />
              <VortexInput
                label="Almacenista Despachador"
                required
                value={expressForm.dispatcherName}
                onChange={(val) => setExpressForm({ ...expressForm, dispatcherName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Empleado Almacenista"
                type="number"
                min={1}
                required
                value={String(expressForm.dispatcherEmployeeId)}
                onChange={(val) => setExpressForm({ ...expressForm, dispatcherEmployeeId: Number(val) || 0 })}
              />
              <VortexInput
                label="ID Producto"
                type="number"
                min={1}
                required
                value={String(expressForm.productId)}
                onChange={(val) => setExpressForm({ ...expressForm, productId: Number(val) || 0 })}
              />
            </div>

            <VortexInput
              label="Orden de Trabajo (Opcional - Dejar vacío si es Urgencia de Flota)"
              placeholder="OT-00812 (o vacío)"
              value={String(expressForm.workOrderId || '')}
              onChange={(val) => setExpressForm({ ...expressForm, workOrderId: val })}
              className="font-mono"
            />

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-2 border">
              <p className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase">Refacción a Despachar</p>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  placeholder={t('Código SKU (ej. SKU-FILTRO-01)')}
                  required
                  value={expressForm.productCode}
                  onChange={(val) => setExpressForm({ ...expressForm, productCode: val.toUpperCase() })}
                  className="font-mono"
                />
                <VortexInput
                  placeholder={t('Descripción')}
                  required
                  value={expressForm.productName}
                  onChange={(val) => setExpressForm({ ...expressForm, productName: val })}
                />
              </div>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  type="number"
                  label={t('Cantidad')}
                  required
                  value={String(expressForm.quantity)}
                  onChange={(val) => setExpressForm({ ...expressForm, quantity: Number(val) })}
                  className="font-bold"
                />
                <VortexInput
                  type="number"
                  label="Costo Unitario MXN"
                  required
                  value={String(expressForm.unitPrice)}
                  onChange={(val) => setExpressForm({ ...expressForm, unitPrice: Number(val) })}
                  className="font-bold"
                />
              </div>
              <VortexInput
                label="Ubicación / Bin"
                required
                value={expressForm.storageBin}
                onChange={(val) => setExpressForm({ ...expressForm, storageBin: val.toUpperCase() })}
                className="font-mono"
              />
            </div>

            <VortexTextarea
              label="Justificación / Notas"
              rows={2}
              value={expressForm.notes}
              onChange={(val) => setExpressForm({ ...expressForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowExpressIssueModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                icon={Send}
              >
                Emitir Vale Express
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showTransferModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowTransferModal(false)}
          title="Nuevo Traspaso Inter-Bodegas"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateTransfer} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexSelect
                label="Bodega Origen"
                value={String(transferForm.sourceWarehouseId)}
                onChange={(val) => setTransferForm({ ...transferForm, sourceWarehouseId: Number(val) })}
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
              <VortexSelect
                label="Bodega Destino"
                value={String(transferForm.targetWarehouseId)}
                onChange={(val) => setTransferForm({ ...transferForm, targetWarehouseId: Number(val) })}
                options={stores.map((s) => ({
                  value: String(s.id),
                  label: `${s.code} - ${s.name}`,
                }))}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="ID Empleado Almacenista"
                type="number"
                min={1}
                required
                value={String(transferForm.dispatcherEmployeeId)}
                onChange={(val) => setTransferForm({ ...transferForm, dispatcherEmployeeId: Number(val) || 0 })}
              />
              <VortexInput
                label="Almacenista Despachador"
                required
                value={transferForm.dispatcherName}
                onChange={(val) => setTransferForm({ ...transferForm, dispatcherName: val })}
              />
            </div>

            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-2 border">
              <p className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase">Insumos / Refacciones a Transferir</p>
              <VortexInput
                label="ID Producto"
                type="number"
                min={1}
                required
                value={String(transferForm.productId)}
                onChange={(val) => setTransferForm({ ...transferForm, productId: Number(val) || 0 })}
              />
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  placeholder="SKU"
                  required
                  value={transferForm.productCode}
                  onChange={(val) => setTransferForm({ ...transferForm, productCode: val.toUpperCase() })}
                  className="font-mono"
                />
                <VortexInput
                  placeholder={t('Descripción')}
                  required
                  value={transferForm.productName}
                  onChange={(val) => setTransferForm({ ...transferForm, productName: val })}
                />
              </div>
              <div className="grid grid-cols-2 gap-2">
                <VortexInput
                  type="number"
                  placeholder={t('Cantidad')}
                  required
                  value={String(transferForm.quantity)}
                  onChange={(val) => setTransferForm({ ...transferForm, quantity: Number(val) })}
                  className="font-bold"
                />
                <VortexInput
                  type="number"
                  placeholder={t('Costo Valuado')}
                  required
                  value={String(transferForm.unitPrice)}
                  onChange={(val) => setTransferForm({ ...transferForm, unitPrice: Number(val) })}
                  className="font-bold"
                />
              </div>
            </div>

            <VortexTextarea
              label="Motivo del Traspaso"
              rows={2}
              value={transferForm.notes}
              onChange={(val) => setTransferForm({ ...transferForm, notes: val })}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowTransferModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                icon={Send}
              >
                Despachar Traspaso
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showConfirmTransferModal && selectedTransferForConfirm && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowConfirmTransferModal(false)}
          title={t('Confirmar Recepción de Traspaso')}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleConfirmTransferSubmit} className="space-y-3">
            <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs space-y-1">
              <p><strong>{t('Folio:')}</strong> {selectedTransferForConfirm.folio}</p>
              <p><strong>{t('Ruta:')}</strong> {selectedTransferForConfirm.sourceWarehouseCode} &rarr; {selectedTransferForConfirm.targetWarehouseCode}</p>
              <p><strong>Importe Valuado:</strong> ${selectedTransferForConfirm.totalCostMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</p>
            </div>

            <VortexInput
              label="ID Empleado Receptor"
              type="number"
              min={1}
              required
              value={String(confirmReceiverEmployeeId)}
              onChange={(val) => setConfirmReceiverEmployeeId(Number(val) || 0)}
            />

            <VortexInput
              label="Almacenista Receptor en Destino"
              required
              value={confirmReceiverName}
              onChange={(val) => setConfirmReceiverName(val)}
            />

            <VortexTextarea
              label="Notas de Inspección Física"
              rows={2}
              value={confirmNotes}
              onChange={(val) => setConfirmNotes(val)}
            />

            <div className="flex justify-end gap-2 pt-3 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowConfirmTransferModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Confirmar e Ingresar a Stock
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
