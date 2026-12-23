import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CrossBorderOperationsState } from './useCrossBorderOperations';

interface CrossBorderModalsPart1Props {
  operations: CrossBorderOperationsState;
}

export const CrossBorderModalsPart1: React.FC<CrossBorderModalsPart1Props> = ({ operations }) => {
  const { t } = useVortexI18n();
  const {
    showDeclarationModal,
    setShowDeclarationModal,
    declarationForm,
    setDeclarationForm,
    handleCreateDeclaration,
    showTariffModal,
    setShowTariffModal,
    tariffForm,
    setTariffForm,
    handleCreateTariff,
    showInvoiceModal,
    setShowInvoiceModal,
    invoiceForm,
    setInvoiceForm,
    handleCreateInvoice,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={showDeclarationModal}
        onClose={() => setShowDeclarationModal(false)}
        title="Registrar Pedimento Aduanal SAT"
      >
        <form onSubmit={handleCreateDeclaration} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="No. Pedimento (15 Dígitos Canónicos)"
              required
              maxLength={15}
              value={declarationForm.declarationNumber}
              onChange={(val) => setDeclarationForm({ ...declarationForm, declarationNumber: val })}
            />
            <VortexInput
              label="Aduana SAT (ej. 240 Nuevo Laredo)"
              required
              value={declarationForm.customsOfficeCode}
              onChange={(val) => setDeclarationForm({ ...declarationForm, customsOfficeCode: val })}
            />
            <VortexInput
              label="Patente Aduanal (4 Dígitos)"
              required
              maxLength={4}
              value={declarationForm.customsBrokerPatent}
              onChange={(val) => setDeclarationForm({ ...declarationForm, customsBrokerPatent: val })}
            />
            <VortexSelect
              label="Tipo de Operación"
              value={declarationForm.operationType}
              onChange={(val) => setDeclarationForm({ ...declarationForm, operationType: val })}
              options={[
                { value: 'IMPORT', label: 'IMPORT - Importación' },
                { value: 'EXPORT', label: 'EXPORT - Exportación' },
              ]}
            />
            <VortexInput
              label="Régimen Aduanero (A1, IN, etc.)"
              required
              value={declarationForm.customsRegimeCode}
              onChange={(val) => setDeclarationForm({ ...declarationForm, customsRegimeCode: val })}
            />
            <VortexInput
              label="Tipo de Cambio DOF (USD)"
              type="number"
              step="0.0001"
              required
              value={String(declarationForm.exchangeRate)}
              onChange={(val) => setDeclarationForm({ ...declarationForm, exchangeRate: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Valor Total en USD"
              type="number"
              step="0.01"
              required
              value={String(declarationForm.totalUsdValue)}
              onChange={(val) => {
                const usd = parseFloat(val) || 0;
                setDeclarationForm({
                  ...declarationForm,
                  totalUsdValue: usd,
                  totalCustomsValueMxn: Math.round(usd * declarationForm.exchangeRate * 100) / 100,
                });
              }}
            />
            <VortexInput
              label="Valor Aduana en MXN"
              type="number"
              step="0.01"
              required
              value={String(declarationForm.totalCustomsValueMxn)}
              onChange={(val) => setDeclarationForm({ ...declarationForm, totalCustomsValueMxn: parseFloat(val) || 0 })}
            />
          </div>
          <VortexTextarea
            label="Observaciones del Pedimento"
            rows={2}
            value={declarationForm.remarks}
            onChange={(val) => setDeclarationForm({ ...declarationForm, remarks: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowDeclarationModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Validar y Registrar</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showTariffModal}
        onClose={() => setShowTariffModal(false)}
        title="Nueva Fracción Arancelaria TIGIE"
      >
        <form onSubmit={handleCreateTariff} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="Fracción Arancelaria (8 Dígitos TIGIE)"
              required
              maxLength={8}
              value={tariffForm.tariffFractionCode}
              onChange={(val) => setTariffForm({ ...tariffForm, tariffFractionCode: val })}
            />
            <VortexInput
              label="Código NICO (2 Dígitos)"
              maxLength={2}
              value={tariffForm.nicoCode}
              onChange={(val) => setTariffForm({ ...tariffForm, nicoCode: val })}
            />
            <VortexInput
              label="Clave Prod/Serv SAT"
              required
              value={tariffForm.satProductServiceCode}
              onChange={(val) => setTariffForm({ ...tariffForm, satProductServiceCode: val })}
            />
            <VortexInput
              label="Clave Unidad SAT (ej. E48, KGM, C62)"
              required
              value={tariffForm.satUnitCode}
              onChange={(val) => setTariffForm({ ...tariffForm, satUnitCode: val })}
            />
          </div>
          <VortexInput
            label="Descripción Comercial TIGIE"
            required
            value={tariffForm.commercialDescription}
            onChange={(val) => setTariffForm({ ...tariffForm, commercialDescription: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowTariffModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Guardar Fracción</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showInvoiceModal}
        onClose={() => setShowInvoiceModal(false)}
        title={t('Emitir Factura CFDI 4.0 Complemento Comercio Exterior')}
      >
        <form onSubmit={handleCreateInvoice} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="Folio Interno Factura"
              required
              value={invoiceForm.invoiceFolio}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, invoiceFolio: val })}
            />
            <VortexInput
              label="Tax ID / EIN Cliente US"
              required
              value={invoiceForm.customerTaxId}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, customerTaxId: val })}
            />
            <VortexInput
              label={t('Razón Social Cliente')}
              required
              value={invoiceForm.customerName}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, customerName: val })}
            />
            <VortexSelect
              label="Incoterm SAT"
              value={invoiceForm.incotermCode}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, incotermCode: val })}
              options={[
                { value: 'DDP', label: 'DDP - Delivered Duty Paid' },
                { value: 'CIF', label: 'CIF - Cost, Insurance and Freight' },
                { value: 'FOB', label: 'FOB - Free on Board' },
                { value: 'FCA', label: 'FCA - Free Carrier' },
                { value: 'DAP', label: 'DAP - Delivered at Place' },
              ]}
            />
            <VortexInput
              label="Tipo de Cambio Oficial (USD/MXN)"
              type="number"
              step="0.0001"
              required
              value={String(invoiceForm.exchangeRate)}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, exchangeRate: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Total en USD"
              type="number"
              step="0.01"
              required
              value={String(invoiceForm.totalAmountUsd)}
              onChange={(val) => setInvoiceForm({ ...invoiceForm, totalAmountUsd: parseFloat(val) || 0 })}
            />
          </div>
          <div className="pt-1">
            <VortexCheckbox
              label="Cuenta con Certificado de Origen SAT / T-MEC"
              checked={invoiceForm.certificateOfOrigin}
              onChange={(checked) => setInvoiceForm({ ...invoiceForm, certificateOfOrigin: checked })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowInvoiceModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Emitir y Timbrar CFDI</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
