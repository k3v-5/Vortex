import React from 'react';
import {
  VortexTabs,
  VortexInput,
  VortexSelect,
  VortexButton,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import {
  Search,
  PlusCircle,
  FileText,
  DollarSign,
  Truck,
  Percent,
  CheckCircle2,
} from 'lucide-react';
import {
  CustomerCommercialAgreementDto,
  AgreementRouteTariffDto,
  PartnerCarrierAgreementDto,
  B1FreightSettlementDto,
  DifferentialRateTariffDto,
} from '../../types/modular-engine';
import { CustomerAgreementDataState } from './useCustomerAgreementData';
import { CustomerAgreementOperationsState } from './useCustomerAgreementOperations';
import { getAgreementColumns, getRouteTariffColumns } from './customerAgreementColumns';
import { getPartnerColumns, getSettlementColumns, getDifferentialColumns } from './customerAgreementPartnerColumns';

interface CustomerAgreementTabsProps {
  dataState: CustomerAgreementDataState;
  operations: CustomerAgreementOperationsState;
}

export const CustomerAgreementTabs: React.FC<CustomerAgreementTabsProps> = ({
  dataState,
  operations,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    agreements,
    routeTariffs,
    partners,
    settlements,
    differentials,
    searchAgreement,
    setSearchAgreement,
    statusFilter,
    setStatusFilter,
  } = dataState;

  const {
    setShowCreateAgreementModal,
    setShowCreateTariffModal,
    setShowCreatePartnerModal,
    setShowCreateSettlementModal,
    openAuthorizeAgreementModal,
    openCreateTariffModal,
    viewAuditLog,
    openAuthorizeSettlementModal,
  } = operations;

  const agreementColumns = getAgreementColumns(
    openAuthorizeAgreementModal,
    openCreateTariffModal,
    viewAuditLog
  );
  const routeTariffColumns = getRouteTariffColumns();
  const partnerColumns = getPartnerColumns();
  const settlementColumns = getSettlementColumns(openAuthorizeSettlementModal);
  const differentialColumns = getDifferentialColumns();

  return (
    <div className="space-y-4">
      <VortexTabs
        activeTab={activeTab}
        onChange={(tab) => setActiveTab(tab as any)}
        tabs={[
          { id: 'agreements', label: `Convenios Comerciales (${agreements.length})`, icon: FileText },
          { id: 'tariffs', label: `Tarifas por Ruta (${routeTariffs.length})`, icon: DollarSign },
          { id: 'partners', label: `Aliados B1 (${partners.length})`, icon: Truck },
          { id: 'settlements', label: `Liquidaciones Fletes B1 (${settlements.length})`, icon: CheckCircle2 },
          { id: 'differentials', label: `Matriz de Diferenciales (${differentials.length})`, icon: Percent },
        ]}
      />

      {activeTab === 'agreements' && (
        <div className="space-y-4">
          <div className="flex flex-col md:flex-row justify-between items-center gap-3">
            <div className="flex items-center gap-2 w-full md:w-auto">
              <div className="w-full md:w-64">
                <VortexInput
                  leadingIcon={Search}
                  placeholder={t('Buscar cliente, folio o RFC...')}
                  value={searchAgreement}
                  onChange={(val) => setSearchAgreement(val)}
                />
              </div>
              <div className="w-full md:w-48">
                <VortexSelect
                  value={statusFilter}
                  onChange={(val) => setStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estatus' },
                    { value: 'BORRADOR', label: 'Borrador' },
                    { value: 'VIGENTE', label: 'Vigente' },
                    { value: 'AUTORIZADO', label: 'Autorizado' },
                    { value: 'SUSPENDIDO', label: 'Suspendido' },
                  ]}
                />
              </div>
            </div>
            <VortexButton
              variant="primary"
              onClick={() => setShowCreateAgreementModal(true)}
              icon={PlusCircle}
            >
              
              {t('Nuevo Convenio')}
            </VortexButton>
          </div>

          <VortexDataTable<CustomerCommercialAgreementDto>
            columns={agreementColumns}
            data={agreements}
            emptyMessage="No se encontraron convenios comerciales registrados."
          />
        </div>
      )}

      {activeTab === 'tariffs' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Catálogo de Tarifas y Cuotas por Tramo</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowCreateTariffModal(true)}
              icon={PlusCircle}
            >
              Agregar Tarifa
            </VortexButton>
          </div>

          <VortexDataTable<AgreementRouteTariffDto>
            columns={routeTariffColumns}
            data={routeTariffs}
            emptyMessage="No hay tarifas de ruta tabuladas."
          />
        </div>
      )}

      {activeTab === 'partners' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Convenios con Aliados Transportistas y Permisionarios B1</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowCreatePartnerModal(true)}
              icon={PlusCircle}
            >
              Nuevo Aliado B1
            </VortexButton>
          </div>

          <VortexDataTable<PartnerCarrierAgreementDto>
            columns={partnerColumns}
            data={partners}
            emptyMessage="No hay convenios con aliados registrados."
          />
        </div>
      )}

      {activeTab === 'settlements' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Mesa de Control de Liquidación de Fletes B1</h2>
            <VortexButton
              variant="primary"
              onClick={() => setShowCreateSettlementModal(true)}
              icon={PlusCircle}
            >
              Generar Liquidación B1
            </VortexButton>
          </div>

          <VortexDataTable<B1FreightSettlementDto>
            columns={settlementColumns}
            data={settlements}
            emptyMessage="No hay liquidaciones B1 registradas."
          />
        </div>
      )}

      {activeTab === 'differentials' && (
        <div className="space-y-4">
          <div className="flex justify-between items-center">
            <h2 className="text-base font-bold text-[var(--vtx-textPrimary)]">Matriz de Tarifas Diferenciales por Escala de Peso</h2>
          </div>

          <VortexDataTable<DifferentialRateTariffDto>
            columns={differentialColumns}
            data={differentials}
            emptyMessage="No hay matrices diferenciales configuradas."
          />
        </div>
      )}
    </div>
  );
};
