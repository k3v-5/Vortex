import React from 'react';
import {
  VortexModal,
  VortexInput,
  VortexSelect,
  VortexButton,
 useVortexI18n, } from '../../components/vortex';
import {
  CreateBudgetGoalRequest,
  CalculateFinancialRatiosRequest,
  CreateCashFlowForecastRequest,
  CashFlowForecastScheduleDto,
  CreateTaxFuelIepsCostParameterRequest,
} from '../../types/modular-engine';

interface CostAccountingModalsPart2Props {
  showGoalModal: boolean;
  setShowGoalModal: (val: boolean) => void;
  goalForm: CreateBudgetGoalRequest;
  setGoalForm: React.Dispatch<React.SetStateAction<CreateBudgetGoalRequest>>;
  handleCreateGoal: (e: React.FormEvent) => void;

  showRatiosModal: boolean;
  setShowRatiosModal: (val: boolean) => void;
  ratiosForm: CalculateFinancialRatiosRequest;
  setRatiosForm: React.Dispatch<React.SetStateAction<CalculateFinancialRatiosRequest>>;
  handleCalculateRatios: (e: React.FormEvent) => void;

  showForecastModal: boolean;
  setShowForecastModal: (val: boolean) => void;
  forecastForm: CreateCashFlowForecastRequest;
  setForecastForm: React.Dispatch<React.SetStateAction<CreateCashFlowForecastRequest>>;
  handleCreateForecast: (e: React.FormEvent) => void;

  selectedForecastForReconcile: CashFlowForecastScheduleDto | null;
  setSelectedForecastForReconcile: (f: CashFlowForecastScheduleDto | null) => void;
  reconcileAmount: number;
  setReconcileAmount: (val: number) => void;
  reconcileNotes: string;
  setReconcileNotes: (val: string) => void;
  handleReconcileForecast: (e: React.FormEvent) => void;

  showIepsModal: boolean;
  setShowIepsModal: (val: boolean) => void;
  iepsForm: CreateTaxFuelIepsCostParameterRequest;
  setIepsForm: React.Dispatch<React.SetStateAction<CreateTaxFuelIepsCostParameterRequest>>;
  handleCreateIeps: (e: React.FormEvent) => void;
}

