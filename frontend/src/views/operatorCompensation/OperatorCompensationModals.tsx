import React from 'react';
import {
  VortexButton,
  VortexValidatedInput,
  VortexModal,
  VortexCheckbox,
} from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { LookupItem } from '../../types/modular-engine';
import {
  OperatorDebtBalanceDto,
  CreateWageScalePayload,
  CreateMatrixRulePayload,
  RegisterSuaMovementPayload,
  RegisterOperatorDebtPayload,
} from '../../types/modular-engine';

interface OperatorCompensationModalsProps {
  selectedCompanyId: number;
  modalError?: string | null;
  onClearError?: () => void;
  isScaleModalOpen: boolean;
  setIsScaleModalOpen: (open: boolean) => void;
  scaleForm: CreateWageScalePayload;
  setScaleForm: React.Dispatch<React.SetStateAction<CreateWageScalePayload>>;
  handleCreateScale: () => void;
  isRuleModalOpen: boolean;
  setIsRuleModalOpen: (open: boolean) => void;
  ruleForm: CreateMatrixRulePayload;
  setRuleForm: React.Dispatch<React.SetStateAction<CreateMatrixRulePayload>>;
  handleCreateRule: () => void;
  isSuaModalOpen: boolean;
  setIsSuaModalOpen: (open: boolean) => void;
  suaForm: RegisterSuaMovementPayload;
  setSuaForm: React.Dispatch<React.SetStateAction<RegisterSuaMovementPayload>>;
  handleRegisterSua: () => void;
  isDebtModalOpen: boolean;
  setIsDebtModalOpen: (open: boolean) => void;
  debtForm: RegisterOperatorDebtPayload;
  setDebtForm: React.Dispatch<React.SetStateAction<RegisterOperatorDebtPayload>>;
  handleRegisterDebt: () => void;
  isPaymentModalOpen: boolean;
  setIsPaymentModalOpen: (open: boolean) => void;
  selectedDebtForPayment: OperatorDebtBalanceDto | null;
  paymentAmount: number;
  setPaymentAmount: (amount: number) => void;
  paymentRef: string;
  setPaymentRef: (ref: string) => void;
  handleApplyPayment: () => void;
  isSubmitting: boolean;
}

