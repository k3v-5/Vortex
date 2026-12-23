import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  AccountsReceivableInvoiceDto,
  CashFlowCollectionForecastDto,
} from '../../types/modular-engine';

interface CollectionsAndAgingInvoiceAndForecastModalsProps {
  tokens: any;
  showNewInvoiceModal: boolean;
  setShowNewInvoiceModal: (show: boolean) => void;
  newInvoiceForm: any;
  setNewInvoiceForm: any;
  onCreateInvoice: () => void;

  showCloseForecastModal: boolean;
  setShowCloseForecastModal: (show: boolean) => void;
  selectedForecast: CashFlowCollectionForecastDto | null;
  closeForecastForm: any;
  setCloseForecastForm: any;
  onCloseForecast: () => void;

  showNewForecastModal: boolean;
  setShowNewForecastModal: (show: boolean) => void;
  newForecastForm: any;
  setNewForecastForm: any;
  invoices: AccountsReceivableInvoiceDto[];
  onCreateForecast: () => void;
}

export const CollectionsAndAgingInvoiceAndForecastModals: React.FC<
  CollectionsAndAgingInvoiceAndForecastModalsProps
> = ({
  tokens,
  showNewInvoiceModal,
  setShowNewInvoiceModal,
  newInvoiceForm,
  setNewInvoiceForm,
  onCreateInvoice,
  showCloseForecastModal,
  setShowCloseForecastModal,
  selectedForecast,
  closeForecastForm,
  setCloseForecastForm,
  onCloseForecast,
  showNewForecastModal,
  setShowNewForecastModal,
  newForecastForm,
  setNewForecastForm,
  invoices,
  onCreateForecast,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {/* Modal: Nueva Factura */}
      {showNewInvoiceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewInvoiceModal(false)}
          title="Nueva Factura por Cobrar"
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-3 text-xs">
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Folio Factura:</label>
              <VortexInput
                size="sm"
                value={newInvoiceForm.invoiceFolio}
                onChange={(val) => setNewInvoiceForm({ ...newInvoiceForm, invoiceFolio: val })}
                placeholder={t('FAC-2026-XXXXX (dejar vacío para auto)')}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>{t('Cliente:')}</label>
                <VortexInput
                  size="sm"
                  value={newInvoiceForm.customerName}
                  onChange={(val) => setNewInvoiceForm({ ...newInvoiceForm, customerName: val })}
                />
              </div>
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Folio POD Asociado:</label>
                <VortexInput
                  size="sm"
                  value={newInvoiceForm.podFolio}
                  onChange={(val) => setNewInvoiceForm({ ...newInvoiceForm, podFolio: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Días de Crédito:</label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newInvoiceForm.creditDaysAllowed)}
                  onChange={(val) => setNewInvoiceForm({ ...newInvoiceForm, creditDaysAllowed: Number(val) })}
                />
              </div>
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Importe Total (MXN):</label>
                <VortexInput
                  type="number"
                  size="sm"
                  value={String(newInvoiceForm.totalAmount)}
                  onChange={(val) => setNewInvoiceForm({ ...newInvoiceForm, totalAmount: Number(val) })}
                />
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowNewInvoiceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onCreateInvoice}
              >
                
                {t('Guardar Factura')}
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Cierre y Sellado de Pronóstico */}
      {showCloseForecastModal && selectedForecast && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCloseForecastModal(false)}
          title={t('Cierre y Sellado de Pronóstico')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3 text-xs">
            <p className="text-xs mb-4" style={{ color: tokens.textMuted }}>
              Corte: <strong className="font-mono" style={{ color: tokens.accentPrimary }}>{selectedForecast.forecastFolio}</strong> &bull; Cumplimiento: {selectedForecast.complianceRatePercentage}%
            </p>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Usuario Auditor:</label>
              <VortexInput
                size="sm"
                value={closeForecastForm.closedByUsername}
                onChange={(val) => setCloseForecastForm({ ...closeForecastForm, closedByUsername: val })}
              />
            </div>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Notas de Auditoría y Certificación:</label>
              <VortexTextarea
                rows={3}
                value={closeForecastForm.closingNotes}
                onChange={(val) => setCloseForecastForm({ ...closeForecastForm, closingNotes: val })}
              />
            </div>
            <div
              className="p-3 rounded-xl text-[11px]"
              style={{
                background: tokens.semanticWarnBg,
                border: `1px solid ${tokens.semanticWarnBorder}`,
                color: tokens.semanticWarnText,
              }}
            >
              El cierre generará un Sello Criptográfico Control inmutable vinculando los importes proyectados y cobrados.
            </div>
            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowCloseForecastModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onCloseForecast}
              >
                Generar Sello & Cerrar
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {/* Modal: Nuevo Corte de Pronóstico */}
      {showNewForecastModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewForecastModal(false)}
          title="Nuevo Corte de Pronóstico de Flujo"
          maxWidthClass="max-w-lg"
        >
          <div className="space-y-3 text-xs">
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Descripción del Periodo:</label>
              <VortexInput
                size="sm"
                value={newForecastForm.periodDescription}
                onChange={(val) => setNewForecastForm({ ...newForecastForm, periodDescription: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-3">
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Fecha de Corte:</label>
                <VortexInput
                  type="date"
                  size="sm"
                  value={newForecastForm.cutoffDateUtc}
                  onChange={(val) => setNewForecastForm({ ...newForecastForm, cutoffDateUtc: val })}
                />
              </div>
              <div>
                <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>Fecha Proyectada Cobro:</label>
                <VortexInput
                  type="date"
                  size="sm"
                  value={newForecastForm.projectedPaymentDateUtc}
                  onChange={(val) => setNewForecastForm({ ...newForecastForm, projectedPaymentDateUtc: val })}
                />
              </div>
            </div>
            <div>
              <label className="font-bold block mb-1" style={{ color: tokens.textPrimary }}>
                Facturas a Incluir ({newForecastForm.selectedInvoiceIds.length} seleccionadas):
              </label>
              <div
                className="max-h-36 overflow-y-auto rounded-lg p-2 space-y-1 mt-1"
                style={{
                  background: tokens.bgSurface,
                  border: `1px solid ${tokens.borderDefault}`,
                }}
              >
                {invoices.filter((i) => i.outstandingBalance > 0).map((inv) => (
                  <div key={inv.id} className="flex items-center gap-2 text-[11px]">
                    <VortexCheckbox
                      checked={newForecastForm.selectedInvoiceIds.includes(inv.id)}
                      onChange={(checked) => {
                        if (checked) {
                          setNewForecastForm({ ...newForecastForm, selectedInvoiceIds: [...newForecastForm.selectedInvoiceIds, inv.id] });
                        } else {
                          setNewForecastForm({ ...newForecastForm, selectedInvoiceIds: newForecastForm.selectedInvoiceIds.filter((id: number) => id !== inv.id) });
                        }
                      }}
                      label={
                        <div className="flex items-center gap-2">
                          <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>{inv.invoiceFolio}</span>
                          <span style={{ color: tokens.textPrimary }}>{inv.customerName}</span>
                          <span className="font-mono font-bold ml-2" style={{ color: tokens.textMuted }}>${inv.outstandingBalance.toLocaleString('es-MX')}</span>
                        </div>
                      }
                    />
                  </div>
                ))}
              </div>
            </div>
            <div className="flex justify-end gap-2 pt-4">
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => setShowNewForecastModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                size="sm"
                onClick={onCreateForecast}
              >
                Generar Pronóstico
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
