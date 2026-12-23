import React from 'react';
import { Plus, Building2, CheckCircle2, Search, Layers } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexCopyChip,
  VortexEnterpriseDataGrid,
  VortexStatusBadge, useVortexI18n,
} from '../../components/vortex';
import type { VortexDataGridColumn, VortexThemeTokens } from '../../components/vortex';
import { LookupPicker } from '../../components/modular/LookupPicker';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import type {
  ExpenseToVerifyVoucherDto,
  VerifiedExpenseReceiptDto,
  CfdiAutoKeywordRuleDto,
  YardMovementExpenseTypeDto,
  EmployeeExpenseBalanceAgreementDto,
} from '../../types/modular-engine';

interface OperationalExpenseVerificationTabsContentProps {
  activeTab: string;
  companyId: number;
  tokens: VortexThemeTokens;
  vouchers: ExpenseToVerifyVoucherDto[];
  voucherColumns: VortexDataGridColumn<ExpenseToVerifyVoucherDto>[];
  setIsVoucherModalOpen: (val: boolean) => void;
  receipts: VerifiedExpenseReceiptDto[];
  receiptColumns: VortexDataGridColumn<VerifiedExpenseReceiptDto>[];
  setIsReceiptModalOpen: (val: boolean) => void;
  keywords: CfdiAutoKeywordRuleDto[];
  setIsKeywordModalOpen: (val: boolean) => void;
  yardTypes: YardMovementExpenseTypeDto[];
  agreements: EmployeeExpenseBalanceAgreementDto[];
  setIsAgreementModalOpen: (val: boolean) => void;
  handlePayInstallment: (agreementId: string) => Promise<void>;
  activeLookupKey: string;
  setActiveLookupKey: (val: string) => void;
  activeBrowserKey: string;
  setActiveBrowserKey: (val: string) => void;
  setFeedback: (val: { type: 'ok' | 'err'; text: string } | null) => void;
}

const LOOKUP_ITEMS = [
  { key: 'pick-gastos-comprobar', label: 'Gastos a Comprobar' },
  { key: 'pick-gastos-comprobar-b1', label: 'Gastos Base 1' },
  { key: 'pick-gastos-comprobar-patio', label: 'Gastos de Patio' },
  { key: 'pick-gastos-comprobados', label: 'Gastos Comprobados' },
  { key: 'pick-trabajador-gastos-comprobar', label: 'Choferes con Gastos' },
  { key: 'pick-palabras-clave-gastos-comprobados-automaticos', label: 'Palabras Clave de Conciliación' },
  { key: 'pick-tipo-gasto-patio', label: 'Tipos de Gasto de Patio' },
];

const BROWSER_ITEMS = [
  { key: 'brw-conciliacion-cfdi-gastos', label: 'Conciliación CFDI de Gastos' },
  { key: 'brw-informe-viaticos', label: 'Informe General de Viáticos' },
  { key: 'brw-saldo-de-viaticos-a-convenio', label: 'Saldos de Viáticos a Convenio' },
  { key: 'compobacion-gastos-autoriza', label: 'Autorización de Comprobaciones' },
  { key: 'compobacion-gastos-autoriza-1', label: 'Autorización de Comprobaciones v2' },
  { key: 'compobacion-gastos-autoriza-b1', label: 'Autorización Base 1' },
];

export const OperationalExpenseVerificationTabsContent: React.FC<
  OperationalExpenseVerificationTabsContentProps
