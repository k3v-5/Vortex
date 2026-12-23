import React from 'react';
import { ShieldCheck } from 'lucide-react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexCheckbox,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  CreatePayrollIncidentTypeRequest,
  CreateClientOperationalIncidentTypeRequest,
  CreateIndividualScheduledBonusDeductionRequest,
  IndividualScheduledBonusDeductionDto,
  ApplyIndividualAdjustmentRequest,
} from '../../types/modular-engine';

export interface PayrollOperationalModalsProps {
  showIncidentModal: boolean;
  setShowIncidentModal: (show: boolean) => void;
  newIncident: CreatePayrollIncidentTypeRequest;
  setNewIncident: React.Dispatch<React.SetStateAction<CreatePayrollIncidentTypeRequest>>;
  handleCreateIncident: (e: React.FormEvent) => void;
  showClientIncModal: boolean;
  setShowClientIncModal: (show: boolean) => void;
  newClientInc: CreateClientOperationalIncidentTypeRequest;
  setNewClientInc: React.Dispatch<React.SetStateAction<CreateClientOperationalIncidentTypeRequest>>;
  handleCreateClientInc: (e: React.FormEvent) => void;
  showScheduledModal: boolean;
  setShowScheduledModal: (show: boolean) => void;
  newScheduled: CreateIndividualScheduledBonusDeductionRequest;
  setNewScheduled: React.Dispatch<React.SetStateAction<CreateIndividualScheduledBonusDeductionRequest>>;
  handleCreateScheduled: (e: React.FormEvent) => void;
  showAdjustmentModal: boolean;
  setShowAdjustmentModal: (show: boolean) => void;
  selectedScheduled: IndividualScheduledBonusDeductionDto | null;
  newAdjustment: ApplyIndividualAdjustmentRequest;
  setNewAdjustment: React.Dispatch<React.SetStateAction<ApplyIndividualAdjustmentRequest>>;
  handleApplyAdjustment: (e: React.FormEvent) => void;
}

