import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect, useVortexI18n } from '../../components/vortex';
import type {
  RegisterMedicalDisabilityDto,
  CalculateAnnualBonusDto,
  CalculateProfitSharingDto
} from './humanResourcesTypes';

interface BenefitsModalsProps {
  showDisabilityModal: boolean;
  setShowDisabilityModal: (show: boolean) => void;
  disabilityForm: RegisterMedicalDisabilityDto;
  setDisabilityForm: React.Dispatch<React.SetStateAction<RegisterMedicalDisabilityDto>>;
  handleRegisterDisability: (e: React.FormEvent) => Promise<void>;

  showBonusModal: boolean;
  setShowBonusModal: (show: boolean) => void;
  bonusForm: CalculateAnnualBonusDto;
  setBonusForm: React.Dispatch<React.SetStateAction<CalculateAnnualBonusDto>>;
  handleCalculateBonus: (e: React.FormEvent) => Promise<void>;

  showPtuModal: boolean;
  setShowPtuModal: (show: boolean) => void;
  ptuForm: CalculateProfitSharingDto;
  setPtuForm: React.Dispatch<React.SetStateAction<CalculateProfitSharingDto>>;
  handleCalculatePtu: (e: React.FormEvent) => Promise<void>;
}

export function HumanResourcesBenefitsModals({
  showDisabilityModal,
  setShowDisabilityModal,
  disabilityForm,
  setDisabilityForm,
  handleRegisterDisability,
  showBonusModal,
  setShowBonusModal,
  bonusForm,
  setBonusForm,
  handleCalculateBonus,
  showPtuModal,
  setShowPtuModal,
  ptuForm,
  setPtuForm,
  handleCalculatePtu
}: BenefitsModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {showDisabilityModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisabilityModal(false)}
          title="Registrar Incapacidad Médica IMSS"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterDisability} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Folio Certificado IMSS</label>
                <VortexInput
                  required
                  placeholder="Ej. IMSS-992384"
                  value={disabilityForm.imssCertificateFolio}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, imssCertificateFolio: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">NSS Trabajador</label>
                <VortexInput
                  required
                  placeholder={t('11 dígitos')}
                  value={disabilityForm.nssNumber}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, nssNumber: val })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre Trabajador</label>
              <VortexInput
                required
                value={disabilityForm.employeeFullName}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, employeeFullName: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Rama de Incapacidad</label>
                <VortexSelect
                  value={disabilityForm.disabilityType}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, disabilityType: String(val) })}
                  options={[
                    { value: 'EnfermedadGeneral', label: 'Enfermedad General (60%)' },
                    { value: 'RiesgoTrabajo', label: 'Riesgo de Trabajo (100%)' },
                    { value: 'Maternidad', label: 'Maternidad (100%)' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Días Autorizados</label>
                <VortexInput
                  type="number"
                  min="1"
                  required
                  value={String(disabilityForm.daysAuthorized)}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, daysAuthorized: Number(val) })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Fecha de Inicio')}</label>
                <VortexInput
                  type="date"
                  required
                  value={disabilityForm.startDateUtc}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, startDateUtc: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Fecha de Término</label>
                <VortexInput
                  type="date"
                  required
                  value={disabilityForm.endDateUtc}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, endDateUtc: val })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Diagnóstico Médico</label>
              <VortexInput
                required
                placeholder={t('CIE-10 o descripción clínica')}
                value={disabilityForm.medicalDiagnostic}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, medicalDiagnostic: val })}
              />
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Clínica o UMF IMSS</label>
              <VortexInput
                required
                value={disabilityForm.clinicOrHospital}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, clinicOrHospital: val })}
              />
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDisabilityModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Registrar Certificado
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBonusModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowBonusModal(false)}
          title={t('Cálculo Fiscal de Aguinaldo')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCalculateBonus} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Ejercicio Fiscal')}</label>
                <VortexInput
                  type="number"
                  required
                  value={String(bonusForm.fiscalYear)}
                  onChange={(val) => setBonusForm({ ...bonusForm, fiscalYear: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">UMA Diaria Vigente ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(bonusForm.umaDailyValue)}
                  onChange={(val) => setBonusForm({ ...bonusForm, umaDailyValue: Number(val) })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('No. Empleado')}</label>
                <VortexInput
                  required
                  value={bonusForm.employeeNumber}
                  onChange={(val) => setBonusForm({ ...bonusForm, employeeNumber: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Nombre Trabajador</label>
                <VortexInput
                  required
                  value={bonusForm.employeeFullName}
                  onChange={(val) => setBonusForm({ ...bonusForm, employeeFullName: val })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Días Laborados en el Año</label>
                <VortexInput
                  type="number"
                  max={365}
                  min={1}
                  required
                  value={String(bonusForm.daysWorkedInYear)}
                  onChange={(val) => setBonusForm({ ...bonusForm, daysWorkedInYear: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Salario Diario Base ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(bonusForm.dailyBaseSalary)}
                  onChange={(val) => setBonusForm({ ...bonusForm, dailyBaseSalary: Number(val) })}
                />
              </div>
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowBonusModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="success"
              >
                Calcular Aguinaldo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPtuModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowPtuModal(false)}
          title={t('Calcular Reparto de Utilidades (PTU)')}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCalculatePtu} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Monto Total a Repartir ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(ptuForm.totalDistributablePool)}
                  onChange={(val) => setPtuForm({ ...ptuForm, totalDistributablePool: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">UMA Diaria ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(ptuForm.umaDailyValue)}
                  onChange={(val) => setPtuForm({ ...ptuForm, umaDailyValue: Number(val) })}
                />
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Total Días Empresa</label>
                <VortexInput
                  type="number"
                  required
                  value={String(ptuForm.totalCompanyDaysWorked)}
                  onChange={(val) => setPtuForm({ ...ptuForm, totalCompanyDaysWorked: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Total Salarios Empresa ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(ptuForm.totalCompanyWagesEarned)}
                  onChange={(val) => setPtuForm({ ...ptuForm, totalCompanyWagesEarned: Number(val) })}
                />
              </div>
            </div>
            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Colaborador Beneficiario</label>
              <VortexInput
                required
                placeholder="Nombre del empleado"
                value={ptuForm.employeeFullName}
                onChange={(val) => setPtuForm({ ...ptuForm, employeeFullName: val })}
              />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Días Laborados por Empleado</label>
                <VortexInput
                  type="number"
                  required
                  value={String(ptuForm.daysWorkedInYear)}
                  onChange={(val) => setPtuForm({ ...ptuForm, daysWorkedInYear: Number(val) })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Salarios Devengados ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(ptuForm.annualWagesEarned)}
                  onChange={(val) => setPtuForm({ ...ptuForm, annualWagesEarned: Number(val) })}
                />
              </div>
            </div>
            <div className="flex justify-end gap-3 pt-3 border-t">
              <VortexButton
                variant="secondary"
                onClick={() => setShowPtuModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                type="submit"
                variant="primary"
              >
                Calcular PTU 50/50
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
}
