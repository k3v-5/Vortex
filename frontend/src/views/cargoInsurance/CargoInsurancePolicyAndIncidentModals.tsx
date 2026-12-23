import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea, useVortexI18n,
} from '../../components/vortex';
import {
  CreateVehicleCargoInsurancePolicyDto,
  CreateAccidentSiniestroRecordDto,
  RegisterAdjusterAssessmentDto,
} from '../../types/modular-engine';

interface PolicyAndIncidentModalsProps {
  isPolicyModalOpen: boolean;
  setIsPolicyModalOpen: (open: boolean) => void;
  newPolicy: CreateVehicleCargoInsurancePolicyDto;
  setNewPolicy: React.Dispatch<React.SetStateAction<CreateVehicleCargoInsurancePolicyDto>>;
  handleCreatePolicy: () => void;

  isSiniestroModalOpen: boolean;
  setIsSiniestroModalOpen: (open: boolean) => void;
  newSiniestro: CreateAccidentSiniestroRecordDto;
  setNewSiniestro: React.Dispatch<React.SetStateAction<CreateAccidentSiniestroRecordDto>>;
  handleCreateSiniestro: () => void;

  isAssessmentModalOpen: boolean;
  setIsAssessmentModalOpen: (open: boolean) => void;
  selectedSiniestroId: number | null;
  newAssessment: RegisterAdjusterAssessmentDto;
  setNewAssessment: React.Dispatch<React.SetStateAction<RegisterAdjusterAssessmentDto>>;
  handleRegisterAssessment: () => void;

  loading: boolean;
}

