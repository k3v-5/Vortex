import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexEmptyState,
  VortexSelect,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  PayrollImssVariabilityRecordDto,
  PayrollSuaInfonavitConfrontaDto,
  StatePayrollTaxConfigDto,
  PayrollCostCenterItemDto,
  CrossBorderPayrollBatchDto,
  OperatorSalaryBandCategoryDto,
} from '../../types/modular-engine';
import { variabilityColumns, confrontaColumns } from './payrollTaxAuditColumns';
import { PayrollRunsAndTaxAuditTabId } from './types';
import {
  Sliders,
  FileSpreadsheet,
  PlusCircle,
} from 'lucide-react';

export interface PayrollTaxAuditTabsContentProps {
  activeTab: PayrollRunsAndTaxAuditTabId;
  variabilityRecords: PayrollImssVariabilityRecordDto[];
  varBiMonth: number;
  setVarBiMonth: (val: number) => void;
  handleRunVariabilityCalc: () => void;
  confrontaRecords: PayrollSuaInfonavitConfrontaDto[];
  confrontaMonth: number;
  setConfrontaMonth: (val: number) => void;
  setShowImportConfrontaModal: (show: boolean) => void;
  stateTaxConfigs: StatePayrollTaxConfigDto[];
  costCenters: PayrollCostCenterItemDto[];
  setShowStateTaxModal: (show: boolean) => void;
  crossBorderBatches: CrossBorderPayrollBatchDto[];
  salaryBands: OperatorSalaryBandCategoryDto[];
  setShowCrossBorderModal: (show: boolean) => void;
  setShowSalaryBandModal: (show: boolean) => void;
}

