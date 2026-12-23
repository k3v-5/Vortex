import React from 'react';
import {
  VortexModal,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTextarea,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeePersonalLoanDto,
  CreateLoanAgreementTypeDto,
  CreateSalaryAdvanceDto,
  SettlementFormState,
} from './employeePersonalLoanTypes';

interface ActionModalsProps {
  showApproveModal: boolean;
  setShowApproveModal: (val: boolean) => void;
  approvalStage: 'Supervisor' | 'Finance';
  approverUser: string;
  setApproverUser: (val: string) => void;
  approverRole: string;
  setApproverRole: (val: string) => void;
  handleApproveLoan: () => void;

  showRejectModal: boolean;
  setShowRejectModal: (val: boolean) => void;
  rejectionReason: string;
  setRejectionReason: (val: string) => void;
  handleRejectLoan: () => void;

  showNewAgreementModal: boolean;
  setShowNewAgreementModal: (val: boolean) => void;
  newAgreementForm: CreateLoanAgreementTypeDto;
  setNewAgreementForm: React.Dispatch<React.SetStateAction<CreateLoanAgreementTypeDto>>;
  handleCreateAgreement: (e: React.FormEvent) => void;

  showNewAdvanceModal: boolean;
  setShowNewAdvanceModal: (val: boolean) => void;
  newAdvanceForm: CreateSalaryAdvanceDto;
  setNewAdvanceForm: React.Dispatch<React.SetStateAction<CreateSalaryAdvanceDto>>;
  handleCreateAdvance: (e: React.FormEvent) => void;

  showSettlementModal: boolean;
  setShowSettlementModal: (val: boolean) => void;
  settlementForm: SettlementFormState;
  setSettlementForm: React.Dispatch<React.SetStateAction<SettlementFormState>>;
  loans: EmployeePersonalLoanDto[];
  handleExecuteSettlement: (e: React.FormEvent) => void;
}

