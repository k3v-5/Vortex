import React from 'react';
import {
  VortexButton,
  VortexModal,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import type { VortexThemeTokens } from '../../components/vortex';
import type { VendorAccountsPayableState } from './useVendorAccountsPayableState';
import type { VendorAccountsPayableOperations } from './useVendorAccountsPayableOperations';

interface VendorAccountsPayableActionModalsProps {
  state: VendorAccountsPayableState;
  operations: VendorAccountsPayableOperations;
  tokens: VortexThemeTokens;
}

export const VendorAccountsPayableActionModals: React.FC<VendorAccountsPayableActionModalsProps> = ({
  state,
  operations,
  tokens,
}) => {
  const { t } = useVortexI18n();
  const {
    isApplyPaymentOpen,
    setIsApplyPaymentOpen,
    paymentForm,
    setPaymentForm,
    isNettingOpen,
    setIsNettingOpen,
    nettingForm,
    setNettingForm,
    isLinkTripOpen,
    setIsLinkTripOpen,
    linkTripForm,
    setLinkTripForm,
    isMatchPoOpen,
    setIsMatchPoOpen,
    matchPoForm,
    setMatchPoForm,
  } = state;

  const {
    handleApplyPayment,
    handleApplyNetting,
    handleLinkTrip,
    handleMatchPo,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={isApplyPaymentOpen}
        onClose={() => setIsApplyPaymentOpen(false)}
        title={t('Aplicar Pago a Factura CXP')}
        subtitle="Registro de dispersión o transferencia bancaria contra saldo pendiente"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleApplyPayment} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Importe a Pagar</label>
            <VortexInput
              type="number"
              step="0.01"
              required
              className="font-mono font-bold"
              value={paymentForm.appliedAmount ? paymentForm.appliedAmount.toString() : ''}
              onChange={(val) => setPaymentForm((prev) => ({ ...prev, appliedAmount: parseFloat(val) || 0 }))}
              placeholder="0.00"
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Referencia Bancaria / SPEI</label>
            <VortexInput
              required
              className="font-mono"
              placeholder="Ej. SPEI-BBVA-09124"
              value={paymentForm.paymentReference}
              onChange={(val) => setPaymentForm((prev) => ({ ...prev, paymentReference: val }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Tipo de Pago</label>
            <VortexSelect
              value={paymentForm.paymentType}
              onChange={(val) => setPaymentForm((prev) => ({ ...prev, paymentType: val }))}
              options={[
                { value: 'TRANSFER', label: 'Transferencia Electrónica (SPEI)' },
                { value: 'CHECK', label: 'Cheque Nominativo' },
                { value: 'ELECTRONIC_DISPERSION', label: 'Dispersión Masiva Tesorería' },
              ]}
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" size="md" onClick={() => setIsApplyPaymentOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Confirmar Pago</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isNettingOpen}
        onClose={() => setIsNettingOpen(false)}
        title={t('Compensación Cruzada de Cartera (Neteo)')}
        subtitle={t('Extinción recíproca de obligaciones comerciales CXC vs CXP')}
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleApplyNetting} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Folio Factura Cliente (CXC)</label>
            <VortexInput
              required
              className="font-mono"
              placeholder={t('Ej. CXC-9910')}
              value={nettingForm.customerFolio}
              onChange={(val) => setNettingForm((prev) => ({ ...prev, customerFolio: val }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>{t('RFC Cliente')}</label>
            <VortexInput
              required
              className="font-mono uppercase"
              placeholder="XAXX010101000"
              value={nettingForm.customerRfc}
              onChange={(val) => setNettingForm((prev) => ({ ...prev, customerRfc: val.toUpperCase() }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Monto a Compensar</label>
            <VortexInput
              type="number"
              step="0.01"
              required
              className="font-mono font-bold"
              value={nettingForm.nettingAmount ? nettingForm.nettingAmount.toString() : ''}
              onChange={(val) => setNettingForm((prev) => ({ ...prev, nettingAmount: parseFloat(val) || 0 }))}
              placeholder="0.00"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" size="md" onClick={() => setIsNettingOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Aplicar Neteo</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isLinkTripOpen}
        onClose={() => setIsLinkTripOpen(false)}
        title={t('Asociar Factura a Viaje de Flota')}
        subtitle="Vinculación de flete o mantenimiento en tránsito a orden de asignación"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleLinkTrip} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Folio del Viaje</label>
            <VortexInput
              required
              className="font-mono"
              placeholder="Ej. VIAJE-2026-0891"
              value={linkTripForm.tripFolio}
              onChange={(val) => setLinkTripForm((prev) => ({ ...prev, tripFolio: val }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Tipo de Asociación</label>
            <VortexSelect
              value={linkTripForm.associationType}
              onChange={(val) => setLinkTripForm((prev) => ({ ...prev, associationType: val }))}
              options={[
                { value: 'FREIGHT', label: 'Flete / Permisionario Tercero' },
                { value: 'MAINTENANCE_IN_TRANSIT', label: 'Mantenimiento Correctivo en Ruta' },
                { value: 'MANEUVERS', label: 'Maniobras y Amarre de Carga' },
                { value: 'FUEL', label: 'Carga de Combustible Diésel' },
                { value: 'TOLLS', label: 'Peajes y Telepeaje IAVE' },
              ]}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Monto Asignado</label>
            <VortexInput
              type="number"
              step="0.01"
              required
              className="font-mono font-bold"
              value={linkTripForm.allocatedAmount ? linkTripForm.allocatedAmount.toString() : ''}
              onChange={(val) => setLinkTripForm((prev) => ({ ...prev, allocatedAmount: parseFloat(val) || 0 }))}
              placeholder="0.00"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" size="md" onClick={() => setIsLinkTripOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Vincular Viaje</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={isMatchPoOpen}
        onClose={() => setIsMatchPoOpen(false)}
        title={t('3-Way Match con Orden de Compra')}
        subtitle="Verificación contra pedido de compras y entrada de almacén"
        maxWidthClass="max-w-md"
      >
        <form onSubmit={handleMatchPo} className="space-y-4">
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Folio Orden de Compra</label>
            <VortexInput
              required
              className="font-mono"
              placeholder="Ej. OC-2026-0044"
              value={matchPoForm.purchaseOrderFolio}
              onChange={(val) => setMatchPoForm((prev) => ({ ...prev, purchaseOrderFolio: val }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Recepción Almacén (Opcional)</label>
            <VortexInput
              className="font-mono"
              placeholder="Ej. REC-ALM-1029"
              value={matchPoForm.warehouseReceptionFolio || ''}
              onChange={(val) => setMatchPoForm((prev) => ({ ...prev, warehouseReceptionFolio: val }))}
            />
          </div>
          <div>
            <label className="block text-xs font-semibold mb-1" style={{ color: tokens.textPrimary }}>Monto de la Orden de Compra</label>
            <VortexInput
              type="number"
              step="0.01"
              required
              className="font-mono font-bold"
              value={matchPoForm.matchedAmount ? matchPoForm.matchedAmount.toString() : ''}
              onChange={(val) => setMatchPoForm((prev) => ({ ...prev, matchedAmount: parseFloat(val) || 0 }))}
              placeholder="0.00"
            />
          </div>
          <div className="flex justify-end gap-2 pt-4">
            <VortexButton variant="secondary" size="md" onClick={() => setIsMatchPoOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">{t('Conciliar')}</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