export const OperatorCompensationModals: React.FC<OperatorCompensationModalsProps> = ({
  selectedCompanyId,
  modalError,
  onClearError,
  isScaleModalOpen,
  setIsScaleModalOpen,
  scaleForm,
  setScaleForm,
  handleCreateScale,
  isRuleModalOpen,
  setIsRuleModalOpen,
  ruleForm,
  setRuleForm,
  handleCreateRule,
  isSuaModalOpen,
  setIsSuaModalOpen,
  suaForm,
  setSuaForm,
  handleRegisterSua,
  isDebtModalOpen,
  setIsDebtModalOpen,
  debtForm,
  setDebtForm,
  handleRegisterDebt,
  isPaymentModalOpen,
  setIsPaymentModalOpen,
  selectedDebtForPayment,
  paymentAmount,
  setPaymentAmount,
  paymentRef,
  setPaymentRef,
  handleApplyPayment,
  isSubmitting,
}) => (
  <>
    <VortexModal
      isOpen={isScaleModalOpen}
      onClose={() => setIsScaleModalOpen(false)}
      title="Crear Tabulador de Pago de Operadores"
      badgeCode="TAB-NEW"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <VortexValidatedInput
          label="Código de Tabulador"
          value={scaleForm.code}
          onChange={(val) => setScaleForm({ ...scaleForm, code: String(val) })}
          placeholder="ej. TAB-NORESTE-2026"
        />
        <VortexValidatedInput
          label="Nombre del Tabulador"
          value={scaleForm.name}
          onChange={(val) => setScaleForm({ ...scaleForm, name: String(val) })}
          placeholder="ej. Tabulador Rutas Noreste / Monterrey - Reynosa"
        />
        <VortexValidatedInput
          label="Descripción"
          value={scaleForm.description || ''}
          onChange={(val) => setScaleForm({ ...scaleForm, description: String(val) })}
        />
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="ghost" onClick={() => setIsScaleModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" loading={isSubmitting} disabled={isSubmitting} onClick={handleCreateScale}>
            Guardar Tabulador
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isRuleModalOpen}
      onClose={() => setIsRuleModalOpen(false)}
      title="Agregar Regla a Matriz Salarial"
      badgeCode="MAT-RULE"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <VortexValidatedInput
          label="Nombre de la Regla"
          value={ruleForm.ruleName}
          onChange={(val) => setRuleForm({ ...ruleForm, ruleName: String(val) })}
          placeholder="ej. Ruta Larga 800 - 1500 KM"
        />
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="KM Mínimo"
            ruleType="DECIMAL"
            value={String(ruleForm.minKilometers)}
            onChange={(val) => setRuleForm({ ...ruleForm, minKilometers: Number(val) })}
          />
          <VortexValidatedInput
            label="KM Máximo"
            ruleType="DECIMAL"
            value={String(ruleForm.maxKilometers)}
            onChange={(val) => setRuleForm({ ...ruleForm, maxKilometers: Number(val) })}
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Tarifa Cargado Titular ($/km)"
            ruleType="DECIMAL"
            value={String(ruleForm.loadedRatePerKmPrimaryOperator)}
            onChange={(val) => setRuleForm({ ...ruleForm, loadedRatePerKmPrimaryOperator: Number(val) })}
          />
          <VortexValidatedInput
            label="Tarifa Vacío Titular ($/km)"
            ruleType="DECIMAL"
            value={String(ruleForm.emptyRatePerKmPrimaryOperator)}
            onChange={(val) => setRuleForm({ ...ruleForm, emptyRatePerKmPrimaryOperator: Number(val) })}
          />
        </div>
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="ghost" onClick={() => setIsRuleModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" loading={isSubmitting} disabled={isSubmitting} onClick={handleCreateRule}>
            Registrar Regla
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isSuaModalOpen}
      onClose={() => setIsSuaModalOpen(false)}
      title="Registrar Movimiento Afiliatorio IMSS / SUA"
      badgeCode="SUA-REG"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Número de Nómina"
            value={suaForm.employeeNumber}
            onChange={(val) => setSuaForm({ ...suaForm, employeeNumber: String(val) })}
          />
          <VortexValidatedInput
            label="Nombre Completo"
            value={suaForm.fullName}
            onChange={(val) => setSuaForm({ ...suaForm, fullName: String(val) })}
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="NSS (11 dígitos)"
            value={suaForm.socialSecurityNumber}
            onChange={(val) => setSuaForm({ ...suaForm, socialSecurityNumber: String(val) })}
          />
          <VortexValidatedInput
            label="CURP (18 caracteres)"
            value={suaForm.curp}
            onChange={(val) => setSuaForm({ ...suaForm, curp: String(val) })}
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="SBC Anterior"
            ruleType="DECIMAL"
            value={String(suaForm.previousContributionWageSbc)}
            onChange={(val) => setSuaForm({ ...suaForm, previousContributionWageSbc: Number(val) })}
          />
          <VortexValidatedInput
            label="Nuevo SBC"
            ruleType="DECIMAL"
            value={String(suaForm.newContributionWageSbc)}
            onChange={(val) => setSuaForm({ ...suaForm, newContributionWageSbc: Number(val) })}
          />
        </div>
        <VortexValidatedInput
          label="Notas / Justificación"
          value={suaForm.notes || ''}
          onChange={(val) => setSuaForm({ ...suaForm, notes: String(val) })}
        />
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="ghost" onClick={() => setIsSuaModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" loading={isSubmitting} disabled={isSubmitting} onClick={handleRegisterSua}>
            Guardar Movimiento
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isDebtModalOpen}
      onClose={() => setIsDebtModalOpen(false)}
      title="Registrar Adeudo de Operador"
      badgeCode="DEBT-NEW"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        <div className="grid grid-cols-2 gap-4">
          <LookupPicker
            lookupKey="operadores"
            label="Nómina Operador"
            companyId={selectedCompanyId}
            value={debtForm.employeeNumber}
            placeholder="Seleccionar operador..."
            onSelect={(item: LookupItem | null) =>
              setDebtForm({
                ...debtForm,
                employeeId: item ? (Number(item.id) || 0) : 0,
                employeeNumber: item ? (item.code || item.id) : '',
              })
            }
          />
          <VortexValidatedInput
            label="Folio Referencia"
            value={debtForm.folioReference}
            onChange={(val) => setDebtForm({ ...debtForm, folioReference: String(val) })}
            placeholder="ej. DIESEL-DEF-2026-09"
          />
        </div>
        <div className="grid grid-cols-2 gap-4">
          <VortexValidatedInput
            label="Monto del Adeudo"
            ruleType="DECIMAL"
            value={String(debtForm.amount)}
            onChange={(val) => setDebtForm({ ...debtForm, amount: Number(val) })}
          />
          <VortexValidatedInput
            label="Deducción Máxima por Liquidación"
            ruleType="DECIMAL"
            value={String(debtForm.maxDeductionPerSettlement)}
            onChange={(val) => setDebtForm({ ...debtForm, maxDeductionPerSettlement: Number(val) })}
          />
        </div>
        <VortexCheckbox
          checked={debtForm.isRestructured}
          onChange={(chk) => setDebtForm({ ...debtForm, isRestructured: chk })}
          label="Adeudo Reestructurado con Convenio Formal"
        />
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="ghost" onClick={() => setIsDebtModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" loading={isSubmitting} disabled={isSubmitting} onClick={handleRegisterDebt}>
            Registrar Adeudo
          </VortexButton>
        </div>
      </div>
    </VortexModal>

    <VortexModal
      isOpen={isPaymentModalOpen}
      onClose={() => setIsPaymentModalOpen(false)}
      title="Registrar Abono a Adeudo de Operador"
      badgeCode="PAY-DEBT"
      errorMessage={modalError}
      onClearError={onClearError}
    >
      <div className="space-y-4">
        {selectedDebtForPayment && (
          <div className="p-3 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] rounded-lg text-xs space-y-1">
            <div>Operador: <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{selectedDebtForPayment.employeeNumber}</span></div>
            <div>Referencia: <span className="font-mono text-[var(--vtx-accentSecondary)]">{selectedDebtForPayment.folioReference}</span></div>
            <div>Saldo Pendiente: <span className="font-mono text-[var(--vtx-semanticCritText)] font-bold">${selectedDebtForPayment.balanceRemaining.toFixed(2)} MXN</span></div>
          </div>
        )}

        <VortexValidatedInput
          label="Importe de Abono"
          ruleType="DECIMAL"
          value={String(paymentAmount)}
          onChange={(val) => setPaymentAmount(Number(val))}
        />
        <VortexValidatedInput
          label="Referencia de Abono"
          value={paymentRef}
          onChange={(val) => setPaymentRef(String(val))}
        />
        <div className="flex justify-end gap-2 pt-4">
          <VortexButton variant="ghost" onClick={() => setIsPaymentModalOpen(false)}>Cancelar</VortexButton>
          <VortexButton variant="primary" loading={isSubmitting} disabled={isSubmitting} onClick={handleApplyPayment}>
            Aplicar Abono
          </VortexButton>
        </div>
      </div>
    </VortexModal>
  </>
);
