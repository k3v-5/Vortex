import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle, Ban, Link } from 'lucide-react';
import type { useBillingAndSatPaymentOperations } from './useBillingAndSatPaymentOperations';

interface BillingSatPolicyCancelModalsProps {
  ops: ReturnType<typeof useBillingAndSatPaymentOperations>;
}

export const BillingSatPolicyCancelModals: React.FC<BillingSatPolicyCancelModalsProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* 4. Modal Parámetros de Timbrado de Cliente */}
      <VortexModal
        title="Parámetros de Timbrado de Cliente"
        isOpen={ops.showClientPolicyModal}
        onClose={() => ops.setShowClientPolicyModal(false)}
      >
        <form onSubmit={ops.handleCreateClientPolicy} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('RFC Cliente')}
              required
              value={ops.clientPolicyForm.customerRfc}
              onChange={(val) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, customerRfc: val.toUpperCase() })}
              placeholder="CTE980101XYZ"
              className="font-mono"
            />
            <VortexInput
              label={t('Razón Social')}
              required
              value={ops.clientPolicyForm.customerName}
              onChange={(val) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, customerName: val })}
              placeholder="Logística Industrial del Bajío"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Frecuencia de Corte"
              value={ops.clientPolicyForm.billingFrequency}
              onChange={(val) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, billingFrequency: val })}
              options={[
                { value: 'PorViaje', label: 'Por Viaje (Inmediato)' },
                { value: 'Semanal', label: 'Semanal (Corte Viernes)' },
                { value: 'Quincenal', label: 'Quincenal (Días 15 y 30)' },
                { value: 'Mensual', label: 'Mensual (Cierre de Mes)' },
              ]}
            />
            <VortexInput
              label="Plazo de Crédito (Días)"
              type="number"
              value={ops.clientPolicyForm.paymentTermsDays || ''}
              onChange={(val) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, paymentTermsDays: parseInt(val) || 30 })}
              placeholder="30"
            />
          </div>
          <div className="space-y-2 pt-1">
            <VortexCheckbox
              label="Gating Mandatorio: Bloquear salida de unidad si no cuenta con CFDI timbrado"
              checked={ops.clientPolicyForm.enforceStampBeforeDispatch}
              onChange={(checked) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, enforceStampBeforeDispatch: checked })}
            />
            <VortexCheckbox
              label="Exige Complemento Carta Porte 3.1 XML adjunto para ingreso a planta"
              checked={ops.clientPolicyForm.enforceCartaPorteXml}
              onChange={(checked) => ops.setClientPolicyForm({ ...ops.clientPolicyForm, enforceCartaPorteXml: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowClientPolicyModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary" size="sm" icon={PlusCircle}>
              Guardar Parámetros
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 5. Modal Cancelación Fiscal SAT */}
      <VortexModal
        title="Solicitud de Cancelación Fiscal ante el SAT"
        isOpen={ops.showCancellationModal}
        onClose={() => ops.setShowCancellationModal(false)}
      >
        <form onSubmit={ops.handleCreateCancellation} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="UUID del Comprobante"
              required
              value={ops.cancellationForm.documentUuid}
              onChange={(val) => ops.setCancellationForm({ ...ops.cancellationForm, documentUuid: val })}
              placeholder="4F5E8A90-1234-5678-ABCD-0123456789EF"
              className="font-mono"
            />
            <VortexInput
              label={t('Folio Interno')}
              required
              value={ops.cancellationForm.documentFolio}
              onChange={(val) => ops.setCancellationForm({ ...ops.cancellationForm, documentFolio: val })}
              placeholder="FAC-2026-0045"
            />
          </div>

          <VortexSelect
            label={t('Motivo de Cancelación SAT')}
            value={ops.cancellationForm.cancellationReasonSatCode}
            onChange={(val) => ops.setCancellationForm({ ...ops.cancellationForm, cancellationReasonSatCode: val })}
            options={[
              { value: '01', label: '01 - Comprobante emitido con errores con relación (Exige UUID sustitución)' },
              { value: '02', label: '02 - Comprobante emitido con errores sin relación' },
              { value: '03', label: '03 - No se llevó a cabo la operación' },
              { value: '04', label: '04 - Operación nominativa relacionada en una factura global' },
            ]}
          />

          {ops.cancellationForm.cancellationReasonSatCode === '01' && (
            <VortexInput
              label="UUID Sustitución (Obligatorio)"
              required
              value={ops.cancellationForm.replacementUuid || ''}
              onChange={(val) => ops.setCancellationForm({ ...ops.cancellationForm, replacementUuid: val })}
              placeholder="UUID de la nueva factura que sustituye a la cancelada"
              className="font-mono"
            />
          )}

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowCancellationModal(false)}>
              
              {t('Descartar')}
            </VortexButton>
            <VortexButton type="submit" variant="danger" size="sm" icon={Ban}>
              
              {t('Confirmar Cancelación')}
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 6. Modal Complemento / Contrarrecibo */}
      <VortexModal
        title={t('Asociar Complemento de Pago / Contrarrecibo')}
        isOpen={ops.showComplementModal}
        onClose={() => ops.setShowComplementModal(false)}
      >
        <form onSubmit={ops.handleCreateComplement} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Folio Factura')}
              required
              value={ops.complementForm.invoiceFolio}
              onChange={(val) => ops.setComplementForm({ ...ops.complementForm, invoiceFolio: val })}
              placeholder="FAC-2026-0045"
            />
            <VortexInput
              label="UUID Factura"
              required
              value={ops.complementForm.invoiceUuid}
              onChange={(val) => ops.setComplementForm({ ...ops.complementForm, invoiceUuid: val })}
              placeholder="4F5E8A90-1234-5678-ABCD-0123456789EF"
              className="font-mono"
            />
          </div>
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Tipo de Complemento"
              value={ops.complementForm.complementType}
              onChange={(val) => ops.setComplementForm({ ...ops.complementForm, complementType: val })}
              options={[
                { value: 'RecepcionPagosREP', label: 'Recepción de Pagos (REP 2.0)' },
                { value: 'CartaPorte31', label: 'Carta Porte 3.1 Traslado / Ingreso' },
                { value: 'ComercioExterior', label: 'Comercio Exterior' },
              ]}
            />
            <VortexInput
              label="Folio Contrarrecibo"
              value={ops.complementForm.relatedContraReceiptFolio || ''}
              onChange={(val) => ops.setComplementForm({ ...ops.complementForm, relatedContraReceiptFolio: val })}
              placeholder="CR-2026-0099"
            />
          </div>
          <VortexInput
            label="Monto Aplicado ($)"
            type="number"
            step="0.01"
            required
            value={ops.complementForm.amountApplied || ''}
            onChange={(val) => ops.setComplementForm({ ...ops.complementForm, amountApplied: parseFloat(val) || 0 })}
            placeholder="0.00"
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowComplementModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary" size="sm" icon={Link}>
              Vincular Complemento
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
