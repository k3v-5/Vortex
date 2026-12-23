import React from 'react';
import { Search, Plus } from 'lucide-react';
import {
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import {
  EmployeeSeveranceSettlementDto,
  CalculateSeveranceSettlementDto,
  SeveranceSeparationCauseCatalogDto,
} from '../../types/modular-engine';
import {
  causeColumns,
  formatCurrency,
  formatDate,
} from './employeeSeveranceColumns';
import { EmployeeSeveranceCalculatorTab } from './EmployeeSeveranceCalculatorTab';

interface EmployeeSeveranceTabsProps {
  activeTab: 'settlements' | 'calculator' | 'approvals' | 'agreements' | 'causes';
  setActiveTab: (tab: any) => void;
  loading: boolean;
  settlements: EmployeeSeveranceSettlementDto[];
  filteredSettlements: EmployeeSeveranceSettlementDto[];
  separationCauses: SeveranceSeparationCauseCatalogDto[];
  settlementColumns: any[];
  searchTerm: string;
  setSearchTerm: (val: string) => void;
  statusFilter: string;
  setStatusFilter: (val: string) => void;
  terminationTypeFilter: string;
  setTerminationTypeFilter: (val: string) => void;
  // Calculator
  calcForm: CalculateSeveranceSettlementDto;
  setCalcForm: React.Dispatch<React.SetStateAction<CalculateSeveranceSettlementDto>>;
  simulationResult: EmployeeSeveranceSettlementDto | null;
  onSimulateCalculation: () => void;
  onSaveCalculation: () => void;
  // Approvals
  onApprove: (settlementId: number, isLegal: boolean) => void;
  // Agreements
  onRatifyAgreement: (agreementId: number) => void;
}

export const EmployeeSeveranceTabs: React.FC<EmployeeSeveranceTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  settlements,
  filteredSettlements,
  separationCauses,
  settlementColumns,
  searchTerm,
  setSearchTerm,
  statusFilter,
  setStatusFilter,
  terminationTypeFilter,
  setTerminationTypeFilter,
  calcForm,
  setCalcForm,
  simulationResult,
  onSimulateCalculation,
  onSaveCalculation,
  onApprove,
  onRatifyAgreement,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'settlements' && (
        <div className="space-y-4">
          <div className="flex flex-col sm:flex-row gap-3 items-center justify-between bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
            <div className="flex items-center gap-3 w-full sm:w-auto">
              <div className="w-72">
                <VortexInput
                  placeholder={t('Buscar por colaborador, número o folio...')}
                  value={searchTerm}
                  onChange={(val) => setSearchTerm(val)}
                  icon={Search}
                />
              </div>

              <div className="w-48">
                <VortexSelect
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'Calculado', label: 'Calculado' },
                    { value: 'AprobadoRRHH', label: 'Aprobado RRHH' },
                    { value: 'AutorizadoLegal', label: 'Autorizado Legal' },
                    { value: 'DispersadoTesoreria', label: 'Dispersado Tesorería' },
                    { value: 'RatificadoCFCRL', label: 'Ratificado CFCRL' },
                  ]}
                />
              </div>

              <div className="w-56">
                <VortexSelect
                  value={terminationTypeFilter}
                  onChange={(val) => setTerminationTypeFilter(val)}
                  options={[
                    { value: '', label: 'Todas las Causas' },
                    { value: 'RenunciaVoluntaria', label: 'Renuncia Voluntaria' },
                    { value: 'DespidoInjustificadoArt48', label: 'Despido Injustificado (Art. 48)' },
                    { value: 'SeparacionJustificadaArt47', label: 'Separación Justificada (Art. 47)' },
                    { value: 'MutuoConsentimiento', label: 'Mutuo Consentimiento' },
                  ]}
                />
              </div>
            </div>

            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setActiveTab('calculator')}
            >
              Nuevo Finiquito / Liquidación
            </VortexButton>
          </div>

          <VortexDataTable
            data={filteredSettlements}
            columns={settlementColumns}
            emptyMessage="No se encontraron registros de finiquitos o liquidaciones para los filtros seleccionados."
          />
        </div>
      )}

      {activeTab === 'calculator' && (
        <EmployeeSeveranceCalculatorTab
          loading={loading}
          calcForm={calcForm}
          setCalcForm={setCalcForm}
          simulationResult={simulationResult}
          onSimulateCalculation={onSimulateCalculation}
          onSaveCalculation={onSaveCalculation}
        />
      )}

      {activeTab === 'approvals' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm flex items-center justify-between">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Bandeja de Autorizaciones Multinivel</h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Flujo de firmas: Recursos Humanos &rarr; Dirección Jurídica (obligatorio en régimen especializado) &rarr; Tesorería SPEI.
              </p>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            {settlements
              .filter((s) => s.status === 'Calculado' || s.status === 'AprobadoRRHH')
              .map((item) => (
                <div key={item.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
                  <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-2">
                    <div>
                      <span className="font-bold text-[var(--vtx-textPrimary)]">{item.settlementFolio}</span>
                      <div className="text-xs text-[var(--vtx-textMuted)]">
                        {item.employeeFullName} ({item.employeeNumber})
                      </div>
                    </div>
                    <VortexStatusBadge status={item.status} />
                  </div>

                  <div className="grid grid-cols-2 gap-2 text-xs text-[var(--vtx-textSecondary)]">
                    <div>Causa: <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.terminationType}</span></div>
                    <div>Puesto: <span className="font-semibold text-[var(--vtx-textPrimary)]">{item.jobPosition}</span></div>
                    <div>Bruto: <span className="font-semibold text-[var(--vtx-textPrimary)]">{formatCurrency(item.grossSeveranceAmount)}</span></div>
                    <div>Neto: <span className="font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(item.netSeveranceAmountToPay)}</span></div>
                  </div>

                  <div className="border-t border-[var(--vtx-borderDefault)] pt-3 flex items-center justify-between">
                    <div className="text-xs text-[var(--vtx-textMuted)]">
                      {item.status === 'Calculado' && 'Esperando Vo.Bo. Recursos Humanos'}
                      {item.status === 'AprobadoRRHH' && `Aprobado por: ${item.approvedByHR || 'RRHH'}`}
                    </div>

                    <div className="flex gap-2">
                      {item.status === 'Calculado' && (
                        <VortexButton
                          size="sm"
                          variant="cryo"
                          onClick={() => onApprove(item.id, false)}
                          loading={loading} disabled={loading}
                        >
                          Aprobar RRHH
                        </VortexButton>
                      )}

                      {item.status === 'AprobadoRRHH' && (
                        <VortexButton
                          size="sm"
                          variant="primary"
                          onClick={() => onApprove(item.id, true)}
                          loading={loading} disabled={loading}
                        >
                          Vo.Bo. Jurídico
                        </VortexButton>
                      )}
                    </div>
                  </div>
                </div>
              ))}
          </div>
        </div>
      )}

      {activeTab === 'agreements' && (
        <div className="space-y-4">
          <div className="bg-[var(--vtx-bgSurface)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm flex items-center justify-between">
            <div>
              <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
                Expedientes de Ratificación ante el Centro Federal de Conciliación (CFCRL)
              </h2>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Blindaje legal, audiencias programadas y convenios ratificados con fe pública laboral.
              </p>
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {settlements
              .filter((s) => s.agreements && s.agreements.length > 0)
              .map((settlement) =>
                settlement.agreements.map((ag) => (
                  <div key={ag.id} className="bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm space-y-3">
                    <div className="flex items-center justify-between border-b border-[var(--vtx-borderDefault)] pb-2">
                      <span className="font-bold text-[var(--vtx-textPrimary)] text-sm">{ag.agreementFolio}</span>
                      <span
                        className={`text-xs px-2 py-0.5 rounded-full font-semibold ${
                          ag.ratificationStatus === 'Ratificado'
                            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
                            : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
                        }`}
                      >
                        {ag.ratificationStatus}
                      </span>
                    </div>

                    <div className="space-y-1 text-xs text-[var(--vtx-textSecondary)]">
                      <div>{t('Colaborador:')} <span className="font-semibold text-[var(--vtx-textPrimary)]">{settlement.employeeFullName}</span></div>
                      <div>Sede: <span className="font-medium text-[var(--vtx-textPrimary)]">{ag.cfcrlBranchOffice}</span></div>
                      <div>Conciliador: <span className="font-medium text-[var(--vtx-textPrimary)]">{ag.conciliatorOfficialName}</span></div>
                      <div>Audiencia: <span className="font-medium text-[var(--vtx-textPrimary)]">{formatDate(ag.scheduledAudienciaUtc)}</span></div>
                      {ag.digitalSignatureToken && (
                        <div className="text-2xs font-mono text-[var(--vtx-textMuted)] truncate mt-1">Token: {ag.digitalSignatureToken}</div>
                      )}
                    </div>

                    <div className="border-t border-[var(--vtx-borderDefault)] pt-2 flex justify-between items-center">
                      <span className="text-xs font-bold text-[var(--vtx-semanticOkText)]">{formatCurrency(settlement.netSeveranceAmountToPay)}</span>
                      {ag.ratificationStatus !== 'Ratificado' && (
                        <VortexButton
                          size="sm"
                          variant="success"
                          onClick={() => onRatifyAgreement(ag.id)}
                          loading={loading} disabled={loading}
                        >
                          Ratificar Convenio
                        </VortexButton>
                      )}
                    </div>
                  </div>
                ))
              )}
          </div>
        </div>
      )}

      {activeTab === 'causes' && (
        <div className="bg-[var(--vtx-bgSurface)] rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm overflow-hidden p-4 space-y-4">
          <div>
            <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">
              Catálogo Oficial de Terminación de Relaciones Laborales LFT
            </h2>
            <p className="text-xs text-[var(--vtx-textMuted)]">
              Fundamento legal y matriz de prestaciones obligatorias aplicables a cada causal.
            </p>
          </div>
          <VortexDataTable data={separationCauses} columns={causeColumns} />
        </div>
      )}
    </>
  );
};
