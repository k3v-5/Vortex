import React from 'react';
import {
  VortexTabs,
  VortexDataTable,
  VortexDataTableColumn,
  VortexButton,
  VortexInput,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import {
  ThirdPartyCarrierDto,
  CarrierAssignedEquipmentDto,
  SubcontractedTripAssignmentDto,
  CarrierFreightSettlementDto,
  CarrierInvoiceReconciliationDto,
} from '../../types/modular-engine';
import { ThirdPartyCarrierState } from './useThirdPartyCarrierState';
import { ThirdPartyCarrierOperations } from './useThirdPartyCarrierOperations';

export interface ThirdPartyCarrierTabsProps {
  state: ThirdPartyCarrierState;
  operations: ThirdPartyCarrierOperations;
  carrierColumns: VortexDataTableColumn<ThirdPartyCarrierDto>[];
  equipmentColumns: VortexDataTableColumn<CarrierAssignedEquipmentDto>[];
  tripColumns: VortexDataTableColumn<SubcontractedTripAssignmentDto>[];
  settlementColumns: VortexDataTableColumn<CarrierFreightSettlementDto>[];
  invoiceColumns: VortexDataTableColumn<CarrierInvoiceReconciliationDto>[];
}

export const ThirdPartyCarrierTabs: React.FC<ThirdPartyCarrierTabsProps> = ({
  state,
  operations,
  carrierColumns,
  equipmentColumns,
  tripColumns,
  settlementColumns,
  invoiceColumns,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    carrierSearch,
    setCarrierSearch,
    carriers,
    equipmentList,
    trips,
    tripStatusFilter,
    setTripStatusFilter,
    settlements,
    settleStatusFilter,
    setSettleStatusFilter,
    invoices,
    setShowCarrierModal,
    setShowTripModal,
    setShowSettleModal,
    setShowInvoiceModal,
  } = state;

  const {
    loadCarriers,
    loadAllEquipment,
    loadTrips,
    loadSettlements,
  } = operations;

  return (
    <>
      <div className="mb-6">
        <VortexTabs
          activeTab={activeTab}
          onChange={(tab) => setActiveTab(tab as any)}
          tabs={[
            { id: 'carriers', label: 'Directorio de Permisionarios' },
            { id: 'equipment', label: 'Equipo & Operadores Terceros' },
            { id: 'trips', label: 'Asignación de Viajes Subcontratados' },
            { id: 'settlements', label: 'Liquidación de Fletes & Retención 4% LIVA' },
            { id: 'invoices', label: 'Conciliación CxP & SAT 69-B' },
          ]}
        />
      </div>

      {activeTab === 'carriers' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center mb-4 gap-3">
            <div className="flex gap-2 items-center w-full md:w-auto">
              <div className="w-64">
                <VortexInput
                  value={carrierSearch}
                  onChange={(val) => setCarrierSearch(val)}
                  placeholder={t('Buscar por razón social, RFC o código...')}
                />
              </div>
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadCarriers}
              >
                
                {t('Buscar')}
              </VortexButton>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowCarrierModal(true)}
            >
              Nuevo Transportista Permisionario
            </VortexButton>
          </div>

          <VortexDataTable
            columns={carrierColumns}
            data={carriers}
            emptyMessage="No hay permisionarios registrados."
          />
        </div>
      )}

      {activeTab === 'equipment' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5">
          <div className="flex justify-between items-center mb-4">
            <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
              Padrón de Tractores, Remolques y Operadores Permisionarios
            </h3>
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadAllEquipment}
            >
              Refrescar Equipo
            </VortexButton>
          </div>

          <VortexDataTable
            columns={equipmentColumns}
            data={equipmentList}
            emptyMessage="No hay equipos registrados o no se han asignado a permisionarios."
          />
        </div>
      )}

      {activeTab === 'trips' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center mb-4 gap-3">
            <div className="flex gap-2 items-center">
              <VortexSelect
                value={tripStatusFilter}
                onChange={(val) => setTripStatusFilter(String(val))}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'Asignado', label: 'Asignado' },
                  { value: 'EnRuta', label: 'En Ruta' },
                  { value: 'Entregado', label: 'Entregado' },
                  { value: 'Liquidado', label: 'Liquidado' },
                ]}
              />
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadTrips}
              >
                
                {t('Filtrar')}
              </VortexButton>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowTripModal(true)}
            >
              Asignar y Despachar Viaje a Permisionario
            </VortexButton>
          </div>

          <VortexDataTable
            columns={tripColumns}
            data={trips}
            emptyMessage="No hay viajes subcontratados registrados con el filtro actual."
          />
        </div>
      )}

      {activeTab === 'settlements' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5">
          <div className="flex flex-col md:flex-row justify-between items-start md:items-center mb-4 gap-3">
            <div className="flex gap-2 items-center">
              <VortexSelect
                value={settleStatusFilter}
                onChange={(val) => setSettleStatusFilter(String(val))}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'Borrador', label: 'Borrador' },
                  { value: 'Autorizado', label: 'Autorizado' },
                  { value: 'Pagado', label: 'Pagado' },
                ]}
              />
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={loadSettlements}
              >
                
                {t('Filtrar')}
              </VortexButton>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowSettleModal(true)}
            >
              Generar Nueva Liquidación de Flete
            </VortexButton>
          </div>

          <VortexDataTable
            columns={settlementColumns}
            data={settlements}
            emptyMessage="No hay liquidaciones registradas."
          />
        </div>
      )}

      {activeTab === 'invoices' && (
        <div className="bg-[var(--vtx-bgSurface)] border border-[var(--vtx-borderDefault)] rounded-lg p-5">
          <div className="flex justify-between items-center mb-4">
            <div>
              <h3 className="text-lg font-semibold text-[var(--vtx-textPrimary)]">
                Conciliación Fiscal CxP de Facturas de Permisionarios
              </h3>
              <p className="text-xs text-[var(--vtx-textMuted)]">
                Cruce automatizado de CFDI del proveedor contra liquidación y validación contra listas negras SAT (Art. 69-B CFF)
              </p>
            </div>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setShowInvoiceModal(true)}
            >
              Conciliar Factura CFDI del Permisionario
            </VortexButton>
          </div>

          <VortexDataTable
            columns={invoiceColumns}
            data={invoices}
            emptyMessage="No hay facturas conciliadas registradas."
          />
        </div>
      )}
    </>
  );
};
