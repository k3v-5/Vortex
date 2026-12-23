import React from 'react';
import {
  VortexTabs,
  VortexSpinner,
  VortexInput,
  VortexButton,
  VortexEmptyState,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  FileText,
  BadgePercent,
  Receipt,
  Truck,
  Building,
  DollarSign,
  Search,
  PlusCircle,
} from 'lucide-react';
import {
  ForeignTradeCustomsDeclarationDto,
  CrossBorderTariffClassificationItemDto,
  ForeignTradeCommercialInvoiceDto,
  CrossBorderCarrierInterchangeDto,
  CrossBorderReceivableAccountDto,
} from '../../types/modular-engine';
import { CrossBorderDataState } from './useCrossBorderData';
import { CrossBorderOperationsState } from './useCrossBorderOperations';
import {
  getDeclarationColumns,
  getTariffColumns,
  getInvoiceColumns,
  getInterchangeColumns,
  getReceivableColumns,
} from './crossBorderColumns';

interface CrossBorderAndForeignTradeTabsProps {
  dataState: CrossBorderDataState;
  operations: CrossBorderOperationsState;
}

export const CrossBorderAndForeignTradeTabs: React.FC<CrossBorderAndForeignTradeTabsProps> = ({
  dataState,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    loading,
    declarations,
    declarationFilter,
    setDeclarationFilter,
    tariffs,
    tariffFilter,
    setTariffFilter,
    invoices,
    invoiceFilter,
    setInvoiceFilter,
    interchanges,
    interchangeFilter,
    setInterchangeFilter,
    agencies,
    agencyFilter,
    setAgencyFilter,
    receivables,
    receivableFilter,
    setReceivableFilter,
  } = dataState;

  const {
    setShowDeclarationModal,
    setShowTariffModal,
    setShowInvoiceModal,
    setShowInterchangeModal,
    openDamageModal,
    setShowAgencyModal,
    openPaymentModal,
  } = operations;

  const declarationColumns = getDeclarationColumns();
  const tariffColumns = getTariffColumns();
  const invoiceColumns = getInvoiceColumns();
  const interchangeColumns = getInterchangeColumns(openDamageModal);
  const receivableColumns = getReceivableColumns(openPaymentModal);

  return (
    <>
      <VortexTabs
        activeTab={activeTab}
        onChange={(tab) => setActiveTab(tab as any)}
        tabs={[
          { id: 'pedimentos_aduanales', label: 'Pedimentos Aduanales', icon: FileText },
          { id: 'fracciones_arancelarias', label: 'Fracciones TIGIE / SAT', icon: BadgePercent },
          { id: 'facturas_comercio_exterior', label: 'Facturas CFDI Comercio Exterior', icon: Receipt },
          { id: 'intercambio_cajas', label: 'Intercambio e Inspección', icon: Truck },
          { id: 'agencias_aduanales', label: 'Agencias y Patentes', icon: Building },
          { id: 'cuentas_cobrar_usd', label: 'Cobranza USA en USD', icon: DollarSign },
        ]}
      />

      <div className="p-4">
        {loading ? (
          <div className="flex h-64 items-center justify-center">
            <VortexSpinner size="lg" />
          </div>
        ) : (
          <>
            {activeTab === 'pedimentos_aduanales' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Filtrar por pedimento, aduana o patente...')}
                      value={declarationFilter}
                      onChange={(val) => setDeclarationFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowDeclarationModal(true)}
                    icon={PlusCircle}
                  >
                    Nuevo Pedimento
                  </VortexButton>
                </div>

                {declarations.length === 0 ? (
                  <VortexEmptyState
                    title="No se encontraron pedimentos aduanales"
                    description="Comience registrando un pedimento de importación o exportación para despacho aduanal."
                    actionLabel="Crear Pedimento"
                    onAction={() => setShowDeclarationModal(true)}
                  />
                ) : (
                  <VortexDataTable<ForeignTradeCustomsDeclarationDto>
                    columns={declarationColumns}
                    data={declarations}
                    emptyMessage="No se encontraron pedimentos aduanales"
                  />
                )}
              </div>
            )}

            {activeTab === 'fracciones_arancelarias' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar por fracción, NICO o clave SAT...')}
                      value={tariffFilter}
                      onChange={(val) => setTariffFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowTariffModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Fracción TIGIE
                  </VortexButton>
                </div>

                <VortexDataTable<CrossBorderTariffClassificationItemDto>
                  columns={tariffColumns}
                  data={tariffs}
                  emptyMessage="No se encontraron fracciones arancelarias"
                />
              </div>
            )}

            {activeTab === 'facturas_comercio_exterior' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar por folio, cliente o UUID fiscal...')}
                      value={invoiceFilter}
                      onChange={(val) => setInvoiceFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowInvoiceModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Factura CCE 2.0
                  </VortexButton>
                </div>

                <VortexDataTable<ForeignTradeCommercialInvoiceDto>
                  columns={invoiceColumns}
                  data={invoices}
                  emptyMessage="No se encontraron facturas de comercio exterior"
                />
              </div>
            )}

            {activeTab === 'intercambio_cajas' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Filtrar por equipo, transportista o puente...')}
                      value={interchangeFilter}
                      onChange={(val) => setInterchangeFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowInterchangeModal(true)}
                    icon={PlusCircle}
                  >
                    Nueva Boleta Interchange
                  </VortexButton>
                </div>

                <VortexDataTable<CrossBorderCarrierInterchangeDto>
                  columns={interchangeColumns}
                  data={interchanges}
                  emptyMessage="No se encontraron boletas de intercambio"
                />
              </div>
            )}

            {activeTab === 'agencias_aduanales' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar por agencia, patente o agente titular...')}
                      value={agencyFilter}
                      onChange={(val) => setAgencyFilter(val)}
                    />
                  </div>
                  <VortexButton
                    variant="primary"
                    onClick={() => setShowAgencyModal(true)}
                    icon={PlusCircle}
                  >
                    Registrar Agencia
                  </VortexButton>
                </div>

                <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
                  {agencies.map((ag) => (
                    <div key={ag.id} className="rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] p-4 shadow-sm">
                      <div className="flex items-start justify-between">
                        <div>
                          <h3 className="font-semibold text-[var(--vtx-textPrimary)]">{ag.agencyTradeName}</h3>
                          <p className="text-xs text-[var(--vtx-textMuted)]">{ag.legalName}</p>
                        </div>
                        <span className="rounded bg-[var(--vtx-semanticCryoBg)] px-2 py-0.5 text-xs font-bold text-[var(--vtx-semanticCryoText)]">
                          Patente {ag.patentNumber}
                        </span>
                      </div>
                      <div className="mt-3 space-y-1.5 text-xs text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">
                        <div><span className="font-medium text-[var(--vtx-textPrimary)]">Agente Titular:</span> {ag.principalBrokerName}</div>
                        <div><span className="font-medium text-[var(--vtx-textPrimary)]">Puerto de Cruce:</span> {ag.borderCrossingPort}</div>
                        <div><span className="font-medium text-[var(--vtx-textPrimary)]">Tax ID / RFC:</span> {ag.taxId}</div>
                        <div><span className="font-medium text-[var(--vtx-textPrimary)]">Contacto:</span> {ag.contactEmail}</div>
                        <div className="flex justify-between pt-2 border-t border-[var(--vtx-borderDefault)]">
                          <span>Crédito: {ag.creditDays} días</span>
                          <span className="font-bold text-[var(--vtx-textPrimary)]">Límite: ${ag.creditLimitUsd.toLocaleString()} USD</span>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>
            )}

            {activeTab === 'cuentas_cobrar_usd' && (
              <div className="space-y-4">
                <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
                  <div className="w-full max-w-md">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar por cliente, factura o contrarecibo...')}
                      value={receivableFilter}
                      onChange={(val) => setReceivableFilter(val)}
                    />
                  </div>
                </div>

                <VortexDataTable<CrossBorderReceivableAccountDto>
                  columns={receivableColumns}
                  data={receivables}
                  emptyMessage="No se encontraron cuentas por cobrar"
                />
              </div>
            )}
          </>
        )}
      </div>
    </>
  );
};
