import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { PartnerSettlementState } from './usePartnerSettlementState';

export interface PartnerSettlementModalsProps {
  state: PartnerSettlementState;
  onCreateSettlement: (e: React.FormEvent) => void;
  onDeauthorize: () => void;
  onAddExpense: () => void;
}

export const PartnerSettlementModals = ({
  state,
  onCreateSettlement,
  onDeauthorize,
  onAddExpense,
}: PartnerSettlementModalsProps) => {
  const { t } = useVortexI18n();
  const {
    showCreatePartnerModal,
    setShowCreatePartnerModal,
    partnerForm,
    setPartnerForm,
    showDeauthorizeModal,
    setShowDeauthorizeModal,
    selectedSettlement,
    deauthReason,
    setDeauthReason,
    showExpenseModal,
    setShowExpenseModal,
    expenseForm,
    setExpenseForm,
  } = state;

  return (
    <>
      {showCreatePartnerModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCreatePartnerModal(false)}
          title={t('Generar Liquidación Especializada a Socio')}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={onCreateSettlement} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Socio Permisionario"
                required
                value={partnerForm.partnerName}
                onChange={val => setPartnerForm({ ...partnerForm, partnerName: val })}
              />

              <VortexInput
                label="RFC Socio"
                required
                value={partnerForm.partnerRfc}
                onChange={val => setPartnerForm({ ...partnerForm, partnerRfc: val.toUpperCase() })}
              />

              <VortexInput
                label="ID Socio Permisionario"
                type="number"
                required
                value={String(partnerForm.partnerId)}
                onChange={val => setPartnerForm({ ...partnerForm, partnerId: Number(val) || 0 })}
              />

              <VortexInput
                label="No. Económico Tractor"
                required
                value={partnerForm.tractorEconomicNumber}
                onChange={val => setPartnerForm({ ...partnerForm, tractorEconomicNumber: val })}
              />

              <VortexInput
                label="ID Tractor"
                type="number"
                required
                value={String(partnerForm.tractorId)}
                onChange={val => setPartnerForm({ ...partnerForm, tractorId: Number(val) || 0 })}
              />

              <VortexInput
                label="Folio Carta Porte"
                required
                value={partnerForm.waybillNumber}
                onChange={val => setPartnerForm({ ...partnerForm, waybillNumber: val })}
              />

              <VortexInput
                label="Flete Bruto Facturado ($ MXN)"
                type="number"
                step="0.01"
                required
                value={String(partnerForm.totalFreight)}
                onChange={val => setPartnerForm({ ...partnerForm, totalFreight: Number(val) || 0 })}
              />

              <VortexInput
                label="Deducción Diésel ($ MXN)"
                type="number"
                step="0.01"
                value={String(partnerForm.fuelDeduction)}
                onChange={val => setPartnerForm({ ...partnerForm, fuelDeduction: Number(val) || 0 })}
              />

              <VortexInput
                label="Deducción Casetas ($ MXN)"
                type="number"
                step="0.01"
                value={String(partnerForm.tollDeduction)}
                onChange={val => setPartnerForm({ ...partnerForm, tollDeduction: Number(val) || 0 })}
              />

              <VortexInput
                label="Deducción Mantenimiento ($ MXN)"
                type="number"
                step="0.01"
                value={String(partnerForm.maintenanceDeduction)}
                onChange={val => setPartnerForm({ ...partnerForm, maintenanceDeduction: Number(val) || 0 })}
              />

              <VortexInput
                label="Otros Gastos ($ MXN)"
                type="number"
                step="0.01"
                value={String(partnerForm.otherExpenses)}
                onChange={val => setPartnerForm({ ...partnerForm, otherExpenses: Number(val) || 0 })}
              />

              <VortexInput
                label="Inicio del Periodo"
                type="date"
                required
                value={partnerForm.periodStartUtc}
                onChange={val => setPartnerForm({ ...partnerForm, periodStartUtc: val })}
              />

              <VortexInput
                label="Fin del Periodo"
                type="date"
                required
                value={partnerForm.periodEndUtc}
                onChange={val => setPartnerForm({ ...partnerForm, periodEndUtc: val })}
              />

              <VortexInput
                label={t('Ruta')}
                required
                value={partnerForm.routeName}
                onChange={val => setPartnerForm({ ...partnerForm, routeName: val })}
              />

              <VortexInput
                label="Distancia (KM)"
                type="number"
                required
                value={String(partnerForm.distanceKm)}
                onChange={val => setPartnerForm({ ...partnerForm, distanceKm: Number(val) || 0 })}
              />

              <VortexInput
                label="Salario Operador ($ MXN)"
                type="number"
                step="0.01"
                required
                value={String(partnerForm.wage)}
                onChange={val => setPartnerForm({ ...partnerForm, wage: Number(val) || 0 })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                type="button"
                onClick={() => setShowCreatePartnerModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Generar Liquidación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDeauthorizeModal && selectedSettlement && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDeauthorizeModal(false)}
          title={t('Desautorizar Liquidación')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-4">
            <p className="text-sm text-[var(--vtx-textSecondary)]">
              Indique el motivo normativo para regresar la liquidación <span className="font-semibold text-[var(--vtx-textPrimary)]">{selectedSettlement.folio}</span> a estado borrador/revisión:
            </p>
            <VortexTextarea
              label="Motivo de Desautorización *"
              required
              rows={3}
              value={deauthReason}
              onChange={val => setDeauthReason(val)}
              placeholder={t('Ej. Error en cobro de diésel o comprobante CFDI incorrecto...')}
            />
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="ghost"
                onClick={() => setShowDeauthorizeModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="danger"
                onClick={onDeauthorize}
                disabled={!deauthReason.trim()}
              >
                Confirmar Desautorización
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}

      {showExpenseModal && selectedSettlement && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowExpenseModal(false)}
          title={t('Agregar Concepto de Gasto')}
          maxWidthClass="max-w-md"
        >
          <div className="space-y-3">
            <VortexSelect
              label={t('Concepto')}
              value={expenseForm.conceptCode}
              onChange={val => setExpenseForm({ ...expenseForm, conceptCode: val })}
              options={[
                { value: 'CASETAS', label: 'Casetas de Peaje' },
                { value: 'MANTENIMIENTO', label: 'Mantenimiento y Taller' },
                { value: 'SEGURO', label: 'Póliza de Seguro' },
                { value: 'MULTA', label: 'Multa de Tránsito / SCT' },
                { value: 'MANIOBRA', label: 'Maniobra Carga / Descarga' }
              ]}
            />

            <VortexInput
              label={t('Descripción')}
              value={expenseForm.description}
              onChange={val => setExpenseForm({ ...expenseForm, description: val })}
              placeholder={t('Detalle del cargo...')}
            />

            <VortexInput
              label="Monto ($ MXN)"
              type="number"
              step="0.01"
              value={String(expenseForm.amount)}
              onChange={val => setExpenseForm({ ...expenseForm, amount: Number(val) || 0 })}
            />

            <VortexInput
              label="Folio Comprobante / Factura"
              value={expenseForm.receipt}
              onChange={val => setExpenseForm({ ...expenseForm, receipt: val })}
              placeholder="FAC-12345"
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton
                variant="ghost"
                onClick={() => setShowExpenseModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={onAddExpense}
                disabled={expenseForm.amount <= 0}
              >
                Aplicar Deducción
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
