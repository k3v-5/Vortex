import { useMemo } from 'react';
import {
  Plus,
  RefreshCw,
  Building2,
  FileSpreadsheet,
  Landmark,
  CheckCircle2,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTable,
  VortexInput,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  TaxWithholdingBracketDto,
  SocialSecurityRateDto,
  CanacarTariffDto,
  SeniorityFactorDto,
  StatutoryReferenceDto,
  BimonthlyVariableSbcDto,
} from '../../types/modular-engine';
import {
  buildTaxBracketColumns,
  buildImssRateColumns,
  buildSeniorityFactorColumns,
  buildVariabilityColumns,
} from './payrollFiscalColumns';
import { PayrollFiscalTabId } from './types';

interface PayrollFiscalTabsContentProps {
  activeTab: PayrollFiscalTabId;
  taxBrackets: TaxWithholdingBracketDto[];
  selectedPeriodicity: string;
  onPeriodicityChange: (val: string) => void;
  bracketSearch: string;
  onBracketSearchChange: (val: string) => void;
  onOpenNewBracketModal: () => void;
  imssRates: SocialSecurityRateDto[];
  onEditRate: (r: SocialSecurityRateDto) => void;
  canacarTariffs: CanacarTariffDto[];
  seniorityFactors: SeniorityFactorDto[];
  statutoryRefs: StatutoryReferenceDto[];
  onOpenNewRefModal: () => void;
  onEditRefModal: (ref: StatutoryReferenceDto) => void;
  selectedBimester: number;
  onBimesterChange: (val: number) => void;
  onCalculateVariability: () => void;
  onOpenApplyVariabilityModal: () => void;
  variabilityRecords: BimonthlyVariableSbcDto[];
}

