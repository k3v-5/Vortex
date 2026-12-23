import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  type ProcurementOrderDto,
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

interface NewOrderModalProps {
  isOpen: boolean;
  onClose: () => void;
  forms: ReturnType<typeof useProcurementForms>;
  onSubmit: (e: React.FormEvent) => void;
}

export const NewOrderModal: React.FC<NewOrderModalProps> = ({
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
      title={t('Generar Orden de Compra')}
      maxWidthClass="max-w-2xl"
    >
      <form onSubmit={onSubmit} className="space-y-3 text-sm">
        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="ID Prov."
            type="number"
            min={1}
            value={String(forms.orderVendorId)}
            onChange={(val) => forms.setOrderVendorId(Number(val))}
            required
          />
          <VortexInput
            label={t('Proveedor')}
            value={forms.orderVendorName}
            onChange={(val) => forms.setOrderVendorName(val)}
            required
          />
          <VortexInput
            label={t('RFC Proveedor')}
            value={forms.orderVendorRfc}
            onChange={(val) => forms.setOrderVendorRfc(val)}
            required
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Correo Proveedor"
            type="email"
            value={forms.orderVendorEmail}
            onChange={(val) => forms.setOrderVendorEmail(val)}
          />
          <VortexInput
            label="Teléfono Proveedor"
            value={forms.orderVendorPhone}
            onChange={(val) => forms.setOrderVendorPhone(val)}
          />
        </div>
        <div className="grid grid-cols-3 gap-3">
          <VortexSelect
            label={t('Destino')}
            value={String(forms.orderDestinationType)}
            onChange={(val) => forms.setOrderDestinationType(Number(val) as PurchaseDestinationType)}
            options={[
              { value: String(PurchaseDestinationType.Taller), label: 'Taller Interno' },
              { value: String(PurchaseDestinationType.Almacen), label: 'Stock Almacén' },
              { value: String(PurchaseDestinationType.Unidad), label: 'Unidad Operativa' },
              { value: String(PurchaseDestinationType.Administrativo), label: 'Administrativo' },
            ]}
          />
          <VortexInput
            label="Unidad / Económico"
            value={forms.orderTargetUnit}
            onChange={(val) => forms.setOrderTargetUnit(val)}
          />
          <VortexInput
            label="Centro de Costo"
            value={forms.orderCostCenter}
            onChange={(val) => forms.setOrderCostCenter(val)}
          />
        </div>
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Condición Pago"
            value={forms.orderTerms}
            onChange={(val) => forms.setOrderTerms(val)}
            required
          />
          <VortexInput
            label="Días Entrega Prometida"
            type="number"
            min={1}
            value={String(forms.orderDeliveryDays)}
            onChange={(val) => forms.setOrderDeliveryDays(Number(val))}
            required
          />
        </div>
        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg space-y-2">
          <span className="font-semibold text-xs text-[var(--vtx-textPrimary)] block">Partida de Orden</span>
          <div className="grid grid-cols-2 gap-2">
            <VortexInput
              label={t('Código')}
              value={forms.orderItemCode}
              onChange={(val) => forms.setOrderItemCode(val)}
              required
            />
            <VortexInput
              label={t('Descripción')}
              value={forms.orderItemDesc}
              onChange={(val) => forms.setOrderItemDesc(val)}
              required
            />
          </div>
          <div className="grid grid-cols-4 gap-2">
            <VortexInput
              label={t('Cantidad')}
              type="number"
              min={1}
              value={String(forms.orderItemQty)}
              onChange={(val) => forms.setOrderItemQty(Number(val))}
              required
            />
            <VortexInput
              label={t('Unidad')}
              value={forms.orderItemUnit}
              onChange={(val) => forms.setOrderItemUnit(val)}
              required
            />
            <VortexInput
              label="Precio Unitario"
              type="number"
              min={1}
              value={String(forms.orderItemPrice)}
              onChange={(val) => forms.setOrderItemPrice(Number(val))}
              required
            />
            <VortexInput
              label="ID Almacén"
              type="number"
              min={1}
              value={String(forms.orderItemWarehouseId)}
              onChange={(val) => forms.setOrderItemWarehouseId(Number(val))}
              required
            />
          </div>
        </div>
        <VortexTextarea
          label={t('Observaciones')}
          value={forms.orderObservations}
          onChange={(val) => forms.setOrderObservations(val)}
          rows={2}
        />
        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" size="sm" type="button" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit">
            Generar Orden
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};

interface ApproveOrderModalProps {
  isOpen: boolean;
  onClose: () => void;
  order: ProcurementOrderDto | null;
  forms: ReturnType<typeof useProcurementForms>;
  onSubmit: (e: React.FormEvent) => void;
}

export const ApproveOrderModal: React.FC<ApproveOrderModalProps> = ({
  isOpen,
  onClose,
  order,
  forms,
  onSubmit,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && forms.authorizerUser !== sessionAuthorizer) {
      forms.setAuthorizerUser(sessionAuthorizer);
    }
  }, [sessionAuthorizer, forms.authorizerUser]);

  if (!isOpen || !order) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={forms.isSecondApproval ? 'Segunda Autorización Ejecutiva' : 'Autorización de Orden de Compra'}
      maxWidthClass="max-w-md"
    >
      <form onSubmit={onSubmit} className="space-y-3 text-sm">
        {order.firstApprovedByUser && (
          <div className="p-3 bg-[color:var(--vtx-semanticOkBg)] rounded-lg text-xs text-[color:var(--vtx-semanticOkText)]">
            <span className="font-semibold">Primera Firma Registrada:</span> {order.firstApprovedByUser}
          </div>
        )}

        <VortexInput
          label={t('Usuario Autorizador')}
          readOnly
          disabled
          value={sessionAuthorizer}
          required
        />

        <VortexTextarea
          label="Notas de Aprobación"
          value={forms.approvalNotes}
          onChange={(val) => forms.setApprovalNotes(val)}
          rows={2}
        />

        <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg text-xs text-[var(--vtx-textSecondary)]">
          Al confirmar, se generará el sello digital inmutable Control en base de datos.
        </div>

        <div className="flex justify-end gap-2 pt-3 border-t border-[var(--vtx-borderDefault)]">
          <VortexButton variant="secondary" size="sm" type="button" onClick={onClose}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" type="submit">
            Confirmar Firma
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
