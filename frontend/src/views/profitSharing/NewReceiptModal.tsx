import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexValidatedInput,
 useVortexI18n, } from '../../components/vortex';
import type { ProfitSharingForms } from './useProfitSharingForms';

export interface NewReceiptModalProps {
  forms: ProfitSharingForms;
  onCreateReceipt: () => void;
}

export const NewReceiptModal: React.FC<NewReceiptModalProps> = ({
  forms,
  onCreateReceipt,
}) => {
  const { t } = useVortexI18n();
  return (
    <VortexModal
      isOpen={forms.isNewReceiptModalOpen}
      onClose={() => forms.setIsNewReceiptModalOpen(false)}
      title={t('Generar Nuevo Recibo de PTU')}
    >
      <div className="space-y-3 text-xs">
        <div className="grid grid-cols-2 gap-2">
          <VortexValidatedInput
            label={t('ID Empleado')}
            value={forms.newEmpId ? String(forms.newEmpId) : ''}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewEmpId(Number(val) || 0)}
          />
          <VortexValidatedInput
            label="Fecha de Ingreso"
            type="date"
            value={forms.newHireDate}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewHireDate(val)}
          />
        </div>
        <div className="grid grid-cols-2 gap-2">
          <VortexValidatedInput
            label="Número de Nómina"
            value={forms.newEmpNumber}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewEmpNumber(val)}
          />
          <VortexValidatedInput
            label={t('Nombre Completo')}
            value={forms.newEmpName}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewEmpName(val)}
          />
        </div>
        <div className="grid grid-cols-2 gap-2">
          <VortexValidatedInput
            label={t('Departamento')}
            value={forms.newEmpDept}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewEmpDept(val)}
          />
          <VortexValidatedInput
            label="Puesto / Categoría"
            value={forms.newEmpPos}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewEmpPos(val)}
          />
        </div>
        <div className="grid grid-cols-2 gap-2">
          <VortexValidatedInput
            label="Salario Diario Ordinario ($)"
            value={forms.newDailyWage.toString()}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewDailyWage(Number(val) || 0)}
          />
          <VortexValidatedInput
            label="Días Laborados"
            value={forms.newDaysWorked.toString()}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewDaysWorked(Number(val) || 0)}
          />
        </div>
        <div className="grid grid-cols-2 gap-2">
          <VortexValidatedInput
            label="Salarios Devengados ($)"
            value={forms.newSalariesEarned.toString()}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewSalariesEarned(Number(val) || 0)}
          />
          <VortexValidatedInput
            label="Promedio PTU 3 Años ($)"
            value={forms.newAvg3Y.toString()}
            ruleType="REQUIRED"
            onChange={(val: string) => forms.setNewAvg3Y(Number(val) || 0)}
          />
        </div>
        <VortexValidatedInput
          label="Valor UMA Vigente ($)"
          value={forms.umaValue ? String(forms.umaValue) : ''}
          ruleType="REQUIRED"
          onChange={(val: string) => forms.setUmaValue(Number(val) || 0)}
        />

        <div className="pt-3 flex justify-end gap-2">
          <VortexButton variant="secondary" size="sm" onClick={() => forms.setIsNewReceiptModalOpen(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" size="sm" onClick={onCreateReceipt}>
            Generar y Calcular Recibo
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  );
};
