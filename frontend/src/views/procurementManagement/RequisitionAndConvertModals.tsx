import React from 'react';
import {
  type PurchaseRequisitionDto,
  PurchaseDestinationType,
} from './types';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type { useProcurementForms } from './useProcurementForms';

interface NewRequisitionModalProps {
  isOpen: boolean;
  onClose: () => void;
  forms: ReturnType<typeof useProcurementForms>;
  onSubmit: (e: React.FormEvent) => void;
}

export const NewRequisitionModal: React.FC<NewRequisitionModalProps> = ({
  isOpen,
  onClose,
  forms,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Nueva Requisición de Material"
      maxWidthClass="max-w-lg"
    >
      <form onSubmit={onSubmit} className="space-y-3 text-sm">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('ID Empleado')}
            type="number"
            min={1}
            value={String(forms.reqEmployeeId)}
            onChange={(val) => forms.setReqEmployeeId(Number(val))}
            required
          />
          <div className="col-span-2">
            <VortexInput
              label={t('Solicitante')}
              value={forms.reqEmployeeName}
              onChange={(val) => forms.setReqEmployeeName(val)}
              required
            />
          </div>
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('Departamento')}
            value={forms.reqDepartment}
            onChange={(val) => forms.setReqDepartment(val)}
            required
          />
          <VortexSelect
            label={t('Destino')}
            value={String(forms.reqDestinationType)}
            onChange={(val) => forms.setReqDestinationType(Number(val) as PurchaseDestinationType)}
            options={[
              { value: String(PurchaseDestinationType.Taller), label: 'Taller Interno' },
              { value: String(PurchaseDestinationType.Almacen), label: 'Stock Almacén' },
              { value: String(PurchaseDestinationType.Unidad), label: 'Unidad Operativa' },
              { value: String(PurchaseDestinationType.Administrativo), label: 'Administrativo' },
            ]}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Centro de Costo"
            value={forms.reqCostCenter}
            onChange={(val) => forms.setReqCostCenter(val)}
          />
          <VortexInput
            label="Unidad Objetivo"
            value={forms.reqTargetUnit}
            onChange={(val) => forms.setReqTargetUnit(val)}
          />
        </div>
        <VortexTextarea
          label={t('Justificación')}
          value={forms.reqJustification}
          onChange={(val) => forms.setReqJustification(val)}
          required
          rows={2}
        />
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-2">
          <div className="font-semibold text-xs text-[var(--vtx-textPrimary)]">Partida Inicial</div>
          <div className="grid grid-cols-2 gap-2">
            <VortexInput
              label={t('Código')}
              value={forms.reqItemCode}
              onChange={(val) => forms.setReqItemCode(val)}
              required
            />
            <VortexInput
              label={t('Descripción')}
              value={forms.reqItemDesc}
              onChange={(val) => forms.setReqItemDesc(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-2">
            <VortexInput
              label={t('Cantidad')}
              type="number"
              min={1}
              value={String(forms.reqItemQty)}
              onChange={(val) => forms.setReqItemQty(Number(val))}
              required
            />
            <VortexInput
              label="Precio Est."
              type="number"
              min={1}
              value={String(forms.reqItemPrice)}
              onChange={(val) => forms.setReqItemPrice(Number(val))}
              required
            />
          </div>
        </div>
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" size="sm" type="button" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit">
            Crear Requisición
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ConvertRequisitionModalProps {
  isOpen: boolean;
  onClose: () => void;
  requisition: PurchaseRequisitionDto | null;
  forms: ReturnType<typeof useProcurementForms>;
  onSubmit: (e: React.FormEvent) => void;
}

export const ConvertRequisitionModal: React.FC<ConvertRequisitionModalProps> = ({
  isOpen,
  onClose,
  requisition,
  forms,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen || !requisition) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={t('Convertir Requisición a Orden de Compra')}
      maxWidthClass="max-w-lg"
    >
      <p className="text-xs text-[var(--vtx-textSecondary)]">
        Se creará la Orden de Compra para <strong>{requisition.folio}</strong> y la requisición pasará a estatus <em>Convertida a Orden</em>.
      </p>
      <form onSubmit={onSubmit} className="space-y-3 text-sm mt-3">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('ID Proveedor')}
            type="number"
            min={1}
            value={String(forms.convertVendorId)}
            onChange={(val) => forms.setConvertVendorId(Number(val))}
            required
          />
          <VortexInput
            label={t('Proveedor')}
            value={forms.convertVendorName}
            onChange={(val) => forms.setConvertVendorName(val)}
            required
          />
          <VortexInput
            label={t('RFC')}
            value={forms.convertVendorRfc}
            onChange={(val) => forms.setConvertVendorRfc(val)}
            required
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Correo"
            type="email"
            value={forms.convertVendorEmail}
            onChange={(val) => forms.setConvertVendorEmail(val)}
          />
          <VortexInput
            label={t('Teléfono')}
            value={forms.convertVendorPhone}
            onChange={(val) => forms.setConvertVendorPhone(val)}
          />
        </div>
        <VortexInput
          label="Condición de Pago"
          value={forms.convertPaymentTerms}
          onChange={(val) => forms.setConvertPaymentTerms(val)}
          required
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" size="sm" type="button" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit">
            Confirmar Conversión
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface FulfillRequisitionModalProps {
  isOpen: boolean;
  onClose: () => void;
  forms: ReturnType<typeof useProcurementForms>;
  onSubmit: (e: React.FormEvent) => void;
}

export const FulfillRequisitionModal: React.FC<FulfillRequisitionModalProps> = ({
  isOpen,
  onClose,
  forms,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  if (!isOpen) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title="Registrar Surtido de Almacén"
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3 text-sm">
        <VortexInput
          label="Cantidad a Surtir"
          type="number"
          min={1}
          value={String(forms.fulfillQty)}
          onChange={(val) => forms.setFulfillQty(Number(val))}
          required
        />
        <VortexInput
          label="Almacenista Despachador"
          value={forms.warehouseUser}
          onChange={(val) => forms.setWarehouseUser(val)}
          required
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" size="sm" type="button" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit">
            Confirmar Entrega
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
