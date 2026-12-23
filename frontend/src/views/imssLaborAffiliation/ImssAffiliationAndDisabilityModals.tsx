import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox, useVortexI18n,
} from '../../components/vortex';
import {
  EmployeeMedicalDisabilityDto,
  CreateImssAffiliationMovementRequest,
  CreateMedicalDisabilityRequest,
} from '../../types/modular-engine';

interface ImssAffiliationAndDisabilityModalsProps {
  isMovementModalOpen: boolean;
  setIsMovementModalOpen: (open: boolean) => void;
  movementForm: CreateImssAffiliationMovementRequest;
  setMovementForm: React.Dispatch<React.SetStateAction<CreateImssAffiliationMovementRequest>>;
  handleCreateMovement: (e: React.FormEvent) => void;

  isDisabilityModalOpen: boolean;
  setIsDisabilityModalOpen: (open: boolean) => void;
  disabilityForm: CreateMedicalDisabilityRequest;
  setDisabilityForm: React.Dispatch<React.SetStateAction<CreateMedicalDisabilityRequest>>;
  handleCreateDisability: (e: React.FormEvent) => void;

  isAuditModalOpen: boolean;
  setIsAuditModalOpen: (open: boolean) => void;
  selectedDisability: EmployeeMedicalDisabilityDto | null;
  handleAuditDisability: (isApproved: boolean, hasSt7: boolean) => void;
}

