import React from 'react';
import { SetClientBillingRequirementRequest } from '../../types/modular-engine';
import {
  useVortexTheme,
  VortexModal,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';

interface CommercialPortalBillingModalProps {
  showBillingModal: boolean;
  onCloseBillingModal: () => void;
  billingForm: SetClientBillingRequirementRequest;
  setBillingForm: (form: SetClientBillingRequirementRequest) => void;
  onSaveBilling: (e?: React.FormEvent) => void;
}

export const CommercialPortalBillingModal: React.FC<CommercialPortalBillingModalProps> = ({
  showBillingModal,
  onCloseBillingModal,
  billingForm,
  setBillingForm,
  onSaveBilling,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  if (!showBillingModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onCloseBillingModal}
      title="Parámetros de Timbrado Fiscal SAT CFDI 4.0"
    >
      <div className="space-y-4 text-xs">
        <div className="space-y-3">
          <VortexCheckbox
            checked={billingForm.requiresPurchaseOrderRef}
            onChange={checked => setBillingForm({ ...billingForm, requiresPurchaseOrderRef: checked })}
            label="Requiere Número de Orden de Compra (OC) obligatoria para timbrar"
          />

          <VortexCheckbox
            checked={billingForm.requiresDeliveryProofPod}
            onChange={checked => setBillingForm({ ...billingForm, requiresDeliveryProofPod: checked })}
            label="Bloquear timbrado si no existe acuse de entrega e-POD firmado"
          />

          <VortexCheckbox
            checked={billingForm.requiresXmlAddenda}
            onChange={checked => setBillingForm({ ...billingForm, requiresXmlAddenda: checked })}
            label="Requiere Addenda XML comercial (Liverpool, Walmart, Soriana, etc.)"
          />
        </div>

        {billingForm.requiresXmlAddenda && (
          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Identificador de Addenda *
            </label>
            <VortexInput
              size="sm"
              placeholder="ADDENDA-LIVERPOOL-V3"
              value={billingForm.addendaIdentifier || ''}
              onChange={val => setBillingForm({ ...billingForm, addendaIdentifier: val })}
            />
          </div>
        )}

        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Uso CFDI Default
            </label>
            <VortexInput
              size="sm"
              value={billingForm.defaultCfdiUsageCode}
              onChange={val => setBillingForm({ ...billingForm, defaultCfdiUsageCode: val })}
            />
          </div>

          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Método Pago
            </label>
            <VortexInput
              size="sm"
              value={billingForm.defaultPaymentMethodCode}
              onChange={val => setBillingForm({ ...billingForm, defaultPaymentMethodCode: val })}
            />
          </div>

          <div>
            <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
              Forma Pago
            </label>
            <VortexInput
              size="sm"
              value={billingForm.defaultPaymentTypeCode}
              onChange={val => setBillingForm({ ...billingForm, defaultPaymentTypeCode: val })}
            />
          </div>
        </div>

        <div>
          <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
            Correos de Notificación de Facturas
          </label>
          <VortexInput
            size="sm"
            placeholder="facturacion@cliente.com;cxp@cliente.com"
            value={billingForm.notificationEmails}
            onChange={val => setBillingForm({ ...billingForm, notificationEmails: val })}
          />
        </div>

        <div>
          <label className="block font-semibold uppercase mb-1" style={{ color: tokens.textPrimary }}>
            Instrucciones Especiales de Facturación
          </label>
          <VortexTextarea
            rows={2}
            placeholder={t('Describa notas que deben incluirse en observaciones del CFDI...')}
            value={billingForm.specificBillingInstructions || ''}
            onChange={val => setBillingForm({ ...billingForm, specificBillingInstructions: val })}
          />
        </div>

        <div className="flex justify-end gap-2 pt-4" style={{ borderTop: `1px solid ${tokens.borderDefault}` }}>
          <VortexButton variant="secondary" onClick={onCloseBillingModal}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" onClick={onSaveBilling}>
            Guardar Requisitos
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
