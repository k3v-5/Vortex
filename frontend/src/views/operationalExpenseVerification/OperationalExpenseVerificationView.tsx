import React, { useMemo } from 'react';
import {
  Receipt,
  FileCheck2,
  KeyRound,
  Scale,
  RefreshCw,
  Layers,
  Building,
} from 'lucide-react';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexTabs,
  useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import type { OperationalExpenseVerificationViewProps } from './types';
import { useOperationalExpenseVerificationOperations } from './useOperationalExpenseVerificationOperations';
import { OperationalExpenseVerificationSummaryCards } from './OperationalExpenseVerificationSummaryCards';
import {
  buildVoucherColumns,
  buildReceiptColumns,
} from './operationalExpenseVerificationColumns';
import { OperationalExpenseVerificationTabsContent } from './OperationalExpenseVerificationTabsContent';
import { OperationalExpenseVerificationModals } from './OperationalExpenseVerificationModals';

export const OperationalExpenseVerificationView: React.FC<
  OperationalExpenseVerificationViewProps
> = ({ companyId: propCompanyId }) => {
  const { tokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const ops = useOperationalExpenseVerificationOperations(propCompanyId);

  const voucherColumns = useMemo(() => buildVoucherColumns(tokens), [tokens]);
  const receiptColumns = useMemo(() => buildReceiptColumns(tokens), [tokens]);

  const dynamicCompanyOptions = useMemo(
    () =>
      ops.availableCompanies.map((c) => ({
        value: String(c.id),
        label: c.name,
      })),
    [ops.availableCompanies]
  );

  return (
    <PermissionGuard screenKey="Treasury.OperationalexpensevoucherManagement">
      <div className="space-y-6 animate-in fade-in duration-200">
        <VortexBlockShell
          businessRulesKey="treasury"
          blockId="BLK-EXP-01-HDR"
          code="EXP-01"
          title={t('expenseVerification.title', 'Comprobación de Gastos Operativos y de Patio')}
          subtitle={t(
            'expenseVerification.subtitle',
            'Gestión integral de comprobaciones, clasificación automática CFDI y convenios de gastos'
          )}
          tokens={tokens}
          childReport={{
            tone: ops.summary && ops.summary.pendingVerificationCount > 0 ? 'warn' : 'ok',
            summaryBadge: ops.summary ? `${ops.summary.activePolicyCode}` : 'SYNC',
            tooltip: ops.summary?.activePolicyName,
          }}
          headerExtra={
            <div className="flex flex-wrap items-center gap-2">
              {ops.isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
                <div className="w-72">
                  <VortexSelect
                    size="sm"
                    value={String(ops.companyId)}
                    onChange={(val) => ops.handleCompanyChange(Number(val))}
                    options={dynamicCompanyOptions}
                  />
                </div>
              ) : (
                <div className="flex items-center gap-2 bg-[var(--vtx-bgElevated)] px-2.5 py-1 rounded-[6px] border border-[var(--vtx-borderDefault)] text-xs font-mono">
                  <Building className="w-3.5 h-3.5 text-[var(--vtx-accentSecondary)]" />
                  <span className="text-[var(--vtx-textSecondary)]">
                    {t('common.company', 'Empresa')}:
                  </span>
                  <span className="font-bold text-[var(--vtx-textPrimary)]">
                    {dynamicCompanyOptions.find((c) => c.value === String(ops.companyId))?.label ||
                      `#${ops.companyId}`}
                  </span>
                </div>
              )}
              <VortexButton
                tokens={tokens}
                variant="ghost"
                size="sm"
                icon={RefreshCw}
                loading={ops.loading}
                onClick={ops.loadAllData}
              >
                {t('common.refresh', 'Actualizar')}
              </VortexButton>
            </div>
          }
        >
          <div className="p-4 space-y-4">
            {ops.feedback && (
              <div
                style={{
                  backgroundColor:
                    ops.feedback.type === 'ok' ? tokens.semanticOkBg : tokens.semanticCritBg,
                  borderColor:
                    ops.feedback.type === 'ok'
                      ? tokens.semanticOkBorder
                      : tokens.semanticCritBorder,
                  color:
                    ops.feedback.type === 'ok' ? tokens.semanticOkText : tokens.semanticCritText,
                }}
                className="px-3.5 py-2.5 rounded-[6px] border text-xs font-semibold flex items-center justify-between"
              >
                <span>{ops.feedback.text}</span>
                <VortexButton variant="ghost" size="xs" onClick={() => ops.setFeedback(null)}>
                  
                  {t('Cerrar')}
                </VortexButton>
              </div>
            )}

            <OperationalExpenseVerificationSummaryCards
              summary={ops.summary}
              loading={ops.loading}
              tokens={tokens}
            />

            <VortexTabs
              tokens={tokens}
              activeTab={ops.activeTab}
              onChange={ops.setActiveTab}
              tabs={[
                {
                  id: 'vouchers',
                  label: '1. Vales por Comprobar (Carretera / B1 / Patio)',
                  icon: Receipt,
                  badge: ops.vouchers.length,
                },
                {
                  id: 'receipts',
                  label: '2. Comprobantes CFDI & Autorización',
                  icon: FileCheck2,
                  badge: ops.receipts.length,
                },
                {
                  id: 'keywords',
                  label: '3. Palabras Clave Auto-CFDI & Gastos Patio',
                  icon: KeyRound,
                  badge: ops.keywords.length + ops.yardTypes.length,
                },
                {
                  id: 'agreements',
                  label: '4. Saldos de Viáticos a Convenio',
                  icon: Scale,
                  badge: ops.agreements.length,
                },
                {
                  id: 'modular',
                  label: '5. Consultas y Selectores de Gasto',
                  icon: Layers,
                },
              ]}
            />
          </div>
        </VortexBlockShell>

        <OperationalExpenseVerificationTabsContent
          activeTab={ops.activeTab}
          companyId={ops.companyId}
          tokens={tokens}
          vouchers={ops.vouchers}
          voucherColumns={voucherColumns}
          setIsVoucherModalOpen={ops.setIsVoucherModalOpen}
          receipts={ops.receipts}
          receiptColumns={receiptColumns}
          setIsReceiptModalOpen={ops.setIsReceiptModalOpen}
          keywords={ops.keywords}
          setIsKeywordModalOpen={ops.setIsKeywordModalOpen}
          yardTypes={ops.yardTypes}
          agreements={ops.agreements}
          setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
          handlePayInstallment={ops.handlePayInstallment}
          activeLookupKey={ops.activeLookupKey}
          setActiveLookupKey={ops.setActiveLookupKey}
          activeBrowserKey={ops.activeBrowserKey}
          setActiveBrowserKey={ops.setActiveBrowserKey}
          setFeedback={ops.setFeedback}
        />

        <OperationalExpenseVerificationModals
          companyId={ops.companyId}
          tokens={tokens}
          isSubmitting={ops.isSubmitting}
          modalError={ops.modalError}
          onClearError={ops.clearModalError}
          isVoucherModalOpen={ops.isVoucherModalOpen}
          setIsVoucherModalOpen={ops.setIsVoucherModalOpen}
          newVoucher={ops.newVoucher}
          setNewVoucher={ops.setNewVoucher}
          handleCreateVoucher={ops.handleCreateVoucher}
          isReceiptModalOpen={ops.isReceiptModalOpen}
          setIsReceiptModalOpen={ops.setIsReceiptModalOpen}
          newReceipt={ops.newReceipt}
          setNewReceipt={ops.setNewReceipt}
          handleRegisterReceipt={ops.handleRegisterReceipt}
          isKeywordModalOpen={ops.isKeywordModalOpen}
          setIsKeywordModalOpen={ops.setIsKeywordModalOpen}
          newKeyword={ops.newKeyword}
          setNewKeyword={ops.setNewKeyword}
          handleUpsertKeyword={ops.handleUpsertKeyword}
          isAgreementModalOpen={ops.isAgreementModalOpen}
          setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
          newAgreement={ops.newAgreement}
          setNewAgreement={ops.setNewAgreement}
          handleConvertAgreement={ops.handleConvertAgreement}
        />
      </div>
    </PermissionGuard>
  );
};

export default OperationalExpenseVerificationView;
