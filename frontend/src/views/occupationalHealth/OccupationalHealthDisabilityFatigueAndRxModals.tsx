import React from 'react';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  VortexButton,
  VortexCheckbox,
  VortexInput,
  VortexModal,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import type {
  OccupationalDisabilityRecordDto,
  CreateOccupationalDisabilityDto,
  AuthorizeDisabilityDto,
  CreateFatigueAssessmentDto,
  CreateConsultationPrescriptionDto,
  DisabilityType,
} from '../../types/modular-engine';

interface OccupationalHealthDisabilityFatigueAndRxModalsProps {
  showDisabilityModal: boolean;
  setShowDisabilityModal: (val: boolean) => void;
  disabilityForm: CreateOccupationalDisabilityDto;
  setDisabilityForm: React.Dispatch<React.SetStateAction<CreateOccupationalDisabilityDto>>;
  handleCreateDisability: (e: React.FormEvent) => Promise<void>;
  showAuthModal: boolean;
  setShowAuthModal: (val: boolean) => void;
  selectedDisability: OccupationalDisabilityRecordDto | null;
  authForm: AuthorizeDisabilityDto;
  setAuthForm: React.Dispatch<React.SetStateAction<AuthorizeDisabilityDto>>;
  handleAuthorizeDisability: (e: React.FormEvent) => Promise<void>;
  showFatigueModal: boolean;
  setShowFatigueModal: (val: boolean) => void;
  fatigueForm: CreateFatigueAssessmentDto;
  setFatigueForm: React.Dispatch<React.SetStateAction<CreateFatigueAssessmentDto>>;
  handleCreateFatigue: (e: React.FormEvent) => Promise<void>;
  showPrescriptionModal: boolean;
  setShowPrescriptionModal: (val: boolean) => void;
  prescriptionForm: CreateConsultationPrescriptionDto;
  setPrescriptionForm: React.Dispatch<React.SetStateAction<CreateConsultationPrescriptionDto>>;
  handleCreatePrescription: (e: React.FormEvent) => Promise<void>;
}

export const OccupationalHealthDisabilityFatigueAndRxModals: React.FC<
  OccupationalHealthDisabilityFatigueAndRxModalsProps
