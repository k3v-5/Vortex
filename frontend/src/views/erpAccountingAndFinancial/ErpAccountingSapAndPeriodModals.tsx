import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import { ErpAccountingModalsState } from './erpAccountingTypes';
import { useErpAccountingForms } from './useErpAccountingForms';

interface ErpAccountingSapAndPeriodModalsProps {
  modals: ErpAccountingModalsState;
  forms: ReturnType<typeof useErpAccountingForms>;
  onCreateSapConcept: (e: React.FormEvent) => Promise<void>;
  onCreatePeriod: (e: React.FormEvent) => Promise<void>;
  onClosePeriod: (e: React.FormEvent) => Promise<void>;
}

export const ErpAccountingSapAndPeriodModals: React.FC<ErpAccountingSapAndPeriodModalsProps> = ({
  modals,
  forms,
  onCreateSapConcept,
  onCreatePeriod,
  onClosePeriod,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      <VortexModal
        isOpen={modals.isSapModalOpen}
        onClose={() => modals.setIsSapModalOpen(false)}
        title={t('Alta de Concepto Contable SAP / ERP')}
      >
        <form onSubmit={onCreateSapConcept} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label="Código Concepto"
              value={forms.conceptCode}
              onChange={forms.setConceptCode}
              required
            />
            <VortexInput
              label="Cuenta Mayor SAP"
              value={forms.sapAccountCode}
              onChange={forms.setSapAccountCode}
              required
            />
          </div>
          <VortexInput
            label="Nombre del Concepto"
            value={forms.conceptName}
            onChange={forms.setConceptName}
            required
          />
          <div className="grid grid-cols-3 gap-4">
            <VortexSelect
              label="Tipo Cuenta"
              value={forms.accountType}
              onChange={forms.setAccountType}
              options={[
                { value: 'ACTIVO', label: 'ACTIVO' },
                { value: 'PASIVO', label: 'PASIVO' },
                { value: 'CAPITAL', label: 'CAPITAL' },
                { value: 'INGRESO', label: 'INGRESO' },
                { value: 'GASTO', label: 'GASTO' },
              ]}
            />
            <VortexInput
              label="Centro Costos SAP"
              value={forms.costCenterSapCode}
              onChange={forms.setCostCenterSapCode}
            />
            <VortexInput
              label="Indicador Impuestos"
              value={forms.taxIndicatorSap}
              onChange={forms.setTaxIndicatorSap}
            />
          </div>
          <VortexTextarea
            label={t('Descripción')}
            value={forms.conceptDescription}
            onChange={forms.setConceptDescription}
            rows={2}
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsSapModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Guardar Concepto</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isPeriodModalOpen}
        onClose={() => modals.setIsPeriodModalOpen(false)}
        title={t('Apertura de Período Contable')}
      >
        <form onSubmit={onCreatePeriod} className="space-y-4">
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Ejercicio Fiscal')}
              type="number"
              value={forms.periodYear}
              onChange={(val) => forms.setPeriodYear(Number(val))}
              required
            />
            <VortexInput
              label="Mes Período (1-13)"
              type="number"
              value={forms.periodMonth}
              onChange={(val) => forms.setPeriodMonth(Number(val))}
              min={1}
              max={13}
              required
            />
          </div>
          <VortexInput
            label="Nombre Período"
            value={forms.periodName}
            onChange={forms.setPeriodName}
            required
          />
          <div className="grid grid-cols-2 gap-4">
            <VortexInput
              label={t('Fecha Inicio')}
              type="date"
              value={forms.periodStartDate}
              onChange={forms.setPeriodStartDate}
              required
            />
            <VortexInput
              label={t('Fecha Fin')}
              type="date"
              value={forms.periodEndDate}
              onChange={forms.setPeriodEndDate}
              required
            />
          </div>
          <div className="pt-1">
            <VortexCheckbox
              label="Permitir asientos de ajuste y reclasificación en este período"
              checked={forms.periodAllowAdjustments}
              onChange={forms.setPeriodAllowAdjustments}
            />
          </div>
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsPeriodModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="primary" size="md" type="submit">Abrir Período</VortexButton>
          </div>
        </form>
      </VortexModal>

      <VortexModal
        isOpen={modals.isClosePeriodModalOpen}
        onClose={() => modals.setIsClosePeriodModalOpen(false)}
        title={t('Cierre Definitivo de Período Contable')}
      >
        <form onSubmit={onClosePeriod} className="space-y-4">
          <p className="text-sm text-[var(--vtx-textSecondary)]">
            ¿Está seguro de cerrar el período <strong className="text-[var(--vtx-textPrimary)]">{modals.selectedPeriod?.periodName}</strong>?
            El sistema validará que no existan pólizas descuadradas en proceso. Una vez cerrado, no se permitirán nuevas pólizas operativas.
          </p>
          <VortexInput
            label="Usuario que Autoriza Cierre"
            value={forms.closePeriodUser}
            onChange={forms.setClosePeriodUser}
            required
          />
          <div className="flex justify-end gap-2 pt-2">
            <VortexButton variant="ghost" size="md" onClick={() => modals.setIsClosePeriodModalOpen(false)}>{t('Cancelar')}</VortexButton>
            <VortexButton variant="danger" size="md" type="submit">Confirmar Cierre</VortexButton>
          </div>
        </form>
      </VortexModal>
    </>
  );
};
