import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  CreatePhysicalInventoryAuditRequest,
  RecordPhysicalCountItemRequest,
  CreateStockTransferRequest,
  WarehouseStockTransferDto,
} from '../../types/modular-engine';

interface AdvancedInventoryAuditAndTransferModalsProps {
  isSubmitting: boolean;
  // Audit Modal
  isAuditModalOpen: boolean;
  setIsAuditModalOpen: (open: boolean) => void;
  auditForm: CreatePhysicalInventoryAuditRequest;
  setAuditForm: React.Dispatch<React.SetStateAction<CreatePhysicalInventoryAuditRequest>>;
  handleCreateAudit: (e: React.FormEvent) => Promise<void>;
  // Count Modal
  isCountModalOpen: boolean;
  setIsCountModalOpen: (open: boolean) => void;
  countForm: RecordPhysicalCountItemRequest;
  setCountForm: React.Dispatch<React.SetStateAction<RecordPhysicalCountItemRequest>>;
  handleRecordCount: (e: React.FormEvent) => Promise<void>;
  // Transfer Modal
  isTransferModalOpen: boolean;
  setIsTransferModalOpen: (open: boolean) => void;
  transferForm: CreateStockTransferRequest;
  setTransferForm: React.Dispatch<React.SetStateAction<CreateStockTransferRequest>>;
  handleCreateTransfer: (e: React.FormEvent) => Promise<void>;
  // Receive Modal
  isReceiveModalOpen: boolean;
  setIsReceiveModalOpen: (open: boolean) => void;
  selectedTransferToReceive: WarehouseStockTransferDto | null;
  receiveQuantity: number;
  setReceiveQuantity: (qty: number) => void;
  handleReceiveTransfer: (e: React.FormEvent) => Promise<void>;
}

export const AdvancedInventoryAuditAndTransferModals: React.FC<
  AdvancedInventoryAuditAndTransferModalsProps
