import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { PlusCircle } from 'lucide-react';
import type { useBillingAndSatPaymentOperations } from './useBillingAndSatPaymentOperations';
import { computeVatAmount, computeFreightRetentionAmount } from '../../utils/fiscalTaxRates';

interface BillingSatNoteConceptModalsProps {
  ops: ReturnType<typeof useBillingAndSatPaymentOperations>;
}

export const BillingSatNoteConceptModals: React.FC<BillingSatNoteConceptModalsProps> = ({ ops }) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* 1. Modal Nota de Crédito / Cargo */}
      <VortexModal
        title={t('Crear Nota de Crédito / Cargo CFDI 4.0')}
        isOpen={ops.showNoteModal}
        onClose={() => ops.setShowNewNoteModal(false)}
      >
        <form onSubmit={ops.handleCreateNote} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexSelect
              label="Tipo de Nota"
              value={ops.noteForm.noteType}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, noteType: val })}
              options={[
                { value: 'NotaCredito', label: 'Nota de Crédito (Tipo E)' },
                { value: 'NotaCargo', label: 'Nota de Cargo (Tipo I / D)' },
              ]}
            />
            <VortexSelect
              label="Tipo Relación SAT"
              value={ops.noteForm.cfdiRelationType}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, cfdiRelationType: val })}
              options={[
                { value: '01', label: '01 - Nota de crédito de documentos relacionados' },
                { value: '02', label: '02 - Nota de débito de documentos relacionados' },
                { value: '03', label: '03 - Devolución de mercancía sobre facturas previas' },
                { value: '04', label: '04 - Sustitución de los CFDI previos' },
              ]}
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('RFC Cliente')}
              required
              value={ops.noteForm.customerRfc}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, customerRfc: val.toUpperCase() })}
              placeholder="XAXX010101000"
              className="font-mono"
            />
            <VortexInput
              label={t('Razón Social Cliente')}
              required
              value={ops.noteForm.customerBusinessName}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, customerBusinessName: val })}
              placeholder="Distribuidora Logística del Norte SA"
            />
          </div>

          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="UUID Factura Relacionada"
              required
              value={ops.noteForm.relatedInvoiceUuid}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, relatedInvoiceUuid: val })}
              placeholder="4F5E8A90-1234-5678-ABCD-0123456789EF"
              className="font-mono"
            />
            <VortexInput
              label="Folio Factura Relacionada"
              required
              value={ops.noteForm.relatedInvoiceFolio}
              onChange={(val) => ops.setNoteForm({ ...ops.noteForm, relatedInvoiceFolio: val })}
              placeholder="FAC-2026-0045"
            />
          </div>

          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label={t('Subtotal ($)')}
              type="number"
              step="0.01"
              required
              value={ops.noteForm.subtotal || ''}
              onChange={(val) => {
                const sub = parseFloat(val) || 0;
                const vat = computeVatAmount(sub);
                const ret = computeFreightRetentionAmount(sub);
                ops.setNoteForm({
                  ...ops.noteForm,
                  subtotal: sub,
                  taxVatAmount: vat,
                  taxRetentionAmount: ret,
                  totalAmount: sub + vat - ret,
                });
              }}
            />
            <VortexInput
              label="IVA 16% ($)"
              type="number"
              step="0.01"
              value={ops.noteForm.taxVatAmount || ''}
              readOnly
              disabled
            />
            <VortexInput
              label={t('Total ($)')}
              type="number"
              step="0.01"
              value={ops.noteForm.totalAmount || ''}
              readOnly
              disabled
              className="font-bold"
            />
          </div>

          <VortexTextarea
            label={t('Motivo / Justificación')}
            required
            rows={2}
            value={ops.noteForm.conceptReason}
            onChange={(val) => ops.setNoteForm({ ...ops.noteForm, conceptReason: val })}
            placeholder={t('Descuento comercial por pronto pago acordado en adenda de flete...')}
          />

          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowNewNoteModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary" size="sm" icon={PlusCircle}>
              Crear Nota
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 2. Modal Concepto SAT */}
      <VortexModal
        title={t('Alta de Concepto de Facturación SAT')}
        isOpen={ops.showConceptModal}
        onClose={() => ops.setShowConceptModal(false)}
      >
        <form onSubmit={ops.handleCreateConcept} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Clave Concepto"
              required
              value={ops.conceptForm.conceptCode}
              onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, conceptCode: val.toUpperCase() })}
              placeholder="FLETE-LOCAL"
              className="font-mono"
            />
            <VortexInput
              label="Grupo / Familia"
              value={ops.conceptForm.conceptGroupName}
              onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, conceptGroupName: val })}
              placeholder="Fletes"
            />
          </div>
          <VortexInput
            label="Descripción del Concepto"
            required
            value={ops.conceptForm.conceptName}
            onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, conceptName: val })}
            placeholder="Servicio de Autotransporte Federal de Carga Regular"
          />
          <div className="grid grid-cols-3 gap-3">
            <VortexInput
              label="Clave ProdServ SAT"
              required
              maxLength={8}
              value={ops.conceptForm.satProductServiceCode}
              onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, satProductServiceCode: val })}
              placeholder="78101802"
              className="font-mono"
            />
            <VortexInput
              label={t('Unidad SAT')}
              required
              maxLength={10}
              value={ops.conceptForm.satUnitCode}
              onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, satUnitCode: val.toUpperCase() })}
              placeholder="E48"
              className="font-mono"
            />
            <VortexInput
              label="Precio Base ($)"
              type="number"
              step="0.01"
              value={ops.conceptForm.defaultUnitPrice || ''}
              onChange={(val) => ops.setConceptForm({ ...ops.conceptForm, defaultUnitPrice: parseFloat(val) || 0 })}
              placeholder="0.00"
            />
          </div>
          <div className="pt-1">
            <VortexCheckbox
              label="Permite Facturación en Efectivo / Contado"
              checked={ops.conceptForm.isCashBillable}
              onChange={(checked) => ops.setConceptForm({ ...ops.conceptForm, isCashBillable: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowConceptModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary" size="sm" icon={PlusCircle}>
              Guardar Concepto
            </VortexButton>
          </div>
        </form>
      </VortexModal>

      {/* 3. Modal Término de Pago SAT */}
      <VortexModal
        title={t('Alta de Forma / Método de Pago SAT')}
        isOpen={ops.showPaymentTermModal}
        onClose={() => ops.setShowPaymentTermModal(false)}
      >
        <form onSubmit={ops.handleCreatePaymentTerm} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Clave SAT')}
              required
              value={ops.paymentTermForm.code}
              onChange={(val) => ops.setPaymentTermForm({ ...ops.paymentTermForm, code: val.toUpperCase() })}
              placeholder="03"
              className="font-mono"
            />
            <VortexSelect
              label={t('Clasificación')}
              value={ops.paymentTermForm.termType}
              onChange={(val) => ops.setPaymentTermForm({ ...ops.paymentTermForm, termType: val })}
              options={[
                { value: 'FormaPago', label: 'Forma de Pago (SAT Forma de Pago)' },
                { value: 'MetodoPago', label: 'Método de Pago (PUE / PPD)' },
                { value: 'ModalidadPago', label: 'Modalidad Comercial' },
                { value: 'TipoPago', label: 'Tipo de Pago Financiero' },
              ]}
            />
          </div>
          <VortexInput
            label={t('Descripción')}
            required
            value={ops.paymentTermForm.description}
            onChange={(val) => ops.setPaymentTermForm({ ...ops.paymentTermForm, description: val })}
            placeholder="Transferencia electrónica de fondos"
          />
          <div className="grid grid-cols-2 gap-4 pt-1">
            <VortexCheckbox
              label="Medio Electrónico"
              checked={ops.paymentTermForm.isElectronic}
              onChange={(checked) => ops.setPaymentTermForm({ ...ops.paymentTermForm, isElectronic: checked })}
            />
            <VortexCheckbox
              label="Exige Comprobante Bancario"
              checked={ops.paymentTermForm.requiresVoucher}
              onChange={(checked) => ops.setPaymentTermForm({ ...ops.paymentTermForm, requiresVoucher: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" size="sm" onClick={() => ops.setShowPaymentTermModal(false)}>
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton type="submit" variant="primary" size="sm" icon={PlusCircle}>
              Guardar Término
            </VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