export function ImssAffiliationAndDisabilityModals({
  isMovementModalOpen,
  setIsMovementModalOpen,
  movementForm,
  setMovementForm,
  handleCreateMovement,
  isDisabilityModalOpen,
  setIsDisabilityModalOpen,
  disabilityForm,
  setDisabilityForm,
  handleCreateDisability,
  isAuditModalOpen,
  setIsAuditModalOpen,
  selectedDisability,
  handleAuditDisability,
}: ImssAffiliationAndDisabilityModalsProps) {
  const { t } = useVortexI18n();
  return (
    <>
      {isMovementModalOpen && (
        <VortexModal
          isOpen={isMovementModalOpen}
          onClose={() => setIsMovementModalOpen(false)}
          title="Registrar Movimiento Afiliatorio ante el IMSS"
        >
          <form onSubmit={handleCreateMovement} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Código Trabajador</label>
                <VortexInput
                  required
                  value={movementForm.employeeCode}
                  onChange={(val) => setMovementForm({ ...movementForm, employeeCode: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Nombre Completo')}</label>
                <VortexInput
                  required
                  value={movementForm.employeeFullName}
                  onChange={(val) => setMovementForm({ ...movementForm, employeeFullName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">NSS (11 Dígitos)</label>
                <VortexInput
                  required
                  maxLength={11}
                  value={movementForm.nss}
                  onChange={(val) => setMovementForm({ ...movementForm, nss: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">CURP</label>
                <VortexInput
                  required
                  maxLength={18}
                  value={movementForm.curp}
                  onChange={(val) => setMovementForm({ ...movementForm, curp: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('RFC')}</label>
                <VortexInput
                  required
                  maxLength={13}
                  value={movementForm.rfc}
                  onChange={(val) => setMovementForm({ ...movementForm, rfc: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Tipo de Movimiento')}</label>
                <VortexSelect
                  value={movementForm.movementType}
                  onChange={(val) => setMovementForm({ ...movementForm, movementType: String(val) })}
                  options={[
                    { value: 'ALTA', label: 'Alta' },
                    { value: 'REINGRESO', label: 'Reingreso' },
                    { value: 'MODIFICACION_SALARIO', label: 'Modificación Salario' },
                    { value: 'BAJA', label: 'Baja' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Salario Diario Base ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(movementForm.baseSalary)}
                  onChange={(val) => setMovementForm({ ...movementForm, baseSalary: parseFloat(val) || 0 })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Salario Diario Integrado ($)</label>
                <VortexInput
                  type="number"
                  step="0.01"
                  required
                  value={String(movementForm.dailyIntegratedSalary)}
                  onChange={(val) => setMovementForm({ ...movementForm, dailyIntegratedSalary: parseFloat(val) || 0 })}
                />
              </div>
            </div>

            <div>
              <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Registro Patronal IMSS</label>
              <VortexInput
                required
                value={movementForm.employerRegistration}
                onChange={(val) => setMovementForm({ ...movementForm, employerRegistration: val })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setIsMovementModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                
                {t('Guardar Movimiento')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isDisabilityModalOpen && (
        <VortexModal
          isOpen={isDisabilityModalOpen}
          onClose={() => setIsDisabilityModalOpen(false)}
          title="Registrar Certificado de Incapacidad Médica IMSS"
        >
          <form onSubmit={handleCreateDisability} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Folio Certificado IMSS</label>
                <VortexInput
                  required
                  value={disabilityForm.certificateFolio}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, certificateFolio: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">{t('Trabajador')}</label>
                <VortexInput
                  required
                  value={disabilityForm.employeeFullName}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, employeeFullName: val })}
                />
              </div>
            </div>

            <div className="grid grid-cols-3 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Rama Incapacidad</label>
                <VortexSelect
                  value={disabilityForm.disabilityBranch}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, disabilityBranch: String(val) })}
                  options={[
                    { value: 'ENFERMEDAD_GENERAL', label: 'Enfermedad General' },
                    { value: 'RIESGO_TRABAJO', label: 'Riesgo de Trabajo' },
                    { value: 'TRAYECTO', label: 'Accidente en Trayecto' },
                    { value: 'MATERNIDAD', label: 'Maternidad' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Tipo Incapacidad</label>
                <VortexSelect
                  value={disabilityForm.disabilityType}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, disabilityType: String(val) })}
                  options={[
                    { value: 'INICIAL', label: 'Inicial' },
                    { value: 'SUBSECUENTE', label: 'Subsecuente' },
                    { value: 'ALTA_MEDICA', label: 'Alta Médica' },
                    { value: 'RECAIDA', label: 'Recaída' },
                  ]}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Días Subsidiados</label>
                <VortexInput
                  type="number"
                  min="1"
                  required
                  value={String(disabilityForm.daysSubsidized)}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, daysSubsidized: parseInt(val) || 1 })}
                />
              </div>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Clínica / UMF IMSS</label>
                <VortexInput
                  required
                  value={disabilityForm.medicalUnit}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, medicalUnit: val })}
                />
              </div>
              <div>
                <label className="block text-xs font-medium text-[var(--vtx-textSecondary)] mb-1">Cédula Médico</label>
                <VortexInput
                  value={disabilityForm.doctorLicense ?? ''}
                  onChange={(val) => setDisabilityForm({ ...disabilityForm, doctorLicense: val })}
                />
              </div>
            </div>

            <div className="pt-2">
              <VortexCheckbox
                checked={disabilityForm.isSt7Approved}
                onChange={(checked) => setDisabilityForm({ ...disabilityForm, isSt7Approved: checked })}
                label="Cuenta con dictamen oficial ST-7 de riesgo de trabajo calificado por el IMSS"
              />
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" onClick={() => setIsDisabilityModalOpen(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Registrar Incapacidad
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {isAuditModalOpen && selectedDisability && (
        <VortexModal
          isOpen={isAuditModalOpen}
          onClose={() => setIsAuditModalOpen(false)}
          title={`Auditoría de Incapacidad: ${selectedDisability.certificateFolio}`}
        >
          <div className="space-y-4">
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-md space-y-2 text-sm">
              <div><span className="text-[var(--vtx-textMuted)]">Trabajador:</span> <strong className="text-[var(--vtx-textPrimary)]">{selectedDisability.employeeFullName}</strong></div>
              <div><span className="text-[var(--vtx-textMuted)]">Rama:</span> <span className="text-[var(--vtx-semanticCryoText)]">{selectedDisability.disabilityBranch}</span></div>
              <div><span className="text-[var(--vtx-textMuted)]">Días Subsidiados:</span> <strong className="text-[var(--vtx-semanticWarnText)]">{selectedDisability.daysSubsidized} días</strong></div>
              <div><span className="text-[var(--vtx-textMuted)]">UMF Emisora:</span> <span className="text-[var(--vtx-textSecondary)]">{selectedDisability.medicalUnit}</span></div>
            </div>

            <div className="flex justify-end gap-3 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton
                variant="danger"
                onClick={() => handleAuditDisability(false, false)}
              >
                Rechazar Certificado
              </VortexButton>
              <VortexButton
                variant="primary"
                onClick={() => handleAuditDisability(true, true)}
              >
                Aprobar y Aplicar a Nómina
              </VortexButton>
            </div>
          </div>
        </VortexModal>
      )}
    </>
  );
}