export function PayrollFiscalTabsContent({
  activeTab,
  taxBrackets,
  selectedPeriodicity,
  onPeriodicityChange,
  bracketSearch,
  onBracketSearchChange,
  onOpenNewBracketModal,
  imssRates,
  onEditRate,
  canacarTariffs,
  seniorityFactors,
  statutoryRefs,
  onOpenNewRefModal,
  onEditRefModal,
  selectedBimester,
  onBimesterChange,
  onCalculateVariability,
  onOpenApplyVariabilityModal,
  variabilityRecords,
}: PayrollFiscalTabsContentProps) {
  const { t: vt } = useVortexI18n();
  const taxBracketColumns = useMemo(() => buildTaxBracketColumns(), []);
  const imssRateColumns = useMemo(() => buildImssRateColumns(onEditRate), [onEditRate]);
  const seniorityFactorColumns = useMemo(() => buildSeniorityFactorColumns(), []);
  const variabilityColumns = useMemo(() => buildVariabilityColumns(), []);

  return (
    <>
      {activeTab === 'isr' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl">
            <div className="flex items-center gap-2">
              <span className="text-xs text-[var(--vtx-textMuted)]">Periodicidad:</span>
              <div className="w-40">
                <VortexSelect
                  value={selectedPeriodicity}
                  onChange={(val) => onPeriodicityChange(String(val))}
                  options={[
                    { value: 'Weekly', label: 'Semanal' },
                    { value: 'Biweekly', label: 'Quincenal' },
                    { value: 'Monthly', label: 'Mensual' },
                  ]}
                />
              </div>
            </div>

            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-64">
                <VortexInput
                  placeholder={vt('Filtrar rangos...')}
                  value={bracketSearch}
                  onChange={onBracketSearchChange}
                />
              </div>

              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenNewBracketModal}
              >
                Nuevo Rango
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={taxBrackets}
            columns={taxBracketColumns}
            emptyMessage="No se encontraron rangos de impuestos."
          />
        </div>
      )}

      {activeTab === 'imss' && (
        <div className="space-y-4">
          <div className="flex items-center justify-between bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl text-xs">
            <div>
              <div className="font-bold text-[var(--vtx-textPrimary)]">Ramas de Seguro Obrero-Patronal IMSS e Infonavit</div>
              <p className="text-[var(--vtx-textMuted)] text-[11px] mt-0.5">
                Tasas porcentuales aplicables sobre el Salario Base de Cotización (SBC) o Salario Diario Integrado (SDI).
              </p>
            </div>
          </div>

          <VortexDataTable
            data={imssRates}
            columns={imssRateColumns}
            emptyMessage="No se encontraron cuotas del IMSS."
          />
        </div>
      )}

      {activeTab === 'canacar' && (
        <div className="space-y-6">
          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <Building2 className="w-4 h-4 text-[var(--vtx-accentPrimary)]" />
                <span>Convenio IMSS-CANACAR para Operadores de Autotransporte Federal</span>
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Salarios base convenidos y compensaciones por kilometraje y maniobras en patios.
              </p>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              {canacarTariffs.map((t) => (
                <div key={t.id} className="bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-2">
                  <div className="flex items-center justify-between">
                    <span className="font-mono text-[10px] text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticCryoBorder)]">
                      {t.operatorCategoryCode}
                    </span>
                    <span className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{t.agreementOfficialFolio}</span>
                  </div>
                  <div className="font-bold text-[var(--vtx-textPrimary)] text-sm">{t.operatorCategoryName}</div>
                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] space-y-1 text-xs">
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>SBC Base Diario Convenido:</span>
                      <strong className="text-[var(--vtx-semanticOkText)] font-mono">${t.baseAgreedSbcDaily.toFixed(2)}</strong>
                    </div>
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>Compensación por Km:</span>
                      <strong className="text-[var(--vtx-textPrimary)] font-mono">${t.perKmCompensationRate.toFixed(2)} / km</strong>
                    </div>
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>Bono por Maniobra Local:</span>
                      <strong className="text-[var(--vtx-textPrimary)] font-mono">${t.localTripFactorBonus.toFixed(2)}</strong>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
            <div>
              <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                <FileSpreadsheet className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                <span>Factores de Integración Legal LFT (Reforma Vacaciones Dignas)</span>
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                Factor = (365 días + 15 días aguinaldo + (días vacaciones * 25% prima)) / 365.
              </p>
            </div>

            <VortexDataTable
              data={seniorityFactors}
              columns={seniorityFactorColumns}
              emptyMessage="No se encontraron factores de integración legal."
            />
          </div>

          <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-xl p-5 shadow-lg space-y-4">
            <div className="flex items-center justify-between">
              <div>
                <h3 className="text-sm font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
                  <Landmark className="w-4 h-4 text-[var(--vtx-semanticWarnText)]" />
                  <span>Valores Legales de Referencia (UMA, UMI, Salarios Mínimos)</span>
                </h3>
                <p className="text-xs text-[var(--vtx-textMuted)] mt-0.5">
                  Límites y referencias normativas para exenciones de previsión social y topes de cotización IMSS (25 UMAs).
                </p>
              </div>
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={onOpenNewRefModal}
              >
                Nueva Referencia
              </VortexButton>
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
              {statutoryRefs.map((ref) => (
                <div key={ref.id} className="bg-[var(--vtx-bgCanvas)] border border-[var(--vtx-borderDefault)] rounded-xl p-4 space-y-2">
                  <div className="flex items-center justify-between">
                    <span className="font-mono text-xs font-black text-[var(--vtx-semanticWarnText)] bg-[var(--vtx-semanticWarnBg)] px-2 py-0.5 rounded border border-[var(--vtx-semanticWarnBorder)]">
                      {ref.referenceTypeCode}
                    </span>
                    <VortexButton
                      variant="ghost"
                      size="xs"
                      onClick={() => onEditRefModal(ref)}
                    >
                      
                      {vt('Editar')}
                    </VortexButton>
                  </div>
                  <div className="font-bold text-[var(--vtx-textPrimary)] text-xs">{ref.referenceName}</div>
                  <div className="pt-2 border-t border-[var(--vtx-borderDefault)] space-y-1 text-xs">
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>Diario:</span>
                      <strong className="text-[var(--vtx-textPrimary)] font-mono">${ref.dailyAmount.toFixed(2)}</strong>
                    </div>
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>Mensual:</span>
                      <strong className="text-[var(--vtx-textSecondary)] font-mono">${ref.monthlyAmount.toFixed(2)}</strong>
                    </div>
                    <div className="flex justify-between text-[var(--vtx-textMuted)]">
                      <span>Vigencia:</span>
                      <span className="text-[var(--vtx-textMuted)] font-mono text-[11px]">{new Date(ref.effectiveDateUtc).toLocaleDateString()}</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </div>
      )}

      {activeTab === 'variability' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row items-start sm:items-center justify-between gap-3 bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] p-4 rounded-xl">
            <div className="flex items-center gap-3">
              <span className="text-xs text-[var(--vtx-textMuted)]">Bimestre:</span>
              <div className="w-36">
                <VortexSelect
                  value={selectedBimester}
                  onChange={(val) => onBimesterChange(Number(val))}
                  options={[1, 2, 3, 4, 5, 6].map((b) => ({ value: b, label: `Bimestre ${b}` }))}
                />
              </div>
            </div>

            <div className="flex items-center gap-3">
              <VortexButton
                variant="primary"
                size="sm"
                icon={RefreshCw}
                onClick={onCalculateVariability}
              >
                Calcular Bimestre
              </VortexButton>

              <VortexButton
                variant="success"
                size="sm"
                icon={CheckCircle2}
                onClick={onOpenApplyVariabilityModal}
              >
                Aplicar SBC & Generar SUA
              </VortexButton>
            </div>
          </div>

          <VortexDataTable
            data={variabilityRecords}
            columns={variabilityColumns}
            emptyMessage="No se encontraron registros de variabilidad."
          />
        </div>
      )}
    </>
  );
}