> = ({
  activeTab,
  companyId,
  tokens,
  vouchers,
  voucherColumns,
  setIsVoucherModalOpen,
  receipts,
  receiptColumns,
  setIsReceiptModalOpen,
  keywords,
  setIsKeywordModalOpen,
  yardTypes,
  agreements,
  setIsAgreementModalOpen,
  handlePayInstallment,
  activeLookupKey,
  setActiveLookupKey,
  activeBrowserKey,
  setActiveBrowserKey,
  setFeedback,
}) => {
  const { t } = useVortexI18n();
  return (
    <>
      {activeTab === 'vouchers' && (
        <VortexBlockShell
          blockId="BLK-VOUCHERS-GRID"
          code="BLK-GC-01"
          title="Partidas de Gastos por Comprobar (Carretera, Transfer B1, Patios y Cargas EFS)"
          subtitle="Electronic fuel, transfer, highway contingency, and yard expense voucher management."
          tokens={tokens}
          headerExtra={
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setIsVoucherModalOpen(true)}
            >
              Emitir Vale por Comprobar
            </VortexButton>
          }
        >
          <div className="p-4">
            <VortexEnterpriseDataGrid
              data={vouchers}
              columns={voucherColumns}
              rowKey={(r) => r.id}
              tokens={tokens}
              exportFileName={`vortex-gastos-por-comprobar-c${companyId}`}
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'receipts' && (
        <VortexBlockShell
          blockId="BLK-RECEIPTS-GRID"
          code="BLK-GC-02"
          title={t('Comprobantes Verificados, Desglose de Impuestos y Dictamen Contable')}
          subtitle="Audited CFDI invoices, tax deduction breakdown, and accounting policy vouchers."
          tokens={tokens}
          headerExtra={
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setIsReceiptModalOpen(true)}
            >
              Registrar Comprobante CFDI / Vale
            </VortexButton>
          }
        >
          <div className="p-4">
            <VortexEnterpriseDataGrid
              data={receipts}
              columns={receiptColumns}
              rowKey={(r) => r.id}
              tokens={tokens}
              exportFileName={`vortex-gastos-comprobados-c${companyId}`}
            />
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'keywords' && (
        <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
          <VortexBlockShell
            blockId="BLK-KEYWORDS"
            code="BLK-KW-03"
            title={t('Motor de Palabras Clave para Clasificación Automática CFDI')}
            subtitle="Automated semantic matching rules to classify invoice concept descriptions."
            tokens={tokens}
            headerExtra={
              <VortexButton
                tokens={tokens}
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => setIsKeywordModalOpen(true)}
              >
                Nueva Regla KW
              </VortexButton>
            }
          >
            <div className="p-4 space-y-3">
              {keywords.map((kw) => (
                <div
                  key={kw.id}
                  style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
                  className="p-3.5 rounded-[6px] border flex flex-col gap-2"
                >
                  <div className="flex items-center justify-between">
                    <div className="flex items-center gap-2">
                      <VortexCopyChip value={kw.ruleCode} tokens={tokens} />
                      <span className="text-xs font-bold" style={{ color: tokens.textPrimary }}>
                        {kw.expenseTypeClassification}
                      </span>
                    </div>
                    <VortexStatusBadge status={kw.isActive ? 'ACTIVO' : 'INACTIVO'} tokens={tokens} size="sm" />
                  </div>
                  <div
                    className="text-[11px] font-mono px-2.5 py-1.5 rounded border"
                    style={{
                      backgroundColor: tokens.bgSurface,
                      borderColor: tokens.borderDefault,
                      color: tokens.semanticCryoText,
                    }}
                  >
                    PATRÓN XML: {kw.keywordPattern}
                  </div>
                  <div className="flex items-center justify-between text-[11px]" style={{ color: tokens.textSecondary }}>
                    <span>
                      Cuenta: <strong className="font-mono">{kw.ledgerAccountCode}</strong> ({kw.ledgerAccountName})
                    </span>
                    <span className="font-mono font-bold">
                      Tope Auto: ${kw.maxAutoApproveAmountMxn.toLocaleString('es-MX')} MXN · {kw.matchedReceiptsCount} matches
                    </span>
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            blockId="BLK-YARD-TYPES"
            code="BLK-YRD-04"
            title={t('Catálogo de Tipos de Gasto de Movimientos de Patio')}
            subtitle="Operating category definitions for terminal and yard movements."
            tokens={tokens}
          >
            <div className="p-4 space-y-3">
              {yardTypes.map((yt) => (
                <div
                  key={yt.id}
                  style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
                  className="p-3.5 rounded-[6px] border flex items-center justify-between gap-3"
                >
                  <div className="space-y-1">
                    <div className="flex items-center gap-2">
                      <Building2 className="w-3.5 h-3.5" style={{ color: tokens.accentPrimary }} />
                      <span className="font-mono text-xs font-bold" style={{ color: tokens.textPrimary }}>
                        {yt.yardExpenseCode}
                      </span>
                      <span className="text-xs font-semibold" style={{ color: tokens.textPrimary }}>
                        {yt.expenseName}
                      </span>
                    </div>
                    <div className="text-[11px]" style={{ color: tokens.textSecondary }}>
                      
                      {t('Ubicación:')} <strong>{yt.yardLocationName}</strong> · Cuenta:{' '}
                      <code className="font-mono">{yt.ledgerAccountCode}</code>
                    </div>
                  </div>
                  <div className="text-right shrink-0">
                    <div className="text-sm font-mono font-bold tabular-nums" style={{ color: tokens.semanticOkText }}>
                      ${yt.defaultTariffAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
                    </div>
                    <VortexStatusBadge status={yt.status} tokens={tokens} size="sm" />
                  </div>
                </div>
              ))}
            </div>
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'agreements' && (
        <VortexBlockShell
          blockId="BLK-AGREEMENTS"
          code="BLK-CNV-05"
          title="Saldos de Viáticos No Comprobados Convertidos a Convenio de Nómina"
          subtitle={t('Auditoría y conciliación de saldos pendientes convertidos a descuentos de nómina')}
          tokens={tokens}
          headerExtra={
            <VortexButton
              tokens={tokens}
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setIsAgreementModalOpen(true)}
            >
              Convertir Saldo a Convenio
            </VortexButton>
          }
        >
          <div className="p-4 space-y-3">
            {agreements.map((agr) => (
              <div
                key={agr.id}
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
                className="p-4 rounded-[6px] border flex flex-wrap items-center justify-between gap-4"
              >
                <div className="space-y-1">
                  <div className="flex items-center gap-2">
                    <VortexCopyChip value={agr.agreementFolio} tokens={tokens} />
                    <span className="text-xs font-bold" style={{ color: tokens.textPrimary }}>
                      {agr.employeeName} ({agr.employeeCode})
                    </span>
                    <VortexStatusBadge status={agr.status} tokens={tokens} size="sm" />
                  </div>
                  <div className="text-xs" style={{ color: tokens.textSecondary }}>
                    Vale Origen: <strong className="font-mono">{agr.voucherFolio}</strong> · Frecuencia:{' '}
                    <strong>{agr.deductionFrequency}</strong> · Parcialidades:{' '}
                    <strong className="font-mono">
                      {agr.paidInstallmentsCount} / {agr.totalInstallmentsCount}
                    </strong>
                  </div>
                </div>

                <div className="flex items-center gap-4">
                  <div className="text-right">
                    <div className="text-[10px] uppercase font-mono" style={{ color: tokens.textMuted }}>
                      Saldo Restante Convenio
                    </div>
                    <div className="text-base font-mono font-extrabold tabular-nums" style={{ color: tokens.semanticWarnText }}>
                      ${agr.remainingBalanceAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                    </div>
                  </div>
                  {agr.status !== 'LIQUIDADO' && (
                    <VortexButton
                      tokens={tokens}
                      variant="cryo"
                      size="sm"
                      icon={CheckCircle2}
                      processSteps={['Descontando en Nómina...', 'Aplicando Pagaré...']}
                      onClick={() => handlePayInstallment(agr.id)}
                    >
                      Aplicar Parcialidad (${agr.installmentAmount.toLocaleString('es-MX')})
                    </VortexButton>
                  )}
                </div>
              </div>
            ))}
          </div>
        </VortexBlockShell>
      )}

      {activeTab === 'modular' && (
        <div className="space-y-6">
          <VortexBlockShell
            blockId="BLK-EXPENSE-LOOKUPS"
            code="MOD-PICK-EXP"
            title={t('Catálogos y Selectores de Gasto Operativo')}
            subtitle={t('Buscadores rápidos de conceptos de viaje, cuentas de afectación y choferes comisionados.')}
            tokens={tokens}
          >
            <div className="p-4 space-y-4">
              <div className="flex flex-wrap gap-2">
                {LOOKUP_ITEMS.map((item) => (
                  <VortexButton
                    key={item.key}
                    tokens={tokens}
                    variant={activeLookupKey === item.key ? 'primary' : 'secondary'}
                    size="sm"
                    icon={Search}
                    onClick={() => setActiveLookupKey(item.key)}
                  >
                    {item.label}
                  </VortexButton>
                ))}
              </div>
              <LookupPicker
                lookupKey={activeLookupKey}
                companyId={companyId}
                label="Búsqueda de Registro en Catálogo:"
                onSelect={(item) => {
                  if (item) {
                    setFeedback({ type: 'ok', text: `Elemento seleccionado: ${item.description} (${item.id})` });
                  }
                }}
              />
            </div>
          </VortexBlockShell>

          <VortexBlockShell
            blockId="BLK-EXPENSE-BROWSERS"
            code="MOD-BRW-EXP"
            title={t('Informes y Reportes Tabulares de Gastos')}
            subtitle={t('Consultas tabulares para conciliación de CFDI, saldos de viáticos y autorizaciones de pago.')}
            tokens={tokens}
          >
            <div className="p-4 space-y-4">
              <div className="flex flex-wrap gap-2">
                {BROWSER_ITEMS.map((item) => (
                  <VortexButton
                    key={item.key}
                    tokens={tokens}
                    variant={activeBrowserKey === item.key ? 'cryo' : 'secondary'}
                    size="sm"
                    icon={Layers}
                    onClick={() => setActiveBrowserKey(item.key)}
                  >
                    {item.label}
                  </VortexButton>
                ))}
              </div>
              <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={companyId} />
            </div>
          </VortexBlockShell>
        </div>
      )}
    </>
  );
};
