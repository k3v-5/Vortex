import { useState, useEffect, useMemo } from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexInput,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { getActiveCompanyId, setActiveCompanyId as setGlobalActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  Building,
  PlusCircle,
  RefreshCw,
  Search,
  Ban,
  Link,
} from 'lucide-react';
import type { BillingAndSatPaymentTab, BillingAndSatPaymentViewProps } from './types';
import { useBillingAndSatPaymentData } from './useBillingAndSatPaymentData';
import { useBillingAndSatPaymentOperations } from './useBillingAndSatPaymentOperations';
import { BillingAndSatPaymentSummaryCards } from './BillingAndSatPaymentSummaryCards';
import { BillingAndSatPaymentTabsContent } from './BillingAndSatPaymentTabsContent';
import { BillingAndSatPaymentModals } from './BillingAndSatPaymentModals';

export const BillingAndSatPaymentView: React.FC<BillingAndSatPaymentViewProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [activeCompanyId, setActiveCompanyId] = useState<number>(
    propCompanyId || getActiveCompanyId()
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(activeCompanyId), label: `Empresa ${activeCompanyId}` },
    ];
  }, [availableCompanies, activeCompanyId]);

  useEffect(() => {
    if (propCompanyId && propCompanyId !== activeCompanyId) {
      setActiveCompanyId(propCompanyId);
      setGlobalActiveCompanyId(propCompanyId);
    }
  }, [propCompanyId, activeCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setActiveCompanyId(newCompanyId);
    setGlobalActiveCompanyId(newCompanyId);
  };

  const [activeTab, setActiveTab] = useState<BillingAndSatPaymentTab>('notas');

  const data = useBillingAndSatPaymentData(activeCompanyId);
  const ops = useBillingAndSatPaymentOperations(activeCompanyId, data.loadData, data.setError);

  const tabsConfig = [
    { id: 'notas', label: 'Notas de Crédito y Cargo' },
    { id: 'conceptos', label: 'Conceptos SAT' },
    { id: 'formas_pago', label: 'Formas y Métodos SAT' },
    { id: 'politicas_clientes', label: 'Políticas de Timbrado' },
    { id: 'cancelaciones', label: 'Cancelaciones Fiscales' },
    { id: 'complementos', label: 'Complementos y Contrarrecibos' },
  ];

  const currentCompanyName = useMemo(() => {
    return (
      companyOptions.find((c) => c.value === String(activeCompanyId))?.label ||
      `Empresa ${activeCompanyId}`
    );
  }, [companyOptions, activeCompanyId]);

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-billing-sat-payment"
        code="BIL-SAT-01"
        title={t('Facturación Electrónica CFDI 4.0 & Pagos SAT')}
        subtitle={t('Emisión y timbrado de notas de crédito y cargo, catálogos SAT, parámetros de timbrado y cancelaciones fiscales.')}
        businessRulesKey="Billing.SatPayment"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2 flex-wrap">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(activeCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {currentCompanyName}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={data.loadData}
            >
              
              {t('Actualizar')}
            </VortexButton>
            {activeTab === 'notas' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => ops.setShowNewNoteModal(true)}
              >
                Nueva Nota Fiscal
              </VortexButton>
            )}
            {activeTab === 'conceptos' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => ops.setShowConceptModal(true)}
              >
                Nuevo Concepto
              </VortexButton>
            )}
            {activeTab === 'formas_pago' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => ops.setShowPaymentTermModal(true)}
              >
                Nuevo Término Pago
              </VortexButton>
            )}
            {activeTab === 'politicas_clientes' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={PlusCircle}
                onClick={() => ops.setShowClientPolicyModal(true)}
              >
                Nueva Configuración
              </VortexButton>
            )}
            {activeTab === 'cancelaciones' && (
              <VortexButton
                variant="danger"
                size="sm"
                icon={Ban}
                onClick={() => ops.setShowCancellationModal(true)}
              >
                Solicitar Cancelación
              </VortexButton>
            )}
            {activeTab === 'complementos' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Link}
                onClick={() => ops.setShowComplementModal(true)}
              >
                Adjuntar Complemento
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Facturación y Pagos SAT')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}

          <BillingAndSatPaymentSummaryCards kpis={data.kpis} />

          <VortexTabs
            tabs={tabsConfig}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as BillingAndSatPaymentTab)}
          />

          {data.loading ? (
            <div className="flex justify-center items-center py-20">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <div className="space-y-4">
              <div className="max-w-md">
                <VortexInput
                  size="sm"
                  icon={Search}
                  placeholder={t('Buscar por folio, cliente, RFC o descripción...')}
                  value={data.searchTerm}
                  onChange={(val) => data.setSearchTerm(val)}
                />
              </div>

              <BillingAndSatPaymentTabsContent
                activeTab={activeTab}
                data={data}
                onStampNote={ops.handleStampNote}
              />
            </div>
          )}
        </div>
      </VortexBlockShell>

      <BillingAndSatPaymentModals ops={ops} />
    </div>
  );
};