export const EmployeePersonalLoanActionModals: React.FC<ActionModalsProps> = ({
  showApproveModal,
  setShowApproveModal,
  approvalStage,
  approverUser,
  setApproverUser,
  approverRole,
  setApproverRole,
  handleApproveLoan,
  showRejectModal,
  setShowRejectModal,
  rejectionReason,
  setRejectionReason,
  handleRejectLoan,
  showNewAgreementModal,
  setShowNewAgreementModal,
  newAgreementForm,
  setNewAgreementForm,
  handleCreateAgreement,
  showNewAdvanceModal,
  setShowNewAdvanceModal,
  newAdvanceForm,
  setNewAdvanceForm,
  handleCreateAdvance,
  showSettlementModal,
  setShowSettlementModal,
  settlementForm,
  setSettlementForm,
  loans,
  handleExecuteSettlement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showApproveModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowApproveModal(false)}
          title={t('Autorización de Préstamo con Firma Digital')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Etapa: <strong className="text-[var(--vtx-semanticCryoText)]">{approvalStage}</strong>. Se estampará un folio de control criptográfico para validez del pagaré mercantil.
          </p>

          <div className="space-y-3 text-xs">
            <VortexInput
              label={t('Usuario Autorizador')}
              value={approverUser}
              onChange={setApproverUser}
            />
            <VortexInput
              label="Rol / Cargo"
              value={approverRole}
              onChange={setApproverRole}
            />
          </div>

          <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3 mt-4">
            <VortexButton
              variant="secondary"
              onClick={() => setShowApproveModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="success"
              onClick={handleApproveLoan}
            >
              Firmar y Autorizar
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showRejectModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowRejectModal(false)}
          title="Rechazo de Solicitud de Préstamo"
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Especifique el motivo de rechazo. Las parcialidades asociadas serán canceladas.
          </p>

          <VortexTextarea
            label="Motivo de Rechazo"
            rows={3}
            required
            placeholder={t('Detalle la causa del rechazo (ej. Capacidad de pago insuficiente, faltante de aval)...')}
            value={rejectionReason}
            onChange={setRejectionReason}
          />

          <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3 mt-4">
            <VortexButton
              variant="secondary"
              onClick={() => setShowRejectModal(false)}
            >
              
              {t('Cancelar')}
            </VortexButton>
            <VortexButton
              variant="danger"
              onClick={handleRejectLoan}
            >
              Confirmar Rechazo
            </VortexButton>
          </div>
        </VortexModal>
      )}

      {showNewAgreementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewAgreementModal(false)}
          title="Nuevo Convenio / Tipo de Crédito"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAgreement} className="space-y-3 text-xs">
            <VortexInput
              label="Código del Convenio"
              required
              placeholder="Ej. PREST-VIVIENDA"
              value={newAgreementForm.code}
              onChange={(val) => setNewAgreementForm({ ...newAgreementForm, code: val.toUpperCase() })}
            />
            <VortexInput
              label="Concepto / Nombre"
              required
              placeholder={t('Ej. Apoyo Remodelación Vivienda')}
              value={newAgreementForm.conceptName}
              onChange={(val) => setNewAgreementForm({ ...newAgreementForm, conceptName: val })}
            />
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Monto Máximo ($)"
                type="number"
                required
                value={newAgreementForm.maxAmount}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, maxAmount: Number(val) })}
              />
              <VortexInput
                label="Plazo Máx (Cuotas)"
                type="number"
                required
                value={newAgreementForm.maxInstallments}
                onChange={(val) => setNewAgreementForm({ ...newAgreementForm, maxInstallments: Number(val) })}
              />
            </div>
            <VortexInput
              label="Tasa de Interés Anual (%)"
              type="number"
              step="0.1"
              required
              value={newAgreementForm.defaultAnnualInterestRatePercentage}
              onChange={(val) => setNewAgreementForm({ ...newAgreementForm, defaultAnnualInterestRatePercentage: Number(val) })}
            />
            <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3 mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNewAgreementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                
                {t('Guardar Convenio')}
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showNewAdvanceModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowNewAdvanceModal(false)}
          title="Solicitud de Anticipo de Sueldo"
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleCreateAdvance} className="space-y-3 text-xs">
            <VortexInput
              label={t('Colaborador')}
              required
              value={newAdvanceForm.employeeFullName}
              onChange={(val) => setNewAdvanceForm({ ...newAdvanceForm, employeeFullName: val })}
            />
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Monto Anticipo ($)"
                type="number"
                step="100"
                required
                value={newAdvanceForm.advanceAmount}
                onChange={(val) => setNewAdvanceForm({ ...newAdvanceForm, advanceAmount: Number(val) })}
              />
              <VortexSelect
                label="Tipo de Anticipo"
                value={newAdvanceForm.advanceType}
                onChange={(val) => setNewAdvanceForm({ ...newAdvanceForm, advanceType: val })}
                options={[
                  { value: 'EmergenciaPersonal', label: 'Emergencia Personal' },
                  { value: 'GastosOperativosSinViaje', label: 'Gastos Operativos sin Viaje' },
                  { value: 'AnticipoQuincena', label: 'Anticipo Ordinario Nómina' }
                ]}
              />
            </div>
            <VortexInput
              label={t('Motivo / Justificación')}
              required
              placeholder={t('Justificación del anticipo...')}
              value={newAdvanceForm.reason}
              onChange={(val) => setNewAdvanceForm({ ...newAdvanceForm, reason: val })}
            />
            <VortexInput
              label="Fecha Programada Descuento Nómina"
              type="date"
              required
              value={newAdvanceForm.scheduledDeductionPayrollDateUtc}
              onChange={(val) => setNewAdvanceForm({ ...newAdvanceForm, scheduledDeductionPayrollDateUtc: val })}
            />
            <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3 mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowNewAdvanceModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="primary"
                type="submit"
              >
                Registrar Anticipo
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showSettlementModal && (
        <VortexModal
          isOpen={true}
          onClose={() => setShowSettlementModal(false)}
          title={t('Liquidación y Finiquito de Préstamo')}
          maxWidthClass="max-w-md"
        >
          <p className="text-xs text-[var(--vtx-textMuted)] mb-4">
            Permite cancelar el pagaré mercantil, aplicar descuentos por liquidación anticipada y estampar firma digital Control de finiquito.
          </p>

          <form onSubmit={handleExecuteSettlement} className="space-y-3 text-xs">
            <VortexSelect
              label="Seleccionar Préstamo Activo"
              required
              value={settlementForm.loanId}
              onChange={(val) => setSettlementForm({ ...settlementForm, loanId: Number(val) })}
              options={[
                { value: 0, label: 'Seleccione un préstamo...' },
                ...loans
                  .filter((l) => l.status === 'ActivoEnCobro' || l.status === 'Solicitado')
                  .map((l) => ({
                    value: l.id,
                    label: `${l.folio} - ${l.employeeFullName} (Saldo: $${l.outstandingBalance.toFixed(2)})`
                  }))
              ]}
            />
            <div className="grid grid-cols-2 gap-2">
              <VortexInput
                label="Condonación / Descuento ($)"
                type="number"
                step="0.01"
                value={settlementForm.discount}
                onChange={(val) => setSettlementForm({ ...settlementForm, discount: Number(val) })}
              />
              <VortexSelect
                label={t('Método de Pago')}
                value={settlementForm.paymentMethod}
                onChange={(val) => setSettlementForm({ ...settlementForm, paymentMethod: val })}
                options={[
                  { value: 'DescuentoFiniquito', label: 'Descuento en Finiquito' },
                  { value: 'TransferenciaBancaria', label: 'Transferencia Bancaria SPEI' },
                  { value: 'Efectivo', label: 'Efectivo en Caja' }
                ]}
              />
            </div>
            <VortexInput
              label="Observaciones del Finiquito"
              placeholder={t('Detalle de finiquito...')}
              value={settlementForm.notes}
              onChange={(val) => setSettlementForm({ ...settlementForm, notes: val })}
            />
            <div className="flex justify-end gap-2 border-t border-[var(--vtx-borderStrong)] pt-3 mt-4">
              <VortexButton
                variant="secondary"
                onClick={() => setShowSettlementModal(false)}
              >
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton
                variant="success"
                type="submit"
              >
                Firmar y Finiquitar Pagaré
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