export const PayrollTaxAuditTabsContent: React.FC<PayrollTaxAuditTabsContentProps> = ({
  activeTab,
  variabilityRecords,
  varBiMonth,
  setVarBiMonth,
  handleRunVariabilityCalc,
  confrontaRecords,
  confrontaMonth,
  setConfrontaMonth,
  setShowImportConfrontaModal,
  stateTaxConfigs,
  costCenters,
  setShowStateTaxModal,
  crossBorderBatches,
  salaryBands,
  setShowCrossBorderModal,
  setShowSalaryBandModal,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'variability') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title="Variabilidad Bimestral IMSS (Art. 28 y 34 LSS)"
          subtitle={t('Determinación de percepciones variables para modificación de salario bimestral ante IDSE')}
          headerExtra={
            <div className="flex items-center gap-3">
              <VortexSelect
                value={varBiMonth}
                onChange={(val) => setVarBiMonth(Number(val))}
                options={[
                  { value: 1, label: '1er Bimestre (Ene-Feb)' },
                  { value: 2, label: '2do Bimestre (Mar-Abr)' },
                  { value: 3, label: '3er Bimestre (May-Jun)' },
                  { value: 4, label: '4to Bimestre (Jul-Ago)' },
                  { value: 5, label: '5to Bimestre (Sep-Oct)' },
                  { value: 6, label: '6to Bimestre (Nov-Dic)' },
                ]}
              />
              <VortexButton
                variant="primary"
                size="sm"
                onClick={handleRunVariabilityCalc}
                icon={Sliders}
              >
                Calcular Variabilidad
              </VortexButton>
            </div>
          }
        >
          <VortexDataTable<PayrollImssVariabilityRecordDto>
            data={variabilityRecords}
            rowKey="id"
            emptyText="No hay registros de variabilidad para este bimestre. Haga clic en 'Calcular Variabilidad'."
            columns={variabilityColumns}
          />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'confronta') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          title={t('Confronta SUA vs IMSS vs Nómina Interna')}
          subtitle={t('Auditoría de cédulas de emisión mensual IMSS y amortizaciones de crédito Infonavit')}
          headerExtra={
            <div className="flex items-center gap-3">
              <VortexSelect
                value={confrontaMonth}
                onChange={(val) => setConfrontaMonth(Number(val))}
                options={Array.from({ length: 12 }, (_, i) => ({
                  value: i + 1,
                  label: `Mes ${i + 1}`,
                }))}
              />
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => setShowImportConfrontaModal(true)}
                icon={FileSpreadsheet}
              >
                Importar SUA / EBA
              </VortexButton>
            </div>
          }
        >
          <VortexDataTable<PayrollSuaInfonavitConfrontaDto>
            data={confrontaRecords}
            rowKey="id"
            emptyText="No hay confrontas registradas para este periodo. Importe el archivo SUA/EBA para auditar diferencias."
            columns={confrontaColumns}
          />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'stateTaxes') {
    return (
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <VortexBlockShell
          title="Tasas de Impuesto Estatal s/ Nómina (ISN)"
          subtitle={t('Configuración federativa y sobretasas ecológicas o de fomento educativo')}
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowStateTaxModal(true)}
              icon={PlusCircle}
            >
              Configurar Estado
            </VortexButton>
          }
        >
          <div className="divide-y divide-[var(--vtx-borderDefault)]">
            {stateTaxConfigs.map((tax) => (
              <div key={tax.id} className="flex items-center justify-between p-4">
                <div>
                  <div className="font-semibold text-[var(--vtx-textPrimary)]">
                    {tax.stateName} ({tax.stateCode})
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">
                    Clave Tesorería: {tax.legalTreasuryKey} | Sobretasa: {tax.surchargeOrEcologicalRatePercentage}%
                  </div>
                </div>
                <div className="text-right">
                  <div className="text-lg font-bold text-[var(--vtx-semanticOkText)]">{tax.totalEffectiveRate}%</div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">Tasa efectiva</div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title={t('Distribución Contable por Centro de Costos')}
          subtitle={t('Imputación contable de percepciones y deducciones de la nómina')}
        >
          <div className="divide-y divide-[var(--vtx-borderDefault)]">
            {costCenters.map((cc) => (
              <div key={cc.id} className="flex items-center justify-between p-4">
                <div>
                  <div className="font-semibold text-[var(--vtx-textPrimary)]">{cc.costCenterName}</div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">
                    {cc.costCenterCode} | Cuenta Contable: {cc.accountingLedgerAccount}
                  </div>
                </div>
                <div className="text-right">
                  <div className="text-sm font-bold text-[var(--vtx-textPrimary)]">
                    ${cc.totalNetAllocated.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                  </div>
                  <div className="text-xs text-[var(--vtx-textMuted)]">Neto imputado</div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'crossBorder') {
    return (
      <div className="grid grid-cols-1 gap-6 lg:grid-cols-2">
        <VortexBlockShell
          title={t('Lotes de Nómina Transfronteriza (USA)')}
          subtitle={t('Cruces internacionales transfer Laredo/Pharr en moneda USD')}
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowCrossBorderModal(true)}
              icon={PlusCircle}
            >
              Nuevo Lote USA
            </VortexButton>
          }
        >
          <div className="divide-y divide-[var(--vtx-borderDefault)]">
            {crossBorderBatches.length === 0 ? (
              <VortexEmptyState
                title="Sin lotes transfronterizos"
                description="Genere un lote de dispersión para operadores transfer binacionales."
              />
            ) : (
              crossBorderBatches.map((b) => (
                <div key={b.id} className="p-4">
                  <div className="flex items-center justify-between">
                    <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.batchFolio}</span>
                    <VortexStatusBadge
                      status={b.paymentStatus === 'DispersadoAch' ? 'OK' : 'INFO'}
                      labelOverride={b.paymentStatus}
                    />
                  </div>
                  <div className="mt-1 text-sm text-[var(--vtx-textSecondary)]">{b.description}</div>
                  <div className="mt-2 flex items-center justify-between text-xs text-[var(--vtx-textMuted)]">
                    <span>{b.totalDriversCount} operadores transfer</span>
                    <span className="font-bold text-[var(--vtx-semanticOkText)]">
                      ${b.totalNetPayableUsd.toLocaleString('en-US', { minimumFractionDigits: 2 })} USD
                    </span>
                  </div>
                  <div className="mt-1 text-xs text-[var(--vtx-textMuted)]">
                    T/C DOF: ${b.exchangeRateUsdMxn.toFixed(4)} | Eqv: ${b.totalGrossMxnEquivalent.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                  </div>
                </div>
              ))
            )}
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          title="Tabulador Salarial y Rendimiento Operadores"
          subtitle="Tarifas por kilómetro, sueldo base semanal y bonos por rendimiento diésel"
          headerExtra={
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowSalaryBandModal(true)}
              icon={PlusCircle}
            >
              Nueva Categoría
            </VortexButton>
          }
        >
          <div className="divide-y divide-[var(--vtx-borderDefault)]">
            {salaryBands.map((band) => (
              <div key={band.id} className="p-4">
                <div className="flex items-center justify-between">
                  <span className="font-semibold text-[var(--vtx-textPrimary)]">{band.categoryName}</span>
                  <span className="text-xs font-mono text-[var(--vtx-textMuted)]">{band.categoryCode}</span>
                </div>
                <div className="mt-1 text-xs text-[var(--vtx-textSecondary)]">Operación: {band.operationType}</div>
                <div className="mt-2 grid grid-cols-3 gap-2 text-xs">
                  <div>
                    <span className="text-[var(--vtx-textMuted)]">Sueldo Base Sem: </span>
                    <span className="font-medium text-[var(--vtx-textPrimary)]">${band.baseSalaryWeekly.toFixed(2)}</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)]">Tarifa / Km: </span>
                    <span className="font-medium text-[var(--vtx-textPrimary)]">${band.ratePerKilometer.toFixed(2)}</span>
                  </div>
                  <div>
                    <span className="text-[var(--vtx-textMuted)]">Bono Diésel: </span>
                    <span className="font-medium text-[var(--vtx-semanticOkText)]">${band.fuelBonusAmountPerTarget.toFixed(2)}</span>
                  </div>
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