> = ({
  isSubmitting,
  isAuditModalOpen,
  setIsAuditModalOpen,
  auditForm,
  setAuditForm,
  handleCreateAudit,
  isCountModalOpen,
  setIsCountModalOpen,
  countForm,
  setCountForm,
  handleRecordCount,
  isTransferModalOpen,
  setIsTransferModalOpen,
  transferForm,
  setTransferForm,
  handleCreateTransfer,
  isReceiveModalOpen,
  setIsReceiveModalOpen,
  selectedTransferToReceive,
  receiveQuantity,
  setReceiveQuantity,
  handleReceiveTransfer,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={isAuditModalOpen}
        onClose={() => setIsAuditModalOpen(false)}
        title={t('Generar Sesión de Inventario Físico')}
      >
        <form onSubmit={handleCreateAudit} className="space-y-4">
          <VortexValidatedInput
            label="Nombre de Almacén"
            ruleType="REQUIRED"
            value={auditForm.warehouseName}
            onChange={(val) => setAuditForm({ ...auditForm, warehouseName: String(val) })}
          />
          <div>
            <label className="block text-xs font-semibold text-[var(--vtx-textSecondary)] mb-1">
              Tipo de Auditoría
            </label>
            <VortexSelect
              size="sm"
              value={auditForm.auditType}
              onChange={(val) => setAuditForm({ ...auditForm, auditType: val })}
              className="w-full"
            >
              <option value="TOTAL_WALL_TO_WALL">TOTAL_WALL_TO_WALL (Inventario Físico Anual Total)</option>
              <option value="CYCLIC_ABC">CYCLIC_ABC (Conteo Cíclico Rotativo)</option>
              <option value="SPOT_CHECK">SPOT_CHECK (Muestreo Aleatorio Crítico)</option>
            </VortexSelect>
          </div>
          <VortexValidatedInput
            label={t('Auditor Responsable')}
            value={auditForm.leadAuditorName || ''}
            onChange={(val) => setAuditForm({ ...auditForm, leadAuditorName: String(val) })}
          />
          <VortexValidatedInput
            label="Observaciones / Motivo"
            value={auditForm.remarks || ''}
            onChange={(val) => setAuditForm({ ...auditForm, remarks: String(val) })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsAuditModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting}>
              Generar y Congelar Existencias
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isCountModalOpen}
        onClose={() => setIsCountModalOpen(false)}
        title={t('Captura de Conteo Físico (Marbete)')}
      >
        <form onSubmit={handleRecordCount} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Código Refacción"
              ruleType="REQUIRED"
              value={countForm.productCode}
              onChange={(val) => setCountForm({ ...countForm, productCode: String(val) })}
            />
            <VortexValidatedInput
              label="Ubicación / Anaquel"
              value={countForm.locationAisleShelf}
              onChange={(val) => setCountForm({ ...countForm, locationAisleShelf: String(val) })}
            />
          </div>
          <VortexValidatedInput
            label="Descripción del Producto"
            ruleType="REQUIRED"
            value={countForm.productName}
            onChange={(val) => setCountForm({ ...countForm, productName: String(val) })}
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexValidatedInput
              label="Existencia Teórica"
              ruleType="DECIMAL"
              value={String(countForm.theoreticalQuantity)}
              onChange={(val) => setCountForm({ ...countForm, theoreticalQuantity: Number(val) || 0 })}
            />
            <VortexValidatedInput
              label="Conteo Físico Real"
              ruleType="DECIMAL"
              value={String(countForm.physicalCountQuantity)}
              onChange={(val) => setCountForm({ ...countForm, physicalCountQuantity: Number(val) || 0 })}
            />
            <VortexValidatedInput
              label="Costo Unitario (MXN)"
              ruleType="DECIMAL"
              value={String(countForm.unitCost)}
              onChange={(val) => setCountForm({ ...countForm, unitCost: Number(val) || 0 })}
            />
          </div>
          <VortexValidatedInput
            label="Motivo Discrepancia / Comentarios"
            value={countForm.discrepancyReason || ''}
            onChange={(val) => setCountForm({ ...countForm, discrepancyReason: String(val) })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsCountModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting}>
              Guardar Conteo
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isTransferModalOpen}
        onClose={() => setIsTransferModalOpen(false)}
        title="Registrar Traspaso Inter-Almacén"
      >
        <form onSubmit={handleCreateTransfer} className="space-y-4">
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Almacén Origen"
              ruleType="REQUIRED"
              value={transferForm.originWarehouseName}
              onChange={(val) => setTransferForm({ ...transferForm, originWarehouseName: String(val) })}
            />
            <VortexValidatedInput
              label={t('Almacén Destino')}
              ruleType="REQUIRED"
              value={transferForm.destinationWarehouseName}
              onChange={(val) => setTransferForm({ ...transferForm, destinationWarehouseName: String(val) })}
            />
          </div>
          <div className="grid grid-cols-2 gap-3">
            <VortexValidatedInput
              label="Transportista / Operador"
              ruleType="REQUIRED"
              value={transferForm.carrierName}
              onChange={(val) => setTransferForm({ ...transferForm, carrierName: String(val) })}
            />
            <VortexValidatedInput
              label="Sello de Seguridad"
              value={transferForm.securitySealNumber || ''}
              onChange={(val) => setTransferForm({ ...transferForm, securitySealNumber: String(val) })}
            />
          </div>
          <VortexValidatedInput
            label="Motivo del Traspaso"
            value={transferForm.transferReasonNotes || ''}
            onChange={(val) => setTransferForm({ ...transferForm, transferReasonNotes: String(val) })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsTransferModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting}>
              Crear y Enviar Traspaso
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isReceiveModalOpen}
        onClose={() => setIsReceiveModalOpen(false)}
        title={`Confirmar Recepción: ${selectedTransferToReceive?.transferFolio}`}
      >
        <form onSubmit={handleReceiveTransfer} className="space-y-4">
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded text-xs space-y-1">
            <div><strong>{t('Origen:')}</strong> {selectedTransferToReceive?.originWarehouseName}</div>
            <div><strong>{t('Destino:')}</strong> {selectedTransferToReceive?.destinationWarehouseName}</div>
            <div><strong>Sello de Seguridad:</strong> {selectedTransferToReceive?.securitySealNumber || 'N/A'}</div>
            <div><strong>Total Enviado:</strong> {selectedTransferToReceive?.totalItemsCount} pzas</div>
          </div>
          <VortexValidatedInput
            label="Piezas Recibidas Conformes"
            ruleType="DECIMAL"
            value={String(receiveQuantity)}
            onChange={(val) => setReceiveQuantity(Number(val) || 0)}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" type="button" onClick={() => setIsReceiveModalOpen(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit" loading={isSubmitting}>
              Confirmar Ingreso a Almacén
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
