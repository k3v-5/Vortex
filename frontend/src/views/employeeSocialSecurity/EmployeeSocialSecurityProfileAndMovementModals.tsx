import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateEmployeeSocialSecurityProfileRequest,
  CreateSocialSecurityMovementRequest,
  CreateImssMedicalDisabilityRequest,
} from './employeeSocialSecurityTypes';

interface ProfileAndMovementModalsProps {
  showProfileModal: boolean;
  setShowProfileModal: (show: boolean) => void;
  profileForm: CreateEmployeeSocialSecurityProfileRequest;
  setProfileForm: React.Dispatch<React.SetStateAction<CreateEmployeeSocialSecurityProfileRequest>>;
  handleCreateProfile: (e: React.FormEvent) => Promise<void>;

  showMovementModal: boolean;
  setShowMovementModal: (show: boolean) => void;
  movementForm: CreateSocialSecurityMovementRequest;
  setMovementForm: React.Dispatch<React.SetStateAction<CreateSocialSecurityMovementRequest>>;
  handleRegisterMovement: (e: React.FormEvent) => Promise<void>;

  showDisabilityModal: boolean;
  setShowDisabilityModal: (show: boolean) => void;
  disabilityForm: CreateImssMedicalDisabilityRequest;
  setDisabilityForm: React.Dispatch<React.SetStateAction<CreateImssMedicalDisabilityRequest>>;
  handleRegisterDisability: (e: React.FormEvent) => Promise<void>;

  loading: boolean;
}

