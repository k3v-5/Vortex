import React from 'react';
import {
  Plus,
  Calculator,
  ShieldCheck,
  Download,
  AlertCircle,
  FileSpreadsheet,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexValidatedInput,
  VortexEnterpriseDataGrid,
  VortexDataGridColumn,
  VortexCopyChip,
  VortexSpinner,
  VortexSelect,
  VortexCheckbox,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  OperatorWageScaleDto,
  OperatorWageMatrixRuleDto,
  OperatorSuaAffiliationMovementDto,
  OperatorDebtBalanceDto,
  TripCompensationResultDto,
} from '../../types/modular-engine';
import { scaleColumns, ruleColumns, suaColumns } from './operatorCompensationColumns';

interface OperatorCompensationTabsContentProps {
  activeTab: string;
  selectedCompanyId: number;
  isLoadingData: boolean;
  wageScales: OperatorWageScaleDto[];
  matrixRules: OperatorWageMatrixRuleDto[];
  suaMovements: OperatorSuaAffiliationMovementDto[];
  debts: OperatorDebtBalanceDto[];
  debtColumns: VortexDataGridColumn<OperatorDebtBalanceDto>[];
  setIsScaleModalOpen: (open: boolean) => void;
  setIsRuleModalOpen: (open: boolean) => void;
  setIsSuaModalOpen: (open: boolean) => void;
  setIsDebtModalOpen: (open: boolean) => void;
  handleExportSua: () => void;
  simSelectedScaleId: number;
  setSimSelectedScaleId: (id: number) => void;
  simLoadedKm: number;
  setSimLoadedKm: (km: number) => void;
  simEmptyKm: number;
  setSimEmptyKm: (km: number) => void;
  simIsHazMat: boolean;
  setSimIsHazMat: (val: boolean) => void;
  simIsFullDouble: boolean;
  setSimIsFullDouble: (val: boolean) => void;
  simIsBorderTransfer: boolean;
  setSimIsBorderTransfer: (val: boolean) => void;
  simIsPrimaryOperator: boolean;
  setSimIsPrimaryOperator: (val: boolean) => void;
  simEmployeeId: number;
  setSimEmployeeId: (id: number) => void;
  simResult: TripCompensationResultDto | null;
  handleCalculateTrip: () => void;
  activeBrowserKey: string | null;
  setActiveBrowserKey: (key: string | null) => void;
}