export const PayrollOperationalModals: React.FC<PayrollOperationalModalsProps> = ({
  showIncidentModal,
  setShowIncidentModal,
  newIncident,
  setNewIncident,
  handleCreateIncident,
  showClientIncModal,
  setShowClientIncModal,
  newClientInc,
  setNewClientInc,
  handleCreateClientInc,
  showScheduledModal,
  setShowScheduledModal,
  newScheduled,
  setNewScheduled,
  handleCreateScheduled,
  showAdjustmentModal,
  setShowAdjustmentModal,
  selectedScheduled,
  newAdjustment,
  setNewAdjustment,
  handleApplyAdjustment,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showIncidentModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowIncidentModal(false)}
          title="Registrar Tipo de Incidencia"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateIncident} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Código')}
                required
                value={newIncident.code}
                onChange={(val: string) => setNewIncident({ ...newIncident, code: val.toUpperCase() })}
                placeholder="FALTA_JUST_02"
              />
              <VortexSelect
                label="Categoría LFT"
                value={newIncident.category}
                onChange={(val: string) => setNewIncident({ ...newIncident, category: val as any })}
                options={[
                  { value: 'Absence', label: 'Falta / Ausencia' },
                  { value: 'PermissionWithPay', label: 'Permiso Con Goce' },
                  { value: 'PermissionWithoutPay', label: 'Permiso Sin Goce' },
                  { value: 'HolidayWorked', label: 'Día Festivo Laborado' },
                  { value: 'Disability', label: 'Incapacidad Médica' },
                  { value: 'Suspension', label: 'Suspensión Disciplinaria' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre de la Incidencia"
              required
              value={newIncident.name}
              onChange={(val: string) => setNewIncident({ ...newIncident, name: val })}
              placeholder="Permiso por Cuidado Materno"
            />

            <div className="grid grid-cols-2 gap-3 pt-2">
              <VortexCheckbox
                label="Resta Salario Ordinario"
                checked={newIncident.affectsSalary}
                onChange={(checked: boolean) => setNewIncident({ ...newIncident, affectsSalary: checked })}
              />
              <VortexCheckbox
                label="Resta Séptimo Día"
                checked={newIncident.affectsSeventhDay}
                onChange={(checked: boolean) => setNewIncident({ ...newIncident, affectsSeventhDay: checked })}
              />
              <VortexCheckbox
                label="Resta Días Aguinaldo"
                checked={newIncident.affectsAguinaldo}
                onChange={(checked: boolean) => setNewIncident({ ...newIncident, affectsAguinaldo: checked })}
              />
              <VortexCheckbox
                label="Exige Justificante Físico"
                checked={newIncident.requiresJustificationProof}
                onChange={(checked: boolean) =>
                  setNewIncident({ ...newIncident, requiresJustificationProof: checked })
                }
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowIncidentModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Incidencia
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showClientIncModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowClientIncModal(false)}
          title="Registrar Incidencia de Cliente / Patio"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateClientInc} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Código')}
                required
                value={newClientInc.code}
                onChange={(val: string) => setNewClientInc({ ...newClientInc, code: val.toUpperCase() })}
                placeholder="DEMORA_PATIO_01"
              />
              <VortexSelect
                label="Tipo de Operación"
                value={newClientInc.operationType}
                onChange={(val: string) => setNewClientInc({ ...newClientInc, operationType: val })}
                options={[
                  { value: 'Patio / Maniobra', label: 'Patio / Maniobra' },
                  { value: 'Carga / Descarga', label: 'Carga / Descarga' },
                  { value: 'Custodia / Espera', label: 'Custodia / Espera' },
                  { value: 'Rechazo Mercancía', label: 'Rechazo Mercancía' },
                ]}
              />
            </div>

            <VortexInput
              label="Cliente / Cuenta"
              required
              value={newClientInc.clientName}
              onChange={(val: string) => setNewClientInc({ ...newClientInc, clientName: val })}
              placeholder="Walmart México / Liverpool"
            />

            <VortexInput
              label={t('Descripción')}
              required
              value={newClientInc.description}
              onChange={(val: string) => setNewClientInc({ ...newClientInc, description: val })}
              placeholder={t('Demora mayor a 4 horas en rampa sin liberación')}
            />

            <div className="pt-2">
              <VortexCheckbox
                label="Genera Impacto / Cobro en Facturación (Estadía)"
                checked={newClientInc.billingImpact}
                onChange={(checked: boolean) => setNewClientInc({ ...newClientInc, billingImpact: checked })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowClientIncModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Guardar Incidencia Cliente
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showScheduledModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowScheduledModal(false)}
          title="Registrar Bono o Descuento Programado"
          maxWidthClass="max-w-lg"
        >
          <form onSubmit={handleCreateScheduled} className="space-y-3">
            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label="Código Empleado"
                required
                value={newScheduled.employeeCode}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, employeeCode: val })}
              />
              <VortexInput
                label={t('Nombre Completo')}
                required
                value={newScheduled.employeeFullName}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, employeeFullName: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-3">
              <VortexInput
                label={t('Concepto')}
                required
                value={newScheduled.conceptName}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, conceptName: val })}
              />
              <VortexSelect
                label="Tipo Concepto"
                value={newScheduled.conceptType}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, conceptType: val as any })}
                options={[
                  { value: 'LoanDeduction', label: 'Préstamo Personal' },
                  { value: 'ToolDeduction', label: 'Herramienta / Equipo' },
                  { value: 'BonusPerception', label: 'Bono Programado' },
                  { value: 'SavingsDeduction', label: 'Fondo de Ahorro' },
                ]}
              />
            </div>

            <div className="grid grid-cols-3 gap-3">
              <VortexInput
                label={t('Monto Total')}
                type="number"
                required
                min={1}
                value={newScheduled.totalOriginalAmount}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, totalOriginalAmount: Number(val) })}
              />
              <VortexInput
                label="Abono Period."
                type="number"
                required
                min={1}
                value={newScheduled.installmentAmount}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, installmentAmount: Number(val) })}
              />
              <VortexInput
                label="Total Abonos"
                type="number"
                required
                min={1}
                value={newScheduled.installmentsTotal}
                onChange={(val: string) => setNewScheduled({ ...newScheduled, installmentsTotal: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowScheduledModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Programar Concepto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showAdjustmentModal && selectedScheduled && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowAdjustmentModal(false)}
          title={t('Ajuste Manual al Saldo')}
          subtitle={`${selectedScheduled.employeeFullName} • Saldo: $${selectedScheduled.currentBalance}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleApplyAdjustment} className="space-y-3">
            <VortexSelect
              label="Tipo de Ajuste"
              value={newAdjustment.adjustmentType}
              onChange={(val: string) => setNewAdjustment({ ...newAdjustment, adjustmentType: val as any })}
              options={[
                { value: 'Credit', label: 'Abono / Disminución de Saldo (Credit)' },
                { value: 'Debit', label: 'Cargo / Aumento de Saldo (Debit)' },
                { value: 'Pardon', label: 'Condonación / Perdón de Saldo (Pardon)' },
                { value: 'ManualOverride', label: 'Reemplazo Forzado de Saldo (Override)' },
              ]}
            />

            <VortexInput
              label="Monto del Ajuste"
              type="number"
              required
              min={0.01}
              step={0.01}
              value={newAdjustment.adjustmentAmount}
              onChange={(val: string) =>
                setNewAdjustment({ ...newAdjustment, adjustmentAmount: Number(val) })
              }
            />

            <VortexTextarea
              label={t('Motivo / Justificación')}
              required
              rows={2}
              value={newAdjustment.reason}
              onChange={(val: string) => setNewAdjustment({ ...newAdjustment, reason: val })}
              placeholder={t('Detallar causa administrativa o comprobante de pago directo')}
            />

            {newAdjustment.adjustmentAmount >= 5000 && (
              <div>
                <label className="text-xs font-bold text-[var(--vtx-semanticWarnText)] flex items-center gap-1 mb-1">
                  <ShieldCheck className="w-3.5 h-3.5" />
                  <span>Autorización Gerencial (Requerido para montos ≥ $5,000)</span>
                </label>
                <VortexInput
                  value={newAdjustment.hmacToken || ''}
                  onChange={(val: string) => setNewAdjustment({ ...newAdjustment, hmacToken: val })}
                  placeholder={t('Folio o código de autorización gerencial')}
                />
              </div>
            )}

            <div className="flex justify-end gap-2 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="secondary" type="button" onClick={() => setShowAdjustmentModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" type="submit">
                Aplicar Ajuste
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
