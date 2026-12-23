import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput, useVortexI18n,
} from '../../components/vortex';
import {
  CreateOfficialHolidayRequest,
  CreateOrUpdateVacationLeaveBalanceRequest,
} from './types';

interface EmployeeVacationHolidayAndBalanceModalsProps {
  showHolidayModal: boolean;
  setShowHolidayModal: (show: boolean) => void;
  holidayForm: CreateOfficialHolidayRequest;
  setHolidayForm: React.Dispatch<React.SetStateAction<CreateOfficialHolidayRequest>>;
  handleCreateHoliday: (e: React.FormEvent) => Promise<void>;
  showBalanceModal: boolean;
  setShowBalanceModal: (show: boolean) => void;
  balanceForm: CreateOrUpdateVacationLeaveBalanceRequest;
  setBalanceForm: React.Dispatch<React.SetStateAction<CreateOrUpdateVacationLeaveBalanceRequest>>;
  handleCalculateBalance: (e: React.FormEvent) => Promise<void>;
  loading: boolean;
}

export const EmployeeVacationHolidayAndBalanceModals: React.FC<EmployeeVacationHolidayAndBalanceModalsProps> = ({
  showHolidayModal,
  setShowHolidayModal,
  holidayForm,
  setHolidayForm,
  handleCreateHoliday,
  showBalanceModal,
  setShowBalanceModal,
  balanceForm,
  setBalanceForm,
  handleCalculateBalance,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showHolidayModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowHolidayModal(false)}
          title={<>Nuevo Día Festivo Oficial</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateHoliday} className="space-y-4">
            <VortexInput
              label="Nombre Oficial"
              value={holidayForm.name}
              onChange={(val) => setHolidayForm({ ...holidayForm, name: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Fecha Festiva"
                type="date"
                value={holidayForm.holidayDate}
                onChange={(val) => setHolidayForm({ ...holidayForm, holidayDate: val })}
                required
              />
              <VortexInput
                label={t('Año Fiscal')}
                type="number"
                value={holidayForm.fiscalYear}
                onChange={(val) => setHolidayForm({ ...holidayForm, fiscalYear: Number(val) })}
                required
              />
            </div>

            <VortexInput
              label="Fundamento Legal"
              value={holidayForm.description || ''}
              onChange={(val) => setHolidayForm({ ...holidayForm, description: val })}
            />

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowHolidayModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading}
              >
                Registrar Festivo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBalanceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBalanceModal(false)}
          title={<>Alta / Recálculo de Saldo LFT Vacaciones Dignas</>}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCalculateBalance} className="space-y-4">
            <VortexInput
              label={t('Nombre Colaborador')}
              value={balanceForm.employeeFullName}
              onChange={(val) => setBalanceForm({ ...balanceForm, employeeFullName: val })}
              required
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Empleado')}
                value={balanceForm.employeeNumber}
                onChange={(val) => setBalanceForm({ ...balanceForm, employeeNumber: val })}
                required
              />
              <VortexInput
                label={t('Puesto')}
                value={balanceForm.jobPosition || ''}
                onChange={(val) => setBalanceForm({ ...balanceForm, jobPosition: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Antigüedad (Años)"
                type="number"
                value={balanceForm.seniorityYears}
                onChange={(val) => setBalanceForm({ ...balanceForm, seniorityYears: Number(val) })}
                required
              />
              <VortexInput
                label={t('Salario Diario ($)')}
                type="number"
                step="0.01"
                value={balanceForm.dailySalary}
                onChange={(val) => setBalanceForm({ ...balanceForm, dailySalary: Number(val) })}
                required
              />
            </div>

            <div className="flex justify-end gap-2 pt-2 border-t">
              <VortexButton
                variant="secondary"
                type="button"
                onClick={() => setShowBalanceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading}
              >
                Calcular Saldo LFT
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
