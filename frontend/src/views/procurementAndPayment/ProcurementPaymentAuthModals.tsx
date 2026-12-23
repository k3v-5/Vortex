import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type { useProcurementPaymentForms } from './useProcurementPaymentForms';

interface ProcurementPaymentAuthModalsProps {
  forms: ReturnType<typeof useProcurementPaymentForms>;
  handleCreateAuth: (e: React.FormEvent) => Promise<void>;
  handleDecideAuth: (e: React.FormEvent) => Promise<void>;
  handleCreateLineItem: (e: React.FormEvent) => Promise<void>;
}

export const ProcurementPaymentAuthModals: React.FC<ProcurementPaymentAuthModalsProps> = ({
  forms,
  handleCreateAuth,
  handleDecideAuth,
  handleCreateLineItem,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && forms.decideAuthorizer !== sessionAuthorizer) {
      forms.setDecideAuthorizer(sessionAuthorizer);
    }
  }, [sessionAuthorizer, forms.decideAuthorizer]);

  return (
    <>
      <VortexModal
        isOpen={forms.isAuthModalOpen}
        onClose={() => forms.setIsAuthModalOpen(false)}
        title="Registrar Autorización de Orden de Compra"
      >
        <form onSubmit={handleCreateAuth} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="ID Orden de Compra"
              type="number"
              value={forms.authPoId}
              onChange={(val) => forms.setAuthPoId(Number(val))}
              required
            />
            <VortexInput
              label="Folio OC"
              value={forms.authPoFolio}
              onChange={(val) => forms.setAuthPoFolio(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('ID Proveedor')}
              type="number"
              value={forms.authSupplierId}
              onChange={(val) => forms.setAuthSupplierId(Number(val))}
              required
            />
            <VortexInput
              label="Nombre Proveedor"
              value={forms.authSupplierName}
              onChange={(val) => forms.setAuthSupplierName(val)}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Monto Total MXN"
              type="number"
              step="0.01"
              value={forms.authTotalAmount}
              onChange={(val) => forms.setAuthTotalAmount(Number(val))}
              required
            />
            <VortexInput
              label="Base Operativa"
              value={forms.authBaseCode}
              onChange={(val) => forms.setAuthBaseCode(val)}
              required
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsAuthModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              Guardar Autorización
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isDecideModalOpen}
        onClose={() => forms.setIsDecideModalOpen(false)}
        title={forms.decideIsApproved ? 'Aprobar Orden de Compra' : 'Rechazar Orden de Compra'}
      >
        <form onSubmit={handleDecideAuth} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textSecondary)]">
            {forms.decideIsApproved
              ? `¿Está seguro de autorizar la orden ${forms.selectedAuth?.purchaseOrderFolio} por $${forms.selectedAuth?.totalAmountMxn.toLocaleString('es-MX')}?`
              : `Indique la causa de rechazo de la orden ${forms.selectedAuth?.purchaseOrderFolio}:`}
          </p>
          <VortexInput
            label="Autorizador"
            readOnly
            disabled
            value={sessionAuthorizer}
            required
          />
          {!forms.decideIsApproved && (
            <VortexTextarea
              label="Motivo de Rechazo"
              value={forms.decideReason}
              onChange={(val) => forms.setDecideReason(val)}
              rows={3}
              required
            />
          )}
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsDecideModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant={forms.decideIsApproved ? 'primary' : 'danger'}
              type="submit"
            >
              Confirmar Dictamen
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={forms.isLineItemModalOpen}
        onClose={() => forms.setIsLineItemModalOpen(false)}
        title={t('Agregar Partida a Orden de Compra')}
      >
        <form onSubmit={handleCreateLineItem} className="space-y-4">
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="ID OC"
              type="number"
              value={forms.itemPoId}
              onChange={(val) => forms.setItemPoId(Number(val))}
              required
            />
            <VortexInput
              label="Folio OC"
              value={forms.itemPoFolio}
              onChange={(val) => forms.setItemPoFolio(val)}
              required
            />
            <VortexInput
              label="# Partida"
              type="number"
              value={forms.itemNumber}
              onChange={(val) => forms.setItemNumber(Number(val))}
              required
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Producto/Refacción"
              value={forms.itemCode}
              onChange={(val) => forms.setItemCode(val)}
              required
            />
            <VortexInput
              label={t('Categoría')}
              value={forms.itemCategory}
              onChange={(val) => forms.setItemCategory(val)}
              required
            />
          </div>
          <VortexInput
            label={t('Descripción')}
            value={forms.itemDesc}
            onChange={(val) => forms.setItemDesc(val)}
            required
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Cantidad')}
              type="number"
              value={forms.itemQty}
              onChange={(val) => forms.setItemQty(Number(val))}
              required
            />
            <VortexInput
              label="Precio Unitario"
              type="number"
              step="0.01"
              value={forms.itemPrice}
              onChange={(val) => forms.setItemPrice(Number(val))}
              required
            />
            <VortexInput
              label="Unidad Medida"
              value={forms.itemUom}
              onChange={(val) => forms.setItemUom(val)}
              required
            />
          </div>
          <VortexInput
            label="Tasa IVA (%)"
            type="number"
            value={forms.itemVatRate}
            onChange={(val) => forms.setItemVatRate(Number(val))}
            required
          />
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton
              variant="secondary"
              type="button"
              onClick={() => forms.setIsLineItemModalOpen(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton variant="primary" type="submit">
              
              {t('Agregar Partida')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
