import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateCostCenterRequest,
  CreateAnnualBudgetRequest,
  AnnualBudgetDto,
} from '../../types/modular-engine';

interface CostAccountingModalsPart1Props {
  showCostCenterModal: boolean;
  setShowCostCenterModal: (val: boolean) => void;
  costCenterForm: CreateCostCenterRequest;
  setCostCenterForm: React.Dispatch<React.SetStateAction<CreateCostCenterRequest>>;
  handleCreateCostCenter: (e: React.FormEvent) => void;

  showBudgetModal: boolean;
  setShowBudgetModal: (val: boolean) => void;
  budgetForm: CreateAnnualBudgetRequest;
  setBudgetForm: React.Dispatch<React.SetStateAction<CreateAnnualBudgetRequest>>;
  handleCreateAnnualBudget: (e: React.FormEvent) => void;

  selectedBudgetForExecution: AnnualBudgetDto | null;
  setSelectedBudgetForExecution: (b: AnnualBudgetDto | null) => void;
  executionAmount: number;
  setExecutionAmount: (val: number) => void;
  handleRecordBudgetExecution: (e: React.FormEvent) => void;
}

export const CostAccountingModalsPart1: React.FC<CostAccountingModalsPart1Props> = ({
  showCostCenterModal,
  setShowCostCenterModal,
  costCenterForm,
  setCostCenterForm,
  handleCreateCostCenter,
  showBudgetModal,
  setShowBudgetModal,
  budgetForm,
  setBudgetForm,
  handleCreateAnnualBudget,
  selectedBudgetForExecution,
  setSelectedBudgetForExecution,
  executionAmount,
  setExecutionAmount,
  handleRecordBudgetExecution,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showCostCenterModal && (
        <VortexModal
          isOpen={showCostCenterModal}
          onClose={() => setShowCostCenterModal(false)}
          title={t('Alta de Centro de Costos Corporativo')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateCostCenter} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Clave Centro *"
                required
                placeholder={t('Ej. CC-LOG-01')}
                value={costCenterForm.code}
                onChange={(val) => setCostCenterForm({ ...costCenterForm, code: val })}
              />
              <VortexSelect
                label="Tipo de Costo *"
                value={costCenterForm.costType}
                onChange={(val) => setCostCenterForm({ ...costCenterForm, costType: val })}
                options={[
                  { value: 'Operativo', label: 'Operativo' },
                  { value: 'Administrativo', label: 'Administrativo' },
                  { value: 'Logistica', label: 'Logística y Fletes' },
                  { value: 'Taller', label: 'Taller y Mantenimiento' },
                  { value: 'Comercial', label: 'Comercial' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre Descriptivo *"
              required
              placeholder={t('Ej. Centro de Costos Madrinas y Fletes Noreste')}
              value={costCenterForm.name}
              onChange={(val) => setCostCenterForm({ ...costCenterForm, name: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Unidad de Negocio"
                value={costCenterForm.businessUnitName}
                onChange={(val) => setCostCenterForm({ ...costCenterForm, businessUnitName: val })}
              />
              <VortexInput
                label="Ubicación / Sucursal"
                value={costCenterForm.address}
                onChange={(val) => setCostCenterForm({ ...costCenterForm, address: val })}
              />
            </div>

            <VortexTextarea
              label="Descripción Detallada"
              rows={2}
              value={costCenterForm.description}
              onChange={(val) => setCostCenterForm({ ...costCenterForm, description: val })}
              placeholder="Observaciones contables..."
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowCostCenterModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Centro
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showBudgetModal && (
        <VortexModal
          isOpen={showBudgetModal}
          onClose={() => setShowBudgetModal(false)}
          title={t('Alta de Partida Presupuestal Anual')}
          maxWidthClass="max-w-3xl"
        >
          <form onSubmit={handleCreateAnnualBudget} className="space-y-4">
            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                type="number"
                label="Ejercicio Fiscal *"
                required
                value={budgetForm.fiscalYear}
                onChange={(val) => setBudgetForm({ ...budgetForm, fiscalYear: Number(val) })}
              />
              <VortexInput
                label="Código Cuenta *"
                required
                value={budgetForm.accountCode}
                onChange={(val) => setBudgetForm({ ...budgetForm, accountCode: val })}
              />
              <VortexInput
                label="Centro Costos"
                value={budgetForm.costCenterCode}
                onChange={(val) => setBudgetForm({ ...budgetForm, costCenterCode: val })}
              />
            </div>

            <VortexInput
              label="Descripción Cuenta *"
              required
              value={budgetForm.accountDescription}
              onChange={(val) => setBudgetForm({ ...budgetForm, accountDescription: val })}
            />

            <div className="border border-[var(--vtx-borderDefault)] p-3 rounded bg-[var(--vtx-bgElevated)]">
              <span className="text-xs font-bold text-[var(--vtx-textSecondary)] block mb-2">Desglose Mensual ($ MXN)</span>
              <div className="grid grid-cols-4 sm:grid-cols-6 gap-2">
                {(['january', 'february', 'march', 'april', 'may', 'june', 'july', 'august', 'september', 'october', 'november', 'december'] as const).map((m, idx) => (
                  <VortexInput
                    key={m}
                    type="number"
                    size="xs"
                    label={`Mes ${idx + 1}`}
                    value={budgetForm[m]}
                    onChange={(val) => setBudgetForm({ ...budgetForm, [m]: Number(val) })}
                  />
                ))}
              </div>
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowBudgetModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Presupuesto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {selectedBudgetForExecution && (
        <VortexModal
          isOpen={!!selectedBudgetForExecution}
          onClose={() => setSelectedBudgetForExecution(null)}
          title={`Aplicar Gasto Presupuestal: ${selectedBudgetForExecution.accountCode}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleRecordBudgetExecution} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] space-y-1 text-xs">
              <div><strong className="text-[var(--vtx-textSecondary)]">Cuenta:</strong> {selectedBudgetForExecution.accountDescription}</div>
              <div><strong className="text-[var(--vtx-textSecondary)]">Presupuesto Anual:</strong> ${selectedBudgetForExecution.totalAnnualBudget.toLocaleString()}</div>
              <div><strong className="text-[var(--vtx-textSecondary)]">Ejercido Acumulado:</strong> ${selectedBudgetForExecution.totalExecutedAmount.toLocaleString()}</div>
            </div>

            <VortexInput
              type="number"
              label="Monto a Ejercer ($ MXN) *"
              required
              value={executionAmount}
              onChange={(val) => setExecutionAmount(Number(val))}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setSelectedBudgetForExecution(null)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Confirmar Gasto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