export const CargoInsurancePolicyAndIncidentModals: React.FC<PolicyAndIncidentModalsProps> = ({
  isPolicyModalOpen,
  setIsPolicyModalOpen,
  newPolicy,
  setNewPolicy,
  handleCreatePolicy,
  isSiniestroModalOpen,
  setIsSiniestroModalOpen,
  newSiniestro,
  setNewSiniestro,
  handleCreateSiniestro,
  isAssessmentModalOpen,
  setIsAssessmentModalOpen,
  selectedSiniestroId,
  newAssessment,
  setNewAssessment,
  handleRegisterAssessment,
  loading,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {isPolicyModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsPolicyModalOpen(false)}
          title="Registrar Póliza de Seguro de Flota y Carga"
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setIsPolicyModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={handleCreatePolicy}
              >
                
                {t('Guardar Póliza')}
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Folio / Número de Póliza"
                required
                value={newPolicy.policyFolio}
                onChange={(val) => setNewPolicy({ ...newPolicy, policyFolio: val })}
              />
              <VortexInput
                label={t('Compañía Aseguradora')}
                required
                value={newPolicy.insuranceCarrierName}
                onChange={(val) => setNewPolicy({ ...newPolicy, insuranceCarrierName: val })}
              />
              <VortexSelect
                label="Tipo de Cobertura"
                value={newPolicy.policyType}
                onChange={(val) => setNewPolicy({ ...newPolicy, policyType: val })}
                options={[
                  { value: 'VEHICULO_AMPLIA', label: 'Vehículo Amplia (SICT)' },
                  { value: 'CROSS_BORDER_DOT', label: 'Cross-Border DOT FMCSA (All-Risk)' },
                  { value: 'RESPONSABILIDAD_CIVIL_SICT', label: 'Responsabilidad Civil Daños a Terceros' },
                ]}
              />
              <VortexInput
                label="No. Económico Tractocamión"
                value={newPolicy.unitEconomicNumber || ''}
                onChange={(val) => setNewPolicy({ ...newPolicy, unitEconomicNumber: val })}
              />
              <VortexInput
                label="Suma Asegurada ($ MXN)"
                type="number"
                required
                value={String(newPolicy.insuredSumAmount)}
                onChange={(val) => setNewPolicy({ ...newPolicy, insuredSumAmount: Number(val) })}
              />
              <VortexInput
                label="Prima Anual ($ MXN)"
                type="number"
                required
                value={String(newPolicy.annualPremiumAmount)}
                onChange={(val) => setNewPolicy({ ...newPolicy, annualPremiumAmount: Number(val) })}
              />
              <VortexInput
                label="Deducible Daños Materiales (%)"
                type="number"
                value={String(newPolicy.deductiveMaterialDamagePercent)}
                onChange={(val) => setNewPolicy({ ...newPolicy, deductiveMaterialDamagePercent: Number(val) })}
              />
              <VortexInput
                label="Deducible Robo y Carga (%)"
                type="number"
                value={String(newPolicy.deductiveCargoPercent)}
                onChange={(val) => setNewPolicy({ ...newPolicy, deductiveCargoPercent: Number(val) })}
              />
            </div>
          </div>
        </VortexModal>
      )}

      {isSiniestroModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsSiniestroModalOpen(false)}
          title="Reporte de Siniestro Vial en Carretera"
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setIsSiniestroModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={handleCreateSiniestro}
              >
                Generar Reporte
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="No. Reporte Cabina Aseguradora"
                required
                value={newSiniestro.insuranceReportNumber}
                onChange={(val) => setNewSiniestro({ ...newSiniestro, insuranceReportNumber: val })}
              />
              <VortexSelect
                label="Tipo de Siniestro"
                value={newSiniestro.siniestroType}
                onChange={(val) => setNewSiniestro({ ...newSiniestro, siniestroType: val })}
                options={[
                  { value: 'COLISION', label: 'Colisión por Alcance / Costado' },
                  { value: 'VOLCADURA', label: 'Volcadura' },
                  { value: 'SALIDA_CAMINO', label: 'Salida de Camino' },
                  { value: 'ROBO_CARGA', label: 'Robo de Carga' },
                  { value: 'ROBO_UNIDAD', label: 'Robo de Unidad Completa' },
                ]}
              />
              <VortexInput
                label={t('No. Económico Unidad')}
                required
                value={newSiniestro.unitEconomicNumber}
                onChange={(val) => setNewSiniestro({ ...newSiniestro, unitEconomicNumber: val })}
              />
              <VortexInput
                label={t('Nombre del Operador')}
                required
                value={newSiniestro.operatorName}
                onChange={(val) => setNewSiniestro({ ...newSiniestro, operatorName: val })}
              />
              <div className="col-span-2">
                <VortexInput
                  label="Ubicación Carretera / Tramo"
                  required
                  value={newSiniestro.highwayLocationDescription}
                  onChange={(val) => setNewSiniestro({ ...newSiniestro, highwayLocationDescription: val })}
                />
              </div>
              <div className="col-span-2">
                <VortexTextarea
                  label="Declaración del Operador"
                  rows={2}
                  value={newSiniestro.driverDeclarationStatement}
                  onChange={(val) => setNewSiniestro({ ...newSiniestro, driverDeclarationStatement: val })}
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}

      {isAssessmentModalOpen && (
        <VortexModal
          isOpen={true}
          onClose={() => setIsAssessmentModalOpen(false)}
          title={`Dictamen Pericial y Valuación del Ajustador ${selectedSiniestroId ? `(Siniestro #${selectedSiniestroId})` : ''}`}
          maxWidthClass="max-w-2xl"
          footer={
            <div className="flex justify-end gap-3">
              <VortexButton
                variant="secondary"
                onClick={() => setIsAssessmentModalOpen(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                loading={loading}
                onClick={handleRegisterAssessment}
              >
                Registrar Dictamen
              </VortexButton>
            </div>
          }
        >
          <div className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Nombre Completo del Ajustador"
                required
                value={newAssessment.adjusterFullName}
                onChange={(val) => setNewAssessment({ ...newAssessment, adjusterFullName: val })}
              />
              <VortexInput
                label={t('Compañía Aseguradora')}
                required
                value={newAssessment.insuranceCompanyName}
                onChange={(val) => setNewAssessment({ ...newAssessment, insuranceCompanyName: val })}
              />
              <VortexSelect
                label="Veredicto de Responsabilidad"
                value={newAssessment.responsibilityVerdict}
                onChange={(val) => setNewAssessment({ ...newAssessment, responsibilityVerdict: val })}
                options={[
                  { value: 'TERCERO_RESPONSABLE', label: 'Tercero Responsable (100% Tercero Paga)' },
                  { value: 'EMPRESA_RESPONSABLE', label: 'Empresa Responsable (Aplica Deducible)' },
                  { value: 'CORRESPONSABILIDAD', label: 'Corresponsabilidad (50% / 50%)' },
                ]}
              />
              <VortexInput
                label="Costo Estimado Reparación ($ MXN)"
                type="number"
                required
                value={String(newAssessment.estimatedTractorRepairCost)}
                onChange={(val) => setNewAssessment({ ...newAssessment, estimatedTractorRepairCost: Number(val) })}
              />
              <VortexInput
                label="Taller de Reparación Asignado"
                value={newAssessment.assignedWorkshopName}
                onChange={(val) => setNewAssessment({ ...newAssessment, assignedWorkshopName: val })}
              />
              <VortexInput
                label="Folio Convenio / Acta Guardia Nacional"
                value={newAssessment.settlementAgreementNumber}
                onChange={(val) => setNewAssessment({ ...newAssessment, settlementAgreementNumber: val })}
              />
              <div className="col-span-2">
                <VortexTextarea
                  label="Observaciones Técnicas del Dictamen"
                  rows={2}
                  value={newAssessment.assessmentNotes}
                  onChange={(val) => setNewAssessment({ ...newAssessment, assessmentNotes: val })}
                />
              </div>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
};
