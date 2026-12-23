import React from 'react';
import {
  Wallet,
  Receipt,
  ArrowLeftRight,
  Building2,
  ShieldCheck,
  Plus,
  Search,
  Trash2,
} from 'lucide-react';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexDataTable,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import { DirectDepositReimbursementState } from './directDepositReimbursementTypes';
import {
  getDepositColumns,
  getReimbursementColumns,
} from './directDepositColumns';
import {
  getReturnColumns,
  getViaticoColumns,
  getPettyCashColumns,
  getAuditColumns,
} from './directDepositSecondaryColumns';

interface DirectDepositReimbursementTabsProps {
  state: DirectDepositReimbursementState;
  operations: {
    handleAuthorizeDeposit: (id: number) => void;
    handleDisperseDeposit: (id: number) => void;
    handleReviewReimbursement: (id: number, approved: boolean, amount: number) => void;
    handlePurgeUnfunded: () => void;
    handleAuthorizeViatico: (id: number, amount: number) => void;
    handleGenerateLayout: (id: number) => void;
  };
}

export const DirectDepositReimbursementTabs: React.FC<DirectDepositReimbursementTabsProps> = ({
  state,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    deposits,
    reimbursements,
    returns,
    additionalViaticos,
    pettyCashItems,
    agreements,
    auditLogs,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    activeBrowserKey,
    setActiveBrowserKey,
    setShowCreateDepositModal,
    setShowCreateReimbursementModal,
    setShowCreateReturnModal,
    setShowCreateViaticoModal,
    setShowCreatePettyCashModal,
  } = state;

  const {
    handleAuthorizeDeposit,
    handleDisperseDeposit,
    handleReviewReimbursement,
    handlePurgeUnfunded,
    handleAuthorizeViatico,
    handleGenerateLayout,
  } = operations;

  const filteredDeposits = deposits.filter((d) => {
    const matchesSearch =
      searchTerm === '' ||
      d.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
      d.beneficiaryName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      d.concept.toLowerCase().includes(searchTerm.toLowerCase());
    const matchesStatus = statusFilter === '' || d.status === statusFilter;
    return matchesSearch && matchesStatus;
  });

  const tabsConfig = [
    {
      id: 'deposits',
      label: 'Depósitos Directos',
      icon: Wallet,
      badge: deposits.length,
    },
    {
      id: 'reimbursements',
      label: 'Reembolsos de Gastos en Ruta',
      icon: Receipt,
      badge: reimbursements.length,
    },
    {
      id: 'returns',
      label: 'Devoluciones y Viáticos Adicionales',
      icon: ArrowLeftRight,
    },
    {
      id: 'pettyCash',
      label: 'Dispersión Caja Chica y Convenios',
      icon: Building2,
    },
    {
      id: 'audit',
      label: 'Auditoría e Historial de Gastos',
      icon: ShieldCheck,
    },
  ];

  return (
    <>
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as any)}
      />

      <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-t-0 border-[var(--vtx-borderDefault)] shadow-sm min-h-[450px]">
        {activeTab === 'deposits' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-center gap-4">
              <div className="flex items-center gap-2 w-full sm:w-auto">
                <div className="sm:w-80">
                  <VortexInput
                    placeholder={t('Buscar por folio, beneficiario, concepto...')}
                    value={searchTerm}
                    onChange={setSearchTerm}
                    leadingIcon={Search}
                  />
                </div>
                <div className="w-48">
                  <VortexSelect
                    value={statusFilter}
                    onChange={setStatusFilter}
                    options={[
                      { value: '', label: 'Todos los estatus' },
                      { value: 'SOLICITADO', label: 'Solicitado' },
                      { value: 'AUTORIZADO', label: 'Autorizado' },
                      { value: 'DISPERSADO', label: 'Dispersado' },
                      { value: 'RECHAZADO', label: 'Rechazado' },
                    ]}
                  />
                </div>
              </div>

              <VortexButton
                variant="primary"
                icon={Plus}
                onClick={() => setShowCreateDepositModal(true)}
              >
                Nuevo Depósito Directo
              </VortexButton>
            </div>

            <VortexDataTable
              columns={getDepositColumns(handleAuthorizeDeposit, handleDisperseDeposit)}
              data={filteredDeposits}
              emptyText="No se encontraron depósitos directos registrados."
            />
          </div>
        )}

        {activeTab === 'reimbursements' && (
          <div className="space-y-4">
            <div className="flex flex-col sm:flex-row justify-between items-center gap-4">
              <div className="text-sm text-[var(--vtx-textMuted)]">
                Gestión y fiscalización de comprobantes erogados por choferes durante el viaje.
              </div>
              <div className="flex items-center gap-2">
                <VortexButton
                  variant="danger"
                  size="sm"
                  icon={Trash2}
                  onClick={handlePurgeUnfunded}
                >
                  Depurar Gastos Sin Depósito
                </VortexButton>

                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={Plus}
                  onClick={() => setShowCreateReimbursementModal(true)}
                >
                  Nuevo Reembolso
                </VortexButton>
              </div>
            </div>

            <VortexDataTable
              columns={getReimbursementColumns(handleReviewReimbursement)}
              data={reimbursements}
              emptyText="No hay solicitudes de reembolso registradas."
            />
          </div>
        )}

        {activeTab === 'returns' && (
          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
            <div className="space-y-4">
              <div className="flex justify-between items-center">
                <div>
                  <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Devoluciones de Depósitos</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Cancelaciones, saldos a favor y reintegros de fondos de choferes.</p>
                </div>
                <VortexButton
                  variant="primary"
                  size="xs"
                  onClick={() => setShowCreateReturnModal(true)}
                >
                  Registrar Devolución
                </VortexButton>
              </div>

              <VortexDataTable
                columns={getReturnColumns()}
                data={returns}
                emptyText="Sin devoluciones registradas."
              />
            </div>

            <div className="space-y-4">
              <div className="flex justify-between items-center">
                <div>
                  <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Depósitos Adicionales de Viáticos</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">Contingencias en ruta, desvíos autorizados y anticipos extraordinarios.</p>
                </div>
                <VortexButton
                  variant="primary"
                  size="xs"
                  onClick={() => setShowCreateViaticoModal(true)}
                >
                  Solicitar Viático Adicional
                </VortexButton>
              </div>

              <VortexDataTable
                columns={getViaticoColumns(handleAuthorizeViatico)}
                data={additionalViaticos}
                emptyText="Sin viáticos adicionales solicitados."
              />
            </div>
          </div>
        )}

        {activeTab === 'pettyCash' && (
          <div className="space-y-6">
            <div className="space-y-4">
              <div className="flex justify-between items-center">
                <div>
                  <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Dispersión de Caja Chica por Layout Bancario</h3>
                  <p className="text-xs text-[var(--vtx-textMuted)]">
                    Automatización de dispersión masiva con layouts para instituciones bancarias autorizadas.
                  </p>
                </div>
                <VortexButton
                  variant="primary"
                  size="sm"
                  icon={Plus}
                  onClick={() => setShowCreatePettyCashModal(true)}
                >
                  Nueva Reposición de Caja
                </VortexButton>
              </div>

              <VortexDataTable
                columns={getPettyCashColumns(handleGenerateLayout)}
                data={pettyCashItems}
                emptyText="Sin dispersiones de caja chica registradas."
              />
            </div>

            <div className="space-y-4 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <div>
                <h3 className="text-lg font-bold text-[var(--vtx-textPrimary)]">Convenios de Depósitos y Dispersión Bancaria</h3>
                <p className="text-xs text-[var(--vtx-textMuted)]">
                  Cuentas concentradoras y límites diarios autorizados por institución financiera.
                </p>
              </div>

              <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                {agreements.map((agr) => (
                  <div key={agr.id} className="p-4 rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgElevated)] space-y-2">
                    <div className="flex justify-between items-center">
                      <span className="font-bold text-[var(--vtx-textPrimary)]">{agr.bankName}</span>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-semibold">
                        {agr.bankCode}
                      </span>
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Convenio: {agr.agreementNumber}</div>
                    <div className="text-xs text-[var(--vtx-textMuted)] font-mono">Cuenta: {agr.dispersalAccount}</div>
                    <div className="text-xs text-[var(--vtx-textMuted)] font-mono">CLABE: {agr.dispersalClabe}</div>
                    <div className="pt-2 border-t border-[var(--vtx-borderDefault)] flex justify-between text-xs font-semibold text-[var(--vtx-textSecondary)]">
                      <span>Límite Diario:</span>
                      <span>${agr.dailyDispersalLimit.toLocaleString()}</span>
                    </div>
                  </div>
                ))}
              </div>
            </div>
          </div>
        )}

        {activeTab === 'audit' && (
          <div className="space-y-6">
            <div className="bg-[var(--vtx-bgElevated)] p-4 rounded-xl border border-[var(--vtx-borderDefault)] flex flex-col md:flex-row justify-between items-center gap-4">
              <div>
                <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Navegadores Dinámicos de Depósitos y Tesorería</h4>
                <p className="text-xs text-[var(--vtx-textMuted)]">Consultas interactivas de auditoría financiera y balances de dispersión.</p>
              </div>

              <div className="flex gap-2">
                <VortexButton
                  variant={activeBrowserKey === 'brw-depositos-directos-tesoreria-bancos' ? 'primary' : 'secondary'}
                  size="xs"
                  onClick={() => setActiveBrowserKey('brw-depositos-directos-tesoreria-bancos')}
                >
                  Tesorería Bancos
                </VortexButton>
                <VortexButton
                  variant={activeBrowserKey === 'brw-devolucion-deposito' ? 'primary' : 'secondary'}
                  size="xs"
                  onClick={() => setActiveBrowserKey('brw-devolucion-deposito')}
                >
                  Devoluciones
                </VortexButton>
                <VortexButton
                  variant={activeBrowserKey === 'brw-elimina-gastos-sin-deposito' ? 'primary' : 'secondary'}
                  size="xs"
                  onClick={() => setActiveBrowserKey('brw-elimina-gastos-sin-deposito')}
                >
                  Gastos Sin Depósito
                </VortexButton>
              </div>
            </div>

            <div className="rounded-xl border border-[var(--vtx-borderDefault)] overflow-hidden">
              <DynamicBrowserGrid browserKey={activeBrowserKey} />
            </div>

            <div className="space-y-4 pt-4 border-t border-[var(--vtx-borderDefault)]">
              <h4 className="text-sm font-bold text-[var(--vtx-textPrimary)]">Bitácora Criptográfica de Dispersión y Autorizaciones</h4>

              <VortexDataTable
                columns={getAuditColumns()}
                data={auditLogs}
                emptyText="Sin eventos de auditoría registrados."
              />
            </div>
          </div>
        )}
      </div>
    </>
  );
};