export const OperatorCompensationTabsContent: React.FC<OperatorCompensationTabsContentProps> = ({
  activeTab,
  selectedCompanyId,
  isLoadingData,
  wageScales,
  matrixRules,
  suaMovements,
  debts,
  debtColumns,
  setIsScaleModalOpen,
  setIsRuleModalOpen,
  setIsSuaModalOpen,
  setIsDebtModalOpen,
  handleExportSua,
  simSelectedScaleId,
  setSimSelectedScaleId,
  simLoadedKm,
  setSimLoadedKm,
  simEmptyKm,
  setSimEmptyKm,
  simIsHazMat,
  setSimIsHazMat,
  simIsFullDouble,
  setSimIsFullDouble,
  simIsBorderTransfer,
  setSimIsBorderTransfer,
  simIsPrimaryOperator,
  setSimIsPrimaryOperator,
  simEmployeeId,
  setSimEmployeeId,
  simResult,
  handleCalculateTrip,
  activeBrowserKey,
  setActiveBrowserKey,
}) => (
  <>
    {activeTab === 'scales' && (
      <div className="space-y-6">
        <VortexBlockShell businessRulesKey="billing" title="Catálogo de Tabuladores de Pago por Carretera">
          <div className="flex justify-between items-center mb-4">
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Estructura tarifaria por tipo de viaje, configuración de semirremolque y kilometraje.
            </p>
            <VortexButton variant="primary" size="md" onClick={() => setIsScaleModalOpen(true)}>
              <Plus className="w-4 h-4 mr-1.5" /> Nuevo Tabulador
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={scaleColumns}
              data={wageScales}
              title="Tabuladores Registrados"
              exportFileName="Tabuladores_Pago_Operadores"
            />
          )}
        </VortexBlockShell>

        <VortexBlockShell title="Matriz de Reglas Salariales por Tramo Kilométrico">
          <div className="flex justify-between items-center mb-4">
            <p className="text-sm text-[var(--vtx-textMuted)]">
              Tarifas de compensación por kilómetro cargado, vacío, bonos HazMat y articulado Full.
            </p>
            <VortexButton variant="primary" size="md" onClick={() => setIsRuleModalOpen(true)}>
              <Plus className="w-4 h-4 mr-1.5" /> Agregar Regla Salarial
            </VortexButton>
          </div>

          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={ruleColumns}
              data={matrixRules}
              title="Matriz de Tarifas por KM"
              exportFileName="Matriz_Tarifas_KM_Operador"
            />
          )}
        </VortexBlockShell>
      </div>
    )}

    {activeTab === 'simulator' && (
      <VortexBlockShell title="Simulador Interactivo de Liquidación Salarial de Viaje">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 space-y-4">
            <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2">
              <Calculator className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" /> Parámetros del Viaje
            </h3>

            <div>
              <label className="text-xs text-[var(--vtx-textMuted)] block mb-1">Tabulador Aplicable</label>
              <VortexSelect
                value={simSelectedScaleId}
                onChange={(val) => setSimSelectedScaleId(Number(val))}
                className="w-full bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderStrong)] text-sm text-[var(--vtx-textPrimary)] rounded-lg p-2"
              >
                {wageScales.map((s) => (
                  <option key={s.id} value={s.id}>
                    [{s.code}] {s.name}
                  </option>
                ))}
              </VortexSelect>
            </div>

            <div className="grid grid-cols-2 gap-4">
              <VortexValidatedInput
                label="KM Cargados"
                ruleType="DECIMAL"
                value={String(simLoadedKm)}
                onChange={(val) => setSimLoadedKm(Number(val))}
              />
              <VortexValidatedInput
                label="KM Vacíos"
                ruleType="DECIMAL"
                value={String(simEmptyKm)}
                onChange={(val) => setSimEmptyKm(Number(val))}
              />
            </div>

            <div className="space-y-2 border-t border-[var(--vtx-borderStrong)] pt-3">
              <VortexCheckbox
                checked={simIsHazMat}
                onChange={(chk) => setSimIsHazMat(chk)}
                label="Transporte de Materiales Peligrosos (HazMat)"
              />
              <VortexCheckbox
                checked={simIsFullDouble}
                onChange={(chk) => setSimIsFullDouble(chk)}
                label="Configuración Articulada Doble (Full T3-S2-R4)"
              />
              <VortexCheckbox
                checked={simIsBorderTransfer}
                onChange={(chk) => setSimIsBorderTransfer(chk)}
                label="Cruce Fronterizo / Transfer B1"
              />
              <VortexCheckbox
                checked={simIsPrimaryOperator}
                onChange={(chk) => setSimIsPrimaryOperator(chk)}
                label="Operador Titular (vs Ayudante)"
              />
            </div>

            <VortexValidatedInput
              label="ID de Colaborador (Para verificación de adeudos)"
              ruleType="DECIMAL"
              value={String(simEmployeeId)}
              onChange={(val) => setSimEmployeeId(Number(val))}
            />

            <VortexButton variant="primary" size="md" onClick={handleCalculateTrip}>
              <Calculator className="w-4 h-4 mr-1.5" /> Calcular Sueldo del Viaje
            </VortexButton>
          </div>

          <div className="bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderStrong)] rounded-xl p-5 flex flex-col justify-between">
            <div>
              <h3 className="text-base font-bold text-[var(--vtx-textPrimary)] flex items-center gap-2 mb-4">
                <ShieldCheck className="w-4 h-4 text-[var(--vtx-semanticOkText)]" /> Desglose de Liquidación
              </h3>

              {simResult ? (
                <div className="space-y-3">
                  <div className="flex justify-between items-baseline border-b border-[var(--vtx-borderStrong)] pb-3">
                    <span className="text-sm text-[var(--vtx-textMuted)]">Total a Liquidar:</span>
                    <span className="text-3xl font-mono font-bold text-[var(--vtx-semanticOkText)]">
                      ${simResult.totalPay.toFixed(2)} MXN
                    </span>
                  </div>

                  <div className="grid grid-cols-2 gap-2 text-xs font-mono text-[var(--vtx-textSecondary)]">
                    <div>Tarifa Cargado: ${simResult.ratePerKmLoaded.toFixed(2)}/km</div>
                    <div>Tarifa Vacío: ${simResult.ratePerKmEmpty.toFixed(2)}/km</div>
                    {simResult.hazMatBonus > 0 && (
                      <div className="text-[var(--vtx-semanticWarnText)]">Bono HazMat: +${simResult.hazMatBonus.toFixed(2)}</div>
                    )}
                    {simResult.fullDoubleBonus > 0 && (
                      <div className="text-[var(--vtx-semanticCritText)]">Bono Full: +${simResult.fullDoubleBonus.toFixed(2)}</div>
                    )}
                    {simResult.borderTransferBonus > 0 && (
                      <div className="text-[var(--vtx-semanticCryoText)]">Bono Transfer: +${simResult.borderTransferBonus.toFixed(2)}</div>
                    )}
                  </div>

                  {simResult.hasDebtHold && (
                    <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-[var(--vtx-semanticCritText)] text-xs flex items-start gap-2">
                      <AlertCircle className="w-4 h-4 shrink-0 mt-0.5" />
                      <div>
                        <div className="font-bold">Retención por Adeudo Activo</div>
                        <div>{simResult.debtHoldMessage}</div>
                      </div>
                    </div>
                  )}

                  <div className="pt-3 border-t border-[var(--vtx-borderStrong)]">
                    <div className="text-[11px] text-[var(--vtx-textMuted)]">Firma Criptográfica de Cálculo:</div>
                    <VortexCopyChip value={simResult.auditDigest} />
                  </div>
                </div>
              ) : (
                <div className="text-center py-12 text-[var(--vtx-textMuted)]">
                  Ajuste los parámetros y haga clic en Calcular Sueldo para simular la liquidación.
                </div>
              )}
            </div>
          </div>
        </div>
      </VortexBlockShell>
    )}

    {activeTab === 'sua' && (
      <VortexBlockShell title="Mesa de Movimientos Afiliatorios ante el IMSS / SUA">
        <div className="flex flex-col md:flex-row justify-between items-start md:items-center gap-3 mb-4">
          <p className="text-sm text-[var(--vtx-textMuted)]">
            Registro formal de Altas, Bajas y Modificaciones Salariales conforme a la LSS con exportación oficial en lote.
          </p>
          <div className="flex items-center gap-2">
            <VortexButton variant="secondary" size="md" onClick={handleExportSua}>
              <Download className="w-4 h-4 mr-1.5" /> Exportar Lote SUA (.txt)
            </VortexButton>
            <VortexButton variant="primary" size="md" onClick={() => setIsSuaModalOpen(true)}>
              <Plus className="w-4 h-4 mr-1.5" /> Nuevo Movimiento
            </VortexButton>
          </div>
        </div>

        {isLoadingData ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : (
          <VortexEnterpriseDataGrid
            columns={suaColumns}
            data={suaMovements}
            title="Movimientos Registrados"
            exportFileName="Movimientos_SUA_IMSS"
          />
        )}
      </VortexBlockShell>
    )}

    {activeTab === 'debts' && (
      <VortexBlockShell title="Mesa de Control y Deducciones por Adeudo de Operadores">
        <div className="flex justify-between items-center mb-4">
          <p className="text-sm text-[var(--vtx-textMuted)]">
            Seguimiento a saldos por déficit de diésel, daños, anticipos y retenciones en liquidación.
          </p>
          <VortexButton variant="primary" size="md" onClick={() => setIsDebtModalOpen(true)}>
            <Plus className="w-4 h-4 mr-1.5" /> Registrar Adeudo
          </VortexButton>
        </div>

        {isLoadingData ? (
          <div className="p-8 flex justify-center"><VortexSpinner /></div>
        ) : (
          <VortexEnterpriseDataGrid
            columns={debtColumns}
            data={debts}
            title="Padrón de Adeudos"
            exportFileName="Adeudos_Operadores_Vortex"
          />
        )}
      </VortexBlockShell>
    )}

    {activeTab === 'browsers' && (
      <div className="space-y-6">
        <div className="grid grid-cols-2 md:grid-cols-4 gap-3">
          {[
            { key: 'brw-actualiza-salario-trabajadores-masivo', label: 'Actualización Masiva Salarios' },
            { key: 'brw-movimiento-trabajadores-sua', label: 'Movimientos SUA & IDSE' },
            { key: 'brw-registrar-convenio-operador-masivo', label: 'Asignación Convenios' },
            { key: 'brw-cambio-impuestos-operador', label: 'Cambios de Régimen Fiscal' },
            { key: 'brw-reporte-operadores-por-impuesto', label: 'Reporte Impuestos & Subsidio' },
            { key: 'brw-historico-trabajadores-bajas', label: 'Histórico Bajas & Finiquitos' },
          ].map((b) => (
            <VortexButton
              key={b.key}
              variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
              onClick={() => setActiveBrowserKey(b.key)}
              className="!flex !flex-col !items-start !justify-start !h-auto p-3 text-left w-full"
            >
              <FileSpreadsheet className="w-4 h-4 mb-1 text-[var(--vtx-semanticCryoText)]" />
              <span>{b.label}</span>
            </VortexButton>
          ))}
        </div>

        {activeBrowserKey ? (
          <VortexBlockShell title={`Consulta Dinámica: ${activeBrowserKey}`}>
            <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={selectedCompanyId} />
          </VortexBlockShell>
        ) : (
          <div className="text-center py-10 text-[var(--vtx-textMuted)]">
            Seleccione una consulta arriba para visualizar la grilla tabular con filtros avanzados y exportación a Excel.
          </div>
        )}
      </div>
    )}
  </>
);