export const EmployeeSocialSecurityProfileAndMovementModals: React.FC<ProfileAndMovementModalsProps> = ({
  showProfileModal,
  setShowProfileModal,
  profileForm,
  setProfileForm,
  handleCreateProfile,
  showMovementModal,
  setShowMovementModal,
  movementForm,
  setMovementForm,
  handleRegisterMovement,
  showDisabilityModal,
  setShowDisabilityModal,
  disabilityForm,
  setDisabilityForm,
  handleRegisterDisability,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showProfileModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowProfileModal(false)}
          title={<>Nuevo Expediente Patronal de Seguridad Social</>}
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateProfile} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label={t('No. Empleado')}
                required
                value={profileForm.employeeNumber}
                onChange={(val) => setProfileForm({ ...profileForm, employeeNumber: val })}
              />
              <VortexInput
                label={t('Nombre Completo')}
                required
                value={profileForm.employeeName}
                onChange={(val) => setProfileForm({ ...profileForm, employeeName: val })}
              />
              <VortexInput
                label="NSS (11 Dígitos)"
                required
                maxLength={11}
                value={profileForm.nss}
                onChange={(val) => setProfileForm({ ...profileForm, nss: val })}
              />
              <VortexInput
                label="CURP"
                required
                maxLength={18}
                value={profileForm.curp}
                onChange={(val) => setProfileForm({ ...profileForm, curp: val.toUpperCase() })}
              />
              <VortexInput
                label={t('RFC')}
                required
                maxLength={13}
                value={profileForm.rfc}
                onChange={(val) => setProfileForm({ ...profileForm, rfc: val.toUpperCase() })}
              />
              <VortexInput
                label="Registro Patronal IMSS"
                required
                value={profileForm.employerRegistrationNumber}
                onChange={(val) => setProfileForm({ ...profileForm, employerRegistrationNumber: val })}
              />
              <VortexInput
                label={t('Salario Diario ($)')}
                type="number"
                step="0.01"
                required
                value={profileForm.dailySalary}
                onChange={(val) => setProfileForm({ ...profileForm, dailySalary: parseFloat(val) || 0 })}
              />
              <VortexInput
                label="Años de Antigüedad"
                type="number"
                min="0"
                required
                value={profileForm.seniorityYears}
                onChange={(val) => setProfileForm({ ...profileForm, seniorityYears: parseInt(val) || 0 })}
              />
              <VortexInput
                label="Clínica UMF"
                required
                value={profileForm.medicalClinicUmf}
                onChange={(val) => setProfileForm({ ...profileForm, medicalClinicUmf: val })}
              />
              <VortexInput
                label="Entidad Federativa IMSS"
                required
                value={profileForm.stateCodeImss}
                onChange={(val) => setProfileForm({ ...profileForm, stateCodeImss: val })}
              />
            </div>

            <div className="flex gap-4 pt-2">
              <VortexCheckbox
                checked={profileForm.hasInfonavitCredit}
                onChange={(checked) => setProfileForm({ ...profileForm, hasInfonavitCredit: checked })}
                label="Tiene Crédito INFONAVIT"
              />
              <VortexCheckbox
                checked={profileForm.hasFonacotCredit}
                onChange={(checked) => setProfileForm({ ...profileForm, hasFonacotCredit: checked })}
                label="Tiene Crédito FONACOT"
              />
            </div>

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowProfileModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Guardar Expediente
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showMovementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowMovementModal(false)}
          title={<>Registrar Movimiento Afiliatorio IDSE / SUA</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterMovement} className="space-y-4">
            <VortexSelect
              label={t('Tipo de Movimiento')}
              value={movementForm.movementType}
              onChange={(val) => setMovementForm({ ...movementForm, movementType: parseInt(val) || 1 })}
              options={[
                { value: 1, label: '08 - Alta / Reingreso' },
                { value: 2, label: '02 - Baja Definitiva' },
                { value: 3, label: '07 - Modificación de Salario SBC' },
              ]}
            />

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('No. Empleado')}
                required
                value={movementForm.employeeNumber}
                onChange={(val) => setMovementForm({ ...movementForm, employeeNumber: val })}
              />
              <VortexInput
                label="Fecha Efectiva"
                type="date"
                required
                value={movementForm.movementDateUtc}
                onChange={(val) => setMovementForm({ ...movementForm, movementDateUtc: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="SBC Anterior ($)"
                type="number"
                step="0.01"
                value={movementForm.previousBaseContributionSalarySbc}
                onChange={(val) =>
                  setMovementForm({ ...movementForm, previousBaseContributionSalarySbc: parseFloat(val) || 0 })
                }
              />
              <VortexInput
                label="Nuevo SBC ($)"
                type="number"
                step="0.01"
                required
                value={movementForm.newBaseContributionSalarySbc}
                onChange={(val) =>
                  setMovementForm({ ...movementForm, newBaseContributionSalarySbc: parseFloat(val) || 0 })
                }
              />
            </div>

            {movementForm.movementType === 2 && (
              <VortexInput
                label="Causa de Baja LFT"
                placeholder={t('Ej. Separación voluntaria / Término contrato')}
                value={movementForm.separationCauseDescription || ''}
                onChange={(val) => setMovementForm({ ...movementForm, separationCauseDescription: val })}
              />
            )}

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowMovementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                
                {t('Registrar Movimiento')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDisabilityModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisabilityModal(false)}
          title={<>Registrar Certificado de Incapacidad Médica IMSS</>}
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleRegisterDisability} className="space-y-4">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Folio Certificado (AU/ST)"
                required
                value={disabilityForm.certificateFolio}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, certificateFolio: val })}
              />
              <VortexSelect
                label="Rama Incapacidad"
                value={disabilityForm.disabilityBranch}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, disabilityBranch: parseInt(val) || 1 })}
                options={[
                  { value: 1, label: '1 - Riesgo de Trabajo (RT)' },
                  { value: 2, label: '2 - Enfermedad General (EG)' },
                  { value: 3, label: '3 - Maternidad Prenatal' },
                  { value: 4, label: '4 - Maternidad Postnatal' },
                  { value: 5, label: '5 - Accidente en Trayecto' },
                ]}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label="Días Autorizados"
                type="number"
                min="1"
                required
                value={disabilityForm.authorizedDaysCount}
                onChange={(val) =>
                  setDisabilityForm({ ...disabilityForm, authorizedDaysCount: parseInt(val) || 1 })
                }
              />
              <VortexInput
                label={t('Fecha Inicio')}
                type="date"
                required
                value={disabilityForm.startDateUtc}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, startDateUtc: val })}
              />
              <VortexInput
                label={t('Fecha Fin')}
                type="date"
                required
                value={disabilityForm.endDateUtc}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, endDateUtc: val })}
              />
            </div>

            <VortexInput
              label="Médico Tratante y Cédula"
              required
              value={disabilityForm.attendingDoctorName}
              onChange={(val) => setDisabilityForm({ ...disabilityForm, attendingDoctorName: val })}
            />

            <VortexTextarea
              label="Diagnóstico Resumido"
              rows={2}
              value={disabilityForm.diagnosisSummary || ''}
              onChange={(val) => setDisabilityForm({ ...disabilityForm, diagnosisSummary: val })}
            />

            <div className="flex justify-end gap-3 border-t pt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowDisabilityModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
                loading={loading} disabled={loading}
              >
                Registrar Incapacidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
