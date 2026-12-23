import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { useWarehousePartsForms } from './useWarehousePartsForms';
import type { useWarehousePartsOperations } from './useWarehousePartsOperations';

interface OperationalModalsProps {
  forms: ReturnType<typeof useWarehousePartsForms>;
  ops: ReturnType<typeof useWarehousePartsOperations>;
}

export const WarehousePartsOperationalModals: React.FC<OperationalModalsProps> = ({
  forms,
  ops,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={forms.isNewMovementModalOpen}
        onClose={() => forms.setIsNewMovementModalOpen(false)}
        title="Registrar Movimiento de Almacén"
        subtitle={t('Entradas, salidas a mantenimiento, devoluciones y traspasos')}
        badgeCode="ALM-REG-MOV"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewMovementModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleRegisterMovement()}>
              
              {t('Registrar Movimiento')}
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleRegisterMovement} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexSelect
            label={t('Tipo de Movimiento')}
            value={forms.newMovementForm.movementType}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, movementType: val })}
            options={[
              { value: 'SALIDA_A_ORDEN_MANTENIMIENTO', label: 'SALIDA A ORDEN DE MANTENIMIENTO' },
              { value: 'ENTRADA_POR_DEVOLUCION', label: 'ENTRADA POR DEVOLUCIÓN' },
              { value: 'ENTRADA_SIN_ORDEN_COMPRA', label: 'ENTRADA SIN ORDEN DE COMPRA' },
              { value: 'SALIDA_POR_AJUSTE', label: 'SALIDA POR AJUSTE' },
            ]}
          />

          <VortexInput
            label="Número de Parte"
            required
            value={forms.newMovementForm.partNumber}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, partNumber: val })}
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Descripción de la Pieza"
              required
              value={forms.newMovementForm.description}
              onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, description: val })}
            />
          </div>

          <VortexInput
            type="number"
            min="1"
            label={t('Cantidad')}
            value={String(forms.newMovementForm.quantity)}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, quantity: Number(val) })}
          />

          <VortexInput
            type="number"
            step="0.01"
            label="Costo Unitario"
            value={String(forms.newMovementForm.unitCost)}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, unitCost: Number(val) })}
          />

          <VortexInput
            label="Folio Referencia (OT / Remisión)"
            value={forms.newMovementForm.referenceFolio}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, referenceFolio: val })}
          />

          <VortexInput
            label="Número de Serie (Opcional)"
            value={forms.newMovementForm.serialNumber || ''}
            onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, serialNumber: val })}
            placeholder="Número de serie físico"
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Persona Receptora / Entrega"
              value={forms.newMovementForm.recipientPerson}
              onChange={(val) => forms.setNewMovementForm({ ...forms.newMovementForm, recipientPerson: val })}
            />
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isNewRecoveryModalOpen}
        onClose={() => forms.setIsNewRecoveryModalOpen(false)}
        title="Registrar Material Recuperado / Core"
        subtitle={t('Ingreso de piezas usadas para reconstrucción o reingreso al inventario')}
        badgeCode="ALM-REG-REC"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewRecoveryModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleRegisterRecovery()}>
              Guardar Recuperación
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleRegisterRecovery} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexInput
            label="Número de Parte Original"
            required
            value={forms.newRecoveryForm.originalPartNumber}
            onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, originalPartNumber: val })}
          />

          <VortexSelect
            label="Condición Técnica"
            value={forms.newRecoveryForm.recoveryCondition}
            onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, recoveryCondition: val })}
            options={[
              { value: 'REMANUFACTURABLE', label: 'REMANUFACTURABLE (CORE)' },
              { value: 'BUENO', label: 'BUENO (USADO FUNCIONAL)' },
              { value: 'REGULAR', label: 'REGULAR' },
              { value: 'DESECHO', label: 'DESECHO (SCRAP)' },
            ]}
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Descripción del Material"
              required
              value={forms.newRecoveryForm.recoveredDescription}
              onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, recoveredDescription: val })}
            />
          </div>

          <VortexInput
            label="Unidad Origen"
            value={forms.newRecoveryForm.originUnitEconomicNumber || ''}
            onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, originUnitEconomicNumber: val })}
            placeholder="Ej. TR-108"
          />

          <VortexInput
            type="number"
            step="0.01"
            label="Valuación Asignada (MXN)"
            value={String(forms.newRecoveryForm.assignedValuationAmount)}
            onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, assignedValuationAmount: Number(val) })}
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Técnico Inspector"
              value={forms.newRecoveryForm.inspectionTechnician || ''}
              onChange={(val) => forms.setNewRecoveryForm({ ...forms.newRecoveryForm, inspectionTechnician: val })}
            />
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isNewTransferModalOpen}
        onClose={() => forms.setIsNewTransferModalOpen(false)}
        title={t('Crear Traspaso Inter-Almacén')}
        subtitle={t('Despacho y transferencia entre almacenes y sucursales')}
        badgeCode="ALM-NVO-TRF"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewTransferModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleCreateTransfer()}>
              Iniciar Traspaso
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleCreateTransfer} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexInput
            label="Almacén Origen"
            value={forms.newTransferForm.sourceWarehouseName}
            onChange={(val) => forms.setNewTransferForm({ ...forms.newTransferForm, sourceWarehouseName: val })}
          />

          <VortexInput
            label={t('Almacén Destino')}
            value={forms.newTransferForm.destinationWarehouseName}
            onChange={(val) => forms.setNewTransferForm({ ...forms.newTransferForm, destinationWarehouseName: val })}
          />

          <div className="md:col-span-2">
            <VortexInput
              label="Transportista o Unidad de Traslado"
              value={forms.newTransferForm.carrierPersonOrUnit}
              onChange={(val) => forms.setNewTransferForm({ ...forms.newTransferForm, carrierPersonOrUnit: val })}
            />
          </div>

          <VortexInput
            type="number"
            label="Total de Piezas"
            value={String(forms.newTransferForm.totalItemsCount)}
            onChange={(val) => forms.setNewTransferForm({ ...forms.newTransferForm, totalItemsCount: Number(val) })}
          />

          <VortexInput
            type="number"
            step="0.01"
            label="Costo Total Estimado"
            value={String(forms.newTransferForm.totalTransferCost)}
            onChange={(val) => forms.setNewTransferForm({ ...forms.newTransferForm, totalTransferCost: Number(val) })}
          />
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isNewConsignmentModalOpen}
        onClose={() => forms.setIsNewConsignmentModalOpen(false)}
        title={t('Crear Conciliación de Refacciones en Consignación')}
        subtitle={t('Cotejo de piezas consumidas en taller contra factura del proveedor')}
        badgeCode="ALM-NVA-CSG"
        footer={
          <div className="flex justify-end gap-2">
            <VortexButton variant="secondary" onClick={() => forms.setIsNewConsignmentModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" onClick={() => ops.handleCreateConsignment()}>
              Guardar Conciliación
            </VortexButton>
          </div>
        }
      >
        <form onSubmit={ops.handleCreateConsignment} className="grid grid-cols-1 md:grid-cols-2 gap-4 text-xs">
          <VortexInput
            label="Proveedor en Consignación"
            value={forms.newConsignmentForm.vendorName}
            onChange={(val) => forms.setNewConsignmentForm({ ...forms.newConsignmentForm, vendorName: val })}
          />

          <VortexInput
            label="Folio Factura Proveedor"
            value={forms.newConsignmentForm.vendorInvoiceFolio || ''}
            onChange={(val) => forms.setNewConsignmentForm({ ...forms.newConsignmentForm, vendorInvoiceFolio: val })}
          />

          <VortexInput
            type="number"
            label="Piezas Consumidas"
            value={String(forms.newConsignmentForm.totalPartsConsumed)}
            onChange={(val) => forms.setNewConsignmentForm({ ...forms.newConsignmentForm, totalPartsConsumed: Number(val) })}
          />

          <VortexInput
            type="number"
            step="0.01"
            label="Importe a Liquidar (MXN)"
            value={String(forms.newConsignmentForm.totalAmountPayable)}
            onChange={(val) => forms.setNewConsignmentForm({ ...forms.newConsignmentForm, totalAmountPayable: Number(val) })}
          />
        </form>
      </VortexModal>
    </>
  );
};
