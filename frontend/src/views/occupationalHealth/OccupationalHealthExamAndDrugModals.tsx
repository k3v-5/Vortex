import React from 'react';
import {
  VortexButton,
  VortexCheckbox,
  VortexInput,
  VortexModal,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import type {
  DriverMedicalExamDto,
  CreateDriverMedicalExamDto,
  AddMedicalExamCriterionDto,
  CreateDrugAlcoholTestDto,
  MedicalExamType,
  DrugAlcoholTestReason,
  DrugTestType,
  DrugTestResultStatus,
} from '../../types/modular-engine';

interface OccupationalHealthExamAndDrugModalsProps {
  showExamModal: boolean;
  setShowExamModal: (val: boolean) => void;
  examForm: CreateDriverMedicalExamDto;
  setExamForm: React.Dispatch<React.SetStateAction<CreateDriverMedicalExamDto>>;
  handleCreateExam: (e: React.FormEvent) => Promise<void>;
  showCriterionModal: boolean;
  setShowCriterionModal: (val: boolean) => void;
  selectedExam: DriverMedicalExamDto | null;
  criterionForm: AddMedicalExamCriterionDto;
  setCriterionForm: React.Dispatch<React.SetStateAction<AddMedicalExamCriterionDto>>;
  handleAddCriterion: (e: React.FormEvent) => Promise<void>;
  showDrugModal: boolean;
  setShowDrugModal: (val: boolean) => void;
  drugForm: CreateDrugAlcoholTestDto;
  setDrugForm: React.Dispatch<React.SetStateAction<CreateDrugAlcoholTestDto>>;
  handleCreateDrugTest: (e: React.FormEvent) => Promise<void>;
}

export const OccupationalHealthExamAndDrugModals: React.FC<
  OccupationalHealthExamAndDrugModalsProps
> = ({
  showExamModal,
  setShowExamModal,
  examForm,
  setExamForm,
  handleCreateExam,
  showCriterionModal,
  setShowCriterionModal,
  selectedExam,
  criterionForm,
  setCriterionForm,
  handleAddCriterion,
  showDrugModal,
  setShowDrugModal,
  drugForm,
  setDrugForm,
  handleCreateDrugTest,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showExamModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowExamModal(false)}
          title="Nuevo Examen Médico Psicofísico"
          maxWidthClass="max-w-2xl"
        >
          <form onSubmit={handleCreateExam} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Completo del Operador"
                required
                value={examForm.employeeFullName}
                onChange={(val) => setExamForm({ ...examForm, employeeFullName: val })}
              />
              <VortexInput
                label="RFC Oficial"
                required
                value={examForm.employeeRfc}
                onChange={(val) => setExamForm({ ...examForm, employeeRfc: val })}
              />
              <VortexInput
                label="CURP"
                required
                value={examForm.employeeCurp}
                onChange={(val) => setExamForm({ ...examForm, employeeCurp: val })}
              />
              <VortexSelect
                label="Tipo de Examen"
                value={examForm.examType}
                onChange={(val) => setExamForm({ ...examForm, examType: val as MedicalExamType })}
                options={[
                  { value: 'AnnualPeriodicSct', label: 'Periódico Anual SCT / Horas de Servicio' },
                  { value: 'PreEmployment', label: 'Ingreso / Pre-Empleo' },
                  { value: 'PreTripFitnessGate', label: 'Filtro Médico Pre-Viaje' },
                  { value: 'PostAccidentReturn', label: 'Reincorporación Post-Accidente' },
                ]}
              />
              <VortexInput
                label="Presión Sistólica (mmHg)"
                type="number"
                required
                value={examForm.systolicBloodPressure}
                onChange={(val) => setExamForm({ ...examForm, systolicBloodPressure: Number(val) })}
              />
              <VortexInput
                label="Presión Diastólica (mmHg)"
                type="number"
                required
                value={examForm.diastolicBloodPressure}
                onChange={(val) => setExamForm({ ...examForm, diastolicBloodPressure: Number(val) })}
              />
              <VortexInput
                label="Peso (kg)"
                type="number"
                step="0.1"
                required
                value={examForm.weightKg}
                onChange={(val) => setExamForm({ ...examForm, weightKg: Number(val) })}
              />
              <VortexInput
                label="Estatura (cm)"
                type="number"
                step="0.5"
                required
                value={examForm.heightCm}
                onChange={(val) => setExamForm({ ...examForm, heightCm: Number(val) })}
              />
              <VortexInput
                label="Médico Examinador"
                required
                value={examForm.examiningPhysicianName}
                onChange={(val) => setExamForm({ ...examForm, examiningPhysicianName: val })}
              />
              <VortexInput
                label="Cédula Profesional"
                required
                value={examForm.physicianProfessionalLicense}
                onChange={(val) =>
                  setExamForm({ ...examForm, physicianProfessionalLicense: val })
                }
              />
            </div>

            <VortexCheckbox
              label="Requiere anteojos o lentes correctivos para conducir"
              checked={examForm.correctiveLensesRequired}
              onChange={(checked) =>
                setExamForm({ ...examForm, correctiveLensesRequired: checked })
              }
            />

            <VortexTextarea
              label="Observaciones Clínicas"
              rows={2}
              value={examForm.clinicalObservations}
              onChange={(val) => setExamForm({ ...examForm, clinicalObservations: val })}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowExamModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar y Dictaminar
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showCriterionModal && selectedExam && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowCriterionModal(false)}
          title={`Agregar Criterio a ${selectedExam.examFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleAddCriterion} className="space-y-4">
            <VortexSelect
              label="Categoría Clínica"
              value={criterionForm.categoryName}
              onChange={(val) => setCriterionForm({ ...criterionForm, categoryName: val })}
              options={[
                { value: 'Aparato Cardiovascular', label: 'Aparato Cardiovascular' },
                { value: 'Aparato Respiratorio', label: 'Aparato Respiratorio' },
                { value: 'Sistema Nervioso', label: 'Sistema Nervioso' },
                { value: 'Agudeza Visual', label: 'Agudeza Visual' },
                { value: 'Audiometría', label: 'Audiometría' },
                { value: 'Aparato Osteomuscular', label: 'Aparato Osteomuscular' },
              ]}
            />

            <VortexInput
              label="Nombre del Criterio"
              required
              value={criterionForm.criterionName}
              onChange={(val) => setCriterionForm({ ...criterionForm, criterionName: val })}
            />

            <VortexCheckbox
              label="Resultado Normal / Dentro de Parámetros"
              checked={criterionForm.isNormal}
              onChange={(checked) => setCriterionForm({ ...criterionForm, isNormal: checked })}
            />

            <VortexTextarea
              label="Notas del Hallazgo"
              rows={2}
              value={criterionForm.findingNotes}
              onChange={(val) => setCriterionForm({ ...criterionForm, findingNotes: val })}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowCriterionModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Agregar Criterio
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showDrugModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowDrugModal(false)}
          title="Registrar Prueba Toxicológica / Antidoping"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateDrugTest} className="space-y-4">
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <VortexInput
                label="Operador Evaluado"
                required
                value={drugForm.employeeFullName}
                onChange={(val) => setDrugForm({ ...drugForm, employeeFullName: val })}
              />
              <VortexSelect
                label="Motivo de Examen"
                value={drugForm.reason}
                onChange={(val) =>
                  setDrugForm({ ...drugForm, reason: val as DrugAlcoholTestReason })
                }
                options={[
                  { value: 'RandomPeriodic', label: 'Aleatorio Periódico' },
                  { value: 'PreEmployment', label: 'Ingreso / Pre-Empleo' },
                  { value: 'PostAccidentMandatory', label: 'Obligatorio Post-Accidente' },
                  { value: 'ReasonableSuspicion', label: 'Sospecha Razonable' },
                ]}
              />
              <VortexSelect
                label="Tipo de Panel"
                value={drugForm.testType}
                onChange={(val) => setDrugForm({ ...drugForm, testType: val as DrugTestType })}
                options={[
                  { value: 'DrugUrinePanel5Sct', label: 'Panel 5 Reactivos SCT' },
                  { value: 'DrugUrinePanel10Dot', label: 'Panel 10 Reactivos DOT FMCSA' },
                  { value: 'BreathalyzerAlcohol', label: 'Alcoholímetro en Aliento' },
                ]}
              />
              <VortexInput
                label="Alcohol Aliento (mg/L)"
                type="number"
                step="0.0001"
                required
                value={drugForm.breathAlcoholLevel}
                onChange={(val) =>
                  setDrugForm({ ...drugForm, breathAlcoholLevel: Number(val) })
                }
              />
              <VortexInput
                label="Laboratorio Certificado"
                required
                value={drugForm.certifiedLaboratoryName}
                onChange={(val) => setDrugForm({ ...drugForm, certifiedLaboratoryName: val })}
              />
              <VortexInput
                label="Cadena de Custodia"
                required
                value={drugForm.chainOfCustodyFolio}
                onChange={(val) => setDrugForm({ ...drugForm, chainOfCustodyFolio: val })}
              />
              <VortexInput
                label="Médico Revisor (MRO)"
                required
                value={drugForm.medicalReviewOfficerName}
                onChange={(val) => setDrugForm({ ...drugForm, medicalReviewOfficerName: val })}
              />
              <VortexSelect
                label="Resultado"
                value={drugForm.resultStatus}
                onChange={(val) =>
                  setDrugForm({ ...drugForm, resultStatus: val as DrugTestResultStatus })
                }
                options={[
                  { value: 'NegativeClean', label: 'Negativo / Limpio' },
                  { value: 'PositiveConfirmed', label: 'Positivo Confirmado' },
                ]}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderStrong)]">
              <VortexButton variant="secondary" onClick={() => setShowDrugModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Prueba
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