> = ({
  showDisabilityModal,
  setShowDisabilityModal,
  disabilityForm,
  setDisabilityForm,
  handleCreateDisability,
  showAuthModal,
  setShowAuthModal,
  selectedDisability,
  authForm,
  setAuthForm,
  handleAuthorizeDisability,
  showFatigueModal,
  setShowFatigueModal,
  fatigueForm,
  setFatigueForm,
  handleCreateFatigue,
  showPrescriptionModal,
  setShowPrescriptionModal,
  prescriptionForm,
  setPrescriptionForm,
  handleCreatePrescription,
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const sessionAuthorizer = formatSessionAuthorizer(user);

  React.useEffect(() => {
    if (sessionAuthorizer && authForm.authorizedByHrUser !== sessionAuthorizer) {
      setAuthForm({ ...authForm, authorizedByHrUser: sessionAuthorizer });
    }
  }, [sessionAuthorizer, authForm.authorizedByHrUser]);

  return (
    <>
      {showDisabilityModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDisabilityModal(false)}
          title="Registrar Incapacidad IMSS"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateDisability} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Folio Oficial IMSS"
                required
                value={disabilityForm.imssFolio}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, imssFolio: val })}
              />
              <VortexInput
                label="Nombre del Empleado"
                required
                value={disabilityForm.employeeFullName}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, employeeFullName: val })}
              />
              <VortexSelect
                label="Tipo de Incapacidad"
                value={disabilityForm.disabilityType}
                onChange={(val) =>
                  setDisabilityForm({ ...disabilityForm, disabilityType: val as DisabilityType })
                }
                options={[
                  { value: 'WorkAccidentST7', label: 'Riesgo de Trabajo - Accidente (ST-7)' },
                  { value: 'CommuteAccident', label: 'Accidente en Trayecto' },
                  { value: 'OccupationalDiseaseST9', label: 'Enfermedad de Trabajo (ST-9)' },
                  { value: 'GeneralIllness', label: 'Enfermedad General' },
                  { value: 'MaternityLeave', label: 'Maternidad' },
                ]}
              />
              <VortexInput
                label="Días Autorizados"
                type="number"
                required
                value={disabilityForm.authorizedDays}
                onChange={(val) =>
                  setDisabilityForm({ ...disabilityForm, authorizedDays: Number(val) })
                }
              />
              <VortexInput
                label={t('Fecha de Inicio')}
                type="date"
                required
                value={disabilityForm.startDate}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, startDate: val })}
              />
              <VortexInput
                label="Fecha de Término"
                type="date"
                required
                value={disabilityForm.endDate}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, endDate: val })}
              />
              <VortexInput
                label="Clínica IMSS"
                required
                value={disabilityForm.imssClinicNumber}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, imssClinicNumber: val })}
              />
              <VortexInput
                label="Médico Tratante"
                required
                value={disabilityForm.treatingDoctorName}
                onChange={(val) => setDisabilityForm({ ...disabilityForm, treatingDoctorName: val })}
              />
            </div>

            <VortexInput
              label="Diagnóstico CIE-10"
              required
              value={disabilityForm.medicalDiagnosisCie10}
              onChange={(val) => setDisabilityForm({ ...disabilityForm, medicalDiagnosisCie10: val })}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowDisabilityModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Incapacidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAuthModal && selectedDisability && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAuthModal(false)}
          title={`Dictaminar Incapacidad ${selectedDisability.imssFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAuthorizeDisability} className="space-y-4">
            <VortexInput
              label="Usuario de Recursos Humanos"
              required
              readOnly
              disabled
              value={sessionAuthorizer}
            />

            <VortexSelect
              label="Resolución"
              value={authForm.approve ? 'true' : 'false'}
              onChange={(val) => setAuthForm({ ...authForm, approve: val === 'true' })}
              options={[
                { value: 'true', label: 'Aprobar y Registrar en Nómina' },
                { value: 'false', label: 'Rechazar / Objetar' },
              ]}
            />

            <VortexTextarea
              label="Notas / Motivo"
              rows={2}
              value={authForm.rejectionNotes}
              onChange={(val) => setAuthForm({ ...authForm, rejectionNotes: val })}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowAuthModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Resolución
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showFatigueModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowFatigueModal(false)}
          title={t('Filtro Médico Pre-Despacho Horas de Servicio')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateFatigue} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label={t('Operador')}
                required
                value={fatigueForm.employeeFullName}
                onChange={(val) => setFatigueForm({ ...fatigueForm, employeeFullName: val })}
              />
              <VortexInput
                label={t('Unidad Económica')}
                required
                value={fatigueForm.vehicleEconomicNumber}
                onChange={(val) => setFatigueForm({ ...fatigueForm, vehicleEconomicNumber: val })}
              />
              <VortexInput
                label="Horas Descanso Previo (Mín 8h)"
                type="number"
                step="0.5"
                required
                value={fatigueForm.consecutiveRestHours}
                onChange={(val) =>
                  setFatigueForm({ ...fatigueForm, consecutiveRestHours: Number(val) })
                }
              />
              <VortexInput
                label="Horas Conducción en 24h (Máx 14h)"
                type="number"
                step="0.5"
                required
                value={fatigueForm.accumulatedDrivingHoursLast24}
                onChange={(val) =>
                  setFatigueForm({ ...fatigueForm, accumulatedDrivingHoursLast24: Number(val) })
                }
              />
              <VortexInput
                label="Alcoholímetro en Aliento (mg/L)"
                type="number"
                step="0.0001"
                required
                value={fatigueForm.breathAlcoholReading}
                onChange={(val) =>
                  setFatigueForm({ ...fatigueForm, breathAlcoholReading: Number(val) })
                }
              />
              <VortexInput
                label="Escala de Fatiga (0 a 10)"
                type="number"
                min="0"
                max="10"
                required
                value={fatigueForm.fatigueScore}
                onChange={(val) => setFatigueForm({ ...fatigueForm, fatigueScore: Number(val) })}
              />
              <VortexInput
                label="P. Sistólica (mmHg)"
                type="number"
                required
                value={fatigueForm.systolicBp}
                onChange={(val) => setFatigueForm({ ...fatigueForm, systolicBp: Number(val) })}
              />
              <VortexInput
                label="Inspector / Médico de Patio"
                required
                value={fatigueForm.inspectorOrDoctorName}
                onChange={(val) => setFatigueForm({ ...fatigueForm, inspectorOrDoctorName: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowFatigueModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Evaluar y Emitir Pase
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showPrescriptionModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowPrescriptionModal(false)}
          title={t('Consulta Médica y Receta de Planta')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreatePrescription} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Paciente / Empleado"
                required
                value={prescriptionForm.employeeFullName}
                onChange={(val) =>
                  setPrescriptionForm({ ...prescriptionForm, employeeFullName: val })
                }
              />
              <VortexInput
                label="Días de Reposo Otorgados"
                type="number"
                min="0"
                required
                value={prescriptionForm.restDaysGiven}
                onChange={(val) =>
                  setPrescriptionForm({ ...prescriptionForm, restDaysGiven: Number(val) })
                }
              />
              <VortexInput
                label="Médico Tratante"
                required
                value={prescriptionForm.treatingDoctorName}
                onChange={(val) =>
                  setPrescriptionForm({ ...prescriptionForm, treatingDoctorName: val })
                }
              />
              <VortexInput
                label="Cédula Profesional"
                required
                value={prescriptionForm.doctorLicenseNumber}
                onChange={(val) =>
                  setPrescriptionForm({ ...prescriptionForm, doctorLicenseNumber: val })
                }
              />
            </div>

            <VortexInput
              label="Motivo de Consulta"
              required
              value={prescriptionForm.chiefComplaint}
              onChange={(val) => setPrescriptionForm({ ...prescriptionForm, chiefComplaint: val })}
            />

            <VortexInput
              label="Diagnóstico CIE-10"
              required
              value={prescriptionForm.diagnosisCie10}
              onChange={(val) => setPrescriptionForm({ ...prescriptionForm, diagnosisCie10: val })}
            />

            <VortexTextarea
              label="Medicamentos Prescritos"
              rows={2}
              required
              value={prescriptionForm.prescribedMedications}
              onChange={(val) =>
                setPrescriptionForm({ ...prescriptionForm, prescribedMedications: val })
              }
            />

            <VortexCheckbox
              label="Medicamento con riesgo de somnolencia (invalida conducción durante tratamiento)"
              checked={prescriptionForm.isSedativeDrowsinessRisk}
              onChange={(checked) =>
                setPrescriptionForm({ ...prescriptionForm, isSedativeDrowsinessRisk: checked })
              }
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowPrescriptionModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Prescripción
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
