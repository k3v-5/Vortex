import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';

export interface PayrollReceiptCalculationModalProps {
  showNewReceiptModal: boolean;
  setShowNewReceiptModal: (show: boolean) => void;
  recEmpNumber: string;
  setRecEmpNumber: (val: string) => void;
  recEmpName: string;
  setRecEmpName: (val: string) => void;
  recEmpRfc: string;
  setRecEmpRfc: (val: string) => void;
  recEmpCurp: string;
  setRecEmpCurp: (val: string) => void;
  recEmpNss: string;
  setRecEmpNss: (val: string) => void;
  recPosition: string;
  setRecPosition: (val: string) => void;
  recDepartment: string;
  setRecDepartment: (val: string) => void;
  recDailySalary: number;
  setRecDailySalary: (val: number) => void;
  recSeniority: number;
  setRecSeniority: (val: number) => void;
  recDaysWorked: number;
  setRecDaysWorked: (val: number) => void;
  recBonuses: number;
  setRecBonuses: (val: number) => void;
  recOvertime: number;
  setRecOvertime: (val: number) => void;
  recDeductions: number;
  setRecDeductions: (val: number) => void;
  recBank: string;
  setRecBank: (val: string) => void;
  recClabe: string;
  setRecClabe: (val: string) => void;
  handleCreateReceipt: (e: React.FormEvent) => void;
}

export const PayrollReceiptCalculationModal: React.FC<PayrollReceiptCalculationModalProps> = ({
  showNewReceiptModal,
  setShowNewReceiptModal,
  recEmpNumber,
  setRecEmpNumber,
  recEmpName,
  setRecEmpName,
  recEmpRfc,
  setRecEmpRfc,
  recEmpCurp,
  setRecEmpCurp,
  recEmpNss,
  setRecEmpNss,
  recPosition,
  setRecPosition,
  recDepartment,
  setRecDepartment,
  recDailySalary,
  setRecDailySalary,
  recSeniority,
  setRecSeniority,
  recDaysWorked,
  setRecDaysWorked,
  recBonuses,
  setRecBonuses,
  recOvertime,
  setRecOvertime,
  recDeductions,
  setRecDeductions,
  recBank,
  setRecBank,
  recClabe,
  setRecClabe,
  handleCreateReceipt,
}) => {
  const { t } = useVortexI18n();
  if (!showNewReceiptModal) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={() => setShowNewReceiptModal(false)}
      title={t('Calcular Recibo de Nómina')}
      maxWidthClass="max-w-xl"
    >
      <form onSubmit={handleCreateReceipt} className="p-6 space-y-4">
        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label={t('No. Empleado')}
            value={recEmpNumber}
            onChange={(val: string) => setRecEmpNumber(val)}
            required
          />
          <VortexInput
            label={t('Nombre Completo')}
            value={recEmpName}
            onChange={(val: string) => setRecEmpName(val)}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('RFC')}
            value={recEmpRfc}
            onChange={(val: string) => setRecEmpRfc(val.toUpperCase())}
            required
          />
          <VortexInput
            label="CURP"
            value={recEmpCurp}
            onChange={(val: string) => setRecEmpCurp(val.toUpperCase())}
            required
          />
          <VortexInput
            label="NSS (IMSS)"
            value={recEmpNss}
            onChange={(val: string) => setRecEmpNss(val)}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Puesto de Trabajo"
            value={recPosition}
            onChange={(val: string) => setRecPosition(val)}
            required
          />
          <VortexInput
            label={t('Departamento')}
            value={recDepartment}
            onChange={(val: string) => setRecDepartment(val)}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label={t('Salario Diario ($)')}
            type="number"
            step="0.01"
            value={recDailySalary}
            onChange={(val: string) => setRecDailySalary(Number(val))}
            required
          />
          <VortexInput
            label="Años Antigüedad"
            type="number"
            value={recSeniority}
            onChange={(val: string) => setRecSeniority(Number(val))}
            required
          />
          <VortexInput
            label="Días Trabajados"
            type="number"
            value={recDaysWorked}
            onChange={(val: string) => setRecDaysWorked(Number(val))}
            required
          />
        </div>

        <div className="grid grid-cols-2 gap-3">
          <VortexInput
            label="Banco de Dispersión"
            value={recBank}
            onChange={(val: string) => setRecBank(val)}
            required
          />
          <VortexInput
            label={t('CLABE Interbancaria (18 dígitos)')}
            value={recClabe}
            onChange={(val: string) => setRecClabe(val)}
            required
          />
        </div>

        <div className="grid grid-cols-3 gap-3">
          <VortexInput
            label="Bonos Adicionales ($)"
            type="number"
            step="0.01"
            value={recBonuses}
            onChange={(val: string) => setRecBonuses(Number(val))}
          />
          <VortexInput
            label="Horas Extra ($)"
            type="number"
            step="0.01"
            value={recOvertime}
            onChange={(val: string) => setRecOvertime(Number(val))}
          />
          <VortexInput
            label="Deducciones Varias ($)"
            type="number"
            step="0.01"
            value={recDeductions}
            onChange={(val: string) => setRecDeductions(Number(val))}
          />
        </div>

        <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
          <VortexButton variant="secondary" type="button" onClick={() => setShowNewReceiptModal(false)}>
            
            {t('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" type="submit">
            Calcular y Guardar Recibo
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