export const CostAccountingModalsPart2: React.FC<CostAccountingModalsPart2Props> = ({
  showGoalModal,
  setShowGoalModal,
  goalForm,
  setGoalForm,
  handleCreateGoal,
  showRatiosModal,
  setShowRatiosModal,
  ratiosForm,
  setRatiosForm,
  handleCalculateRatios,
  showForecastModal,
  setShowForecastModal,
  forecastForm,
  setForecastForm,
  handleCreateForecast,
  selectedForecastForReconcile,
  setSelectedForecastForReconcile,
  reconcileAmount,
  setReconcileAmount,
  reconcileNotes,
  setReconcileNotes,
  handleReconcileForecast,
  showIepsModal,
  setShowIepsModal,
  iepsForm,
  setIepsForm,
  handleCreateIeps,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {showGoalModal && (
        <VortexModal
          isOpen={showGoalModal}
          onClose={() => setShowGoalModal(false)}
          title={t('Fijación de Meta Operativa / KPI')}
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateGoal} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Código Meta *"
                required
                value={goalForm.conceptCode}
                onChange={(val) => setGoalForm({ ...goalForm, conceptCode: val })}
              />
              <VortexSelect
                label={t('Categoría')}
                value={goalForm.targetCategory}
                onChange={(val) => setGoalForm({ ...goalForm, targetCategory: val })}
                options={[
                  { value: 'Rendimiento', label: 'Rendimiento Combustible' },
                  { value: 'Financiero', label: 'Financiero / Ingresos' },
                  { value: 'Operativo', label: 'Operativo / Viajes' },
                  { value: 'Flujo', label: 'Flujo de Efectivo' },
                ]}
              />
            </div>

            <VortexInput
              label="Nombre Concepto *"
              required
              value={goalForm.conceptName}
              onChange={(val) => setGoalForm({ ...goalForm, conceptName: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label={t('Unidad de Medida')}
                value={goalForm.unitOfMeasure}
                onChange={(val) => setGoalForm({ ...goalForm, unitOfMeasure: val })}
              />
              <VortexInput
                type="number"
                step="0.01"
                label="Meta Mensual Promedio"
                value={goalForm.januaryTarget}
                onChange={(val) => {
                  const numVal = Number(val);
                  setGoalForm({
                    ...goalForm,
                    januaryTarget: numVal,
                    februaryTarget: numVal,
                    marchTarget: numVal,
                    aprilTarget: numVal,
                    mayTarget: numVal,
                    juneTarget: numVal,
                    julyTarget: numVal,
                    augustTarget: numVal,
                    septemberTarget: numVal,
                    octoberTarget: numVal,
                    novemberTarget: numVal,
                    decemberTarget: numVal,
                  });
                }}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowGoalModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Meta
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showRatiosModal && (
        <VortexModal
          isOpen={showRatiosModal}
          onClose={() => setShowRatiosModal(false)}
          title={t('Cálculo Integral de Razones Financieras')}
          maxWidthClass="max-w-3xl"
        >
          <form onSubmit={handleCalculateRatios} className="space-y-4">
            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Período Fiscal *"
                required
                value={ratiosForm.fiscalPeriod}
                onChange={(val) => setRatiosForm({ ...ratiosForm, fiscalPeriod: val })}
              />
              <VortexInput
                label="Activo Circulante ($) *"
                type="number"
                required
                value={ratiosForm.currentAssets}
                onChange={(val) => setRatiosForm({ ...ratiosForm, currentAssets: Number(val) })}
              />
              <VortexInput
                label="Pasivo Circulante ($) *"
                type="number"
                required
                value={ratiosForm.currentLiabilities}
                onChange={(val) => setRatiosForm({ ...ratiosForm, currentLiabilities: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-3 gap-4">
              <VortexInput
                label="Inventarios ($)"
                type="number"
                value={ratiosForm.inventoryAmount}
                onChange={(val) => setRatiosForm({ ...ratiosForm, inventoryAmount: Number(val) })}
              />
              <VortexInput
                label="Ventas Netas ($)"
                type="number"
                value={ratiosForm.netSales}
                onChange={(val) => setRatiosForm({ ...ratiosForm, netSales: Number(val) })}
              />
              <VortexInput
                label="Utilidad Neta ($)"
                type="number"
                value={ratiosForm.netIncome}
                onChange={(val) => setRatiosForm({ ...ratiosForm, netIncome: Number(val) })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Pasivo Total ($)"
                type="number"
                value={ratiosForm.totalLiabilities}
                onChange={(val) => setRatiosForm({ ...ratiosForm, totalLiabilities: Number(val) })}
              />
              <VortexInput
                label="Capital Contable ($)"
                type="number"
                value={ratiosForm.stockholdersEquity}
                onChange={(val) => setRatiosForm({ ...ratiosForm, stockholdersEquity: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowRatiosModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Calcular Salud Financiera
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showForecastModal && (
        <VortexModal
          isOpen={showForecastModal}
          onClose={() => setShowForecastModal(false)}
          title="Programación de Flujo de Efectivo (CxC / CxP)"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateForecast} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexSelect
                label="Tipo de Flujo *"
                value={forecastForm.forecastType}
                onChange={(val) => setForecastForm({ ...forecastForm, forecastType: val })}
                options={[
                  { value: 'Cobranza', label: 'Cobranza a Cliente (CxC)' },
                  { value: 'Pago', label: 'Pago a Proveedor (CxP)' },
                ]}
              />
              <VortexInput
                label="Importe Esperado ($) *"
                type="number"
                required
                value={forecastForm.expectedAmount}
                onChange={(val) => setForecastForm({ ...forecastForm, expectedAmount: Number(val) })}
              />
            </div>

            <VortexInput
              label="Cliente o Proveedor *"
              required
              value={forecastForm.partnerName}
              onChange={(val) => setForecastForm({ ...forecastForm, partnerName: val })}
            />

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Factura Asociada"
                value={forecastForm.invoiceNumber}
                onChange={(val) => setForecastForm({ ...forecastForm, invoiceNumber: val })}
              />
              <VortexInput
                label="Probabilidad de Cumplimiento (%)"
                type="number"
                value={forecastForm.probabilityPercentage}
                onChange={(val) => setForecastForm({ ...forecastForm, probabilityPercentage: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowForecastModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Compromiso
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {selectedForecastForReconcile && (
        <VortexModal
          isOpen={!!selectedForecastForReconcile}
          onClose={() => setSelectedForecastForReconcile(null)}
          title={`Conciliar Compromiso: ${selectedForecastForReconcile.forecastFolio}`}
          maxWidthClass="max-w-md"
        >
          <form onSubmit={handleReconcileForecast} className="space-y-4">
            <div className="p-3 rounded bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)] space-y-1 text-xs">
              <div><strong className="text-[var(--vtx-textSecondary)]">Contraparte:</strong> {selectedForecastForReconcile.partnerName}</div>
              <div><strong className="text-[var(--vtx-textSecondary)]">Importe Esperado:</strong> ${selectedForecastForReconcile.expectedAmount.toLocaleString()}</div>
            </div>

            <VortexInput
              label="Monto Cobrado / Pagado Real ($) *"
              type="number"
              required
              value={reconcileAmount}
              onChange={(val) => setReconcileAmount(Number(val))}
            />

            <VortexInput
              label="Comprobante / Referencia SPEI"
              value={reconcileNotes}
              onChange={(val) => setReconcileNotes(val)}
            />

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setSelectedForecastForReconcile(null)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Confirmar Conciliación
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}

      {showIepsModal && (
        <VortexModal
          isOpen={showIepsModal}
          onClose={() => setShowIepsModal(false)}
          title="Registro de Parámetro Oficial IEPS Combustible"
          maxWidthClass="max-w-xl"
        >
          <form onSubmit={handleCreateIeps} className="space-y-4">
            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Tipo de Combustible *"
                required
                value={iepsForm.fuelTypeDescription}
                onChange={(val) => setIepsForm({ ...iepsForm, fuelTypeDescription: val })}
              />
              <VortexInput
                label="Referencia DOF *"
                required
                value={iepsForm.legalDecreeReference}
                onChange={(val) => setIepsForm({ ...iepsForm, legalDecreeReference: val })}
              />
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexInput
                label="Estímulo Fiscal ($/Litro) *"
                type="number"
                required
                value={iepsForm.incentiveAmountPerLiter}
                onChange={(val) => setIepsForm({ ...iepsForm, incentiveAmountPerLiter: Number(val) })}
              />
              <VortexInput
                label="Cuota Oficial SHCP ($/Litro) *"
                type="number"
                required
                value={iepsForm.quotaAmountPerLiter}
                onChange={(val) => setIepsForm({ ...iepsForm, quotaAmountPerLiter: Number(val) })}
              />
            </div>

            <div className="flex justify-end gap-3 pt-3 border-t border-[var(--vtx-borderDefault)]">
              <VortexButton variant="ghost" size="sm" onClick={() => setShowIepsModal(false)}>
                
                {t('Cancelar')}
              </VortexButton>
              <VortexButton variant="primary" size="sm" type="submit">
                Guardar Decreto
              </VortexButton>
            </div>
          </form>
        </VortexModal>
      )}
    </>
  );
};
