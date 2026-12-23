import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { CrossBorderOperationsState } from './useCrossBorderOperations';

interface CrossBorderModalsPart2Props {
  operations: CrossBorderOperationsState;
}

export const CrossBorderModalsPart2: React.FC<CrossBorderModalsPart2Props> = ({ operations }) => {
  const { t } = useVortexI18n();
  const {
    showInterchangeModal,
    setShowInterchangeModal,
    interchangeForm,
    setInterchangeForm,
    handleCreateInterchange,
    showDamageModal,
    setShowDamageModal,
    damageForm,
    setDamageForm,
    handleRecordDamage,
    showAgencyModal,
    setShowAgencyModal,
    agencyForm,
    setAgencyForm,
    handleCreateAgency,
    showPaymentModal,
    setShowPaymentModal,
    selectedReceivable,
    paymentForm,
    setPaymentForm,
    handleApplyPayment,
    showCalculatorModal,
    setShowCalculatorModal,
    calculatorForm,
    setCalculatorForm,
    calcResult,
    handleCalculateRate,
  } = operations;

  return (
    <>
      <VortexModal
        isOpen={showInterchangeModal}
        onClose={() => setShowInterchangeModal(false)}
        title="Registrar Boleta de Intercambio de Equipo (Interchange)"
      >
        <form onSubmit={handleCreateInterchange} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="Folio Interchange"
              required
              value={interchangeForm.interchangeFolio}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, interchangeFolio: val })}
            />
            <VortexInput
              label="No. Equipo (Remolque / Caja / Chasis)"
              required
              value={interchangeForm.equipmentNumber}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, equipmentNumber: val })}
            />
            <VortexSelect
              label={t('Tipo de Equipo')}
              value={interchangeForm.equipmentType}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, equipmentType: val })}
              options={[
                { value: 'DRY_VAN_53', label: "Caja Seca 53' (Dry Van)" },
                { value: 'REEFER_53', label: "Caja Refrigerada 53' (Reefer)" },
                { value: 'CHASSIS_40', label: "Chasis Portacontenedor 40'" },
                { value: 'FLATBED', label: 'Plataforma (Flatbed)' },
              ]}
            />
            <VortexInput
              label="Transportista Propietario (Carrier)"
              required
              value={interchangeForm.equipmentOwnerCarrier}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, equipmentOwnerCarrier: val })}
            />
            <VortexInput
              label="Código SCAC Americano"
              maxLength={4}
              value={interchangeForm.usCarrierScac}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, usCarrierScac: val })}
            />
            <VortexSelect
              label="Puente / Cruce Fronterizo"
              value={interchangeForm.bridgePortOfEntry}
              onChange={(val) => setInterchangeForm({ ...interchangeForm, bridgePortOfEntry: val })}
              options={[
                { value: 'WORLD_TRADE_BRIDGE', label: 'Puente Internacional III - World Trade Bridge (Nuevo Laredo)' },
                { value: 'COLOMBIA_BRIDGE', label: 'Puente Solidaridad - Colombia N.L.' },
                { value: 'PHARR_BRIDGE', label: 'Puente Pharr - Reynosa' },
              ]}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowInterchangeModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Crear Interchange</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showDamageModal}
        onClose={() => setShowDamageModal(false)}
        title={t('Inspección y Reporte de Daños de Interchange')}
      >
        <form onSubmit={handleRecordDamage} className="space-y-4">
          <VortexInput
            label="Cantidad de Daños Detectados"
            type="number"
            min={0}
            required
            value={String(damageForm.damageCount)}
            onChange={(val) => setDamageForm({ ...damageForm, damageCount: parseInt(val, 10) || 0 })}
          />
          <VortexTextarea
            label="Descripción Detallada de Daños y Ubicación"
            rows={3}
            required
            value={damageForm.damageDescription}
            onChange={(val) => setDamageForm({ ...damageForm, damageDescription: val })}
          />
          <VortexSelect
            label="Estatus de Conformidad"
            value={damageForm.status}
            onChange={(val) => setDamageForm({ ...damageForm, status: val })}
            options={[
              { value: 'COMPLETED', label: 'COMPLETED - Conforme sin objeción' },
              { value: 'DISPUTED', label: 'DISPUTED - En Disputa con Transportista US' },
            ]}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowDamageModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Actualizar Daños</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showAgencyModal}
        onClose={() => setShowAgencyModal(false)}
        title="Registrar Agencia Aduanal y Patente"
      >
        <form onSubmit={handleCreateAgency} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="Código de Agencia"
              required
              value={agencyForm.agencyCode}
              onChange={(val) => setAgencyForm({ ...agencyForm, agencyCode: val })}
            />
            <VortexInput
              label={t('Nombre Comercial')}
              required
              value={agencyForm.agencyTradeName}
              onChange={(val) => setAgencyForm({ ...agencyForm, agencyTradeName: val })}
            />
            <VortexInput
              label={t('Razón Social')}
              required
              value={agencyForm.legalName}
              onChange={(val) => setAgencyForm({ ...agencyForm, legalName: val })}
            />
            <VortexInput
              label="Patente Aduanal (4 Dígitos)"
              required
              maxLength={4}
              value={agencyForm.patentNumber}
              onChange={(val) => setAgencyForm({ ...agencyForm, patentNumber: val })}
            />
            <VortexInput
              label="Agente Aduanal Titular"
              required
              value={agencyForm.principalBrokerName}
              onChange={(val) => setAgencyForm({ ...agencyForm, principalBrokerName: val })}
            />
            <VortexInput
              label="Puerto de Cruce Principal"
              required
              value={agencyForm.borderCrossingPort}
              onChange={(val) => setAgencyForm({ ...agencyForm, borderCrossingPort: val })}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowAgencyModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Guardar Agencia</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showPaymentModal}
        onClose={() => setShowPaymentModal(false)}
        title={t('Aplicar Abono en USD a Cuenta por Cobrar Transfronteriza')}
      >
        <form onSubmit={handleApplyPayment} className="space-y-4">
          <div>
            <span className="block text-xs font-semibold text-[var(--vtx-textSecondary)]">Factura / Contrarecibo Asociado</span>
            <p className="mt-1 font-bold text-[var(--vtx-textPrimary)]">{selectedReceivable?.invoiceFolio}</p>
          </div>
          <VortexInput
            label="Monto del Abono en USD"
            type="number"
            step="0.01"
            required
            value={String(paymentForm.paymentAmountUsd)}
            onChange={(val) => setPaymentForm({ ...paymentForm, paymentAmountUsd: parseFloat(val) || 0 })}
          />
          <VortexInput
            label="Folio de Contra-recibo Bancario USD"
            value={paymentForm.contrareciboFolio}
            onChange={(val) => setPaymentForm({ ...paymentForm, contrareciboFolio: val })}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="secondary" onClick={() => setShowPaymentModal(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton type="submit" variant="primary">Aplicar Pago USD</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={showCalculatorModal}
        onClose={() => setShowCalculatorModal(false)}
        title={t('Calculadora Oficial de Tipo de Cambio (DOF / FIX)')}
      >
        <form onSubmit={handleCalculateRate} className="space-y-4">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
            <VortexInput
              label="Importe en USD"
              type="number"
              step="0.01"
              required
              value={String(calculatorForm.amountInUsd)}
              onChange={(val) => setCalculatorForm({ ...calculatorForm, amountInUsd: parseFloat(val) || 0 })}
            />
            <VortexInput
              label="Tipo de Cambio Manual o DOF"
              type="number"
              step="0.0001"
              value={calculatorForm.customRate !== undefined ? String(calculatorForm.customRate) : ''}
              onChange={(val) => setCalculatorForm({ ...calculatorForm, customRate: parseFloat(val) || undefined })}
            />
          </div>
          <div className="flex justify-end">
            <VortexButton type="submit" variant="primary">Calcular Conversión</VortexButton>
          </div>

          {calcResult && (
            <div className="rounded-lg border border-[var(--vtx-semanticCryoBorder)] bg-[var(--vtx-semanticCryoBg)] p-4">
              <h4 className="text-xs font-bold uppercase tracking-wider text-[var(--vtx-semanticCryoText)]">Resultado Oficial de Conversión</h4>
              <div className="mt-2 flex items-baseline justify-between">
                <span className="text-lg font-bold text-[var(--vtx-textPrimary)]">
                  ${calcResult.amountInBase.toLocaleString('en-US', { minimumFractionDigits: 2 })} USD
                </span>
                <span className="text-xl text-[var(--vtx-textMuted)]">→</span>
                <span className="text-2xl font-black text-[var(--vtx-semanticCryoText)]">
                  ${calcResult.convertedAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })} MXN
                </span>
              </div>
              <p className="mt-1 text-xs text-[var(--vtx-textMuted)]">Tasa aplicada: ${calcResult.exchangeRate.toFixed(4)} ({calcResult.source})</p>
            </div>
          )}
        </form>
      </VortexModal>
    </>
  );
};
