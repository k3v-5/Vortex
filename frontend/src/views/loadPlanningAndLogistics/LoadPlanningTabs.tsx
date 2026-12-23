import React from 'react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexDataTable,
  VortexDataTableColumn,
  VortexInput,
 useVortexI18n, } from '../../components/vortex';
import {
  LogisticsLoadPlanDto,
  TransportOrderRequestDto,
  CarHaulerMadrinaYardItemDto,
  VehicleVinTrackingItemDto,
  CargoRiggingEquipmentAssignmentDto,
  CargoTypeClassificationDto,
} from '../../types/modular-engine';
import { LoadPlanningTabId } from './types';
import {
  PlusCircle,
  Search,
  Truck,
  Car,
  PackageCheck,
  ClipboardList,
  Anchor,
  Layers,
} from 'lucide-react';

interface LoadPlanningTabsProps {
  activeTab: LoadPlanningTabId;
  setActiveTab: (tab: LoadPlanningTabId) => void;
  loading: boolean;

  loadPlans: LogisticsLoadPlanDto[];
  planColumns: VortexDataTableColumn<LogisticsLoadPlanDto>[];
  onNewPlan: () => void;

  orders: TransportOrderRequestDto[];
  orderColumns: VortexDataTableColumn<TransportOrderRequestDto>[];
  onNewOrder: () => void;

  carHaulers: CarHaulerMadrinaYardItemDto[];
  haulerColumns: VortexDataTableColumn<CarHaulerMadrinaYardItemDto>[];
  onNewHauler: () => void;

  filteredVins: VehicleVinTrackingItemDto[];
  vinColumns: VortexDataTableColumn<VehicleVinTrackingItemDto>[];
  searchVin: string;
  setSearchVin: (val: string) => void;
  onNewVin: () => void;

  riggingEquipments: CargoRiggingEquipmentAssignmentDto[];
  riggingColumns: VortexDataTableColumn<CargoRiggingEquipmentAssignmentDto>[];
  onNewRigging: () => void;

  cargoClassifications: CargoTypeClassificationDto[];
  cargoColumns: VortexDataTableColumn<CargoTypeClassificationDto>[];
  onNewCargo: () => void;
}

export const LoadPlanningTabs: React.FC<LoadPlanningTabsProps> = ({
  activeTab,
  setActiveTab,
  loading,
  loadPlans,
  planColumns,
  onNewPlan,
  orders,
  orderColumns,
  onNewOrder,
  carHaulers,
  haulerColumns,
  onNewHauler,
  filteredVins,
  vinColumns,
  searchVin,
  setSearchVin,
  onNewVin,
  riggingEquipments,
  riggingColumns,
  onNewRigging,
  cargoClassifications,
  cargoColumns,
  onNewCargo,
}) => {
  const { t } = useVortexI18n();
  const tabsConfig = [
    { id: 'planes_carga', label: 'Planes de Carga', icon: Truck },
    { id: 'pedidos', label: 'Pedidos de Clientes', icon: ClipboardList },
    { id: 'madrinas', label: 'Madrinas en Patio', icon: Car },
    { id: 'vins', label: 'Rastreo de VINs', icon: PackageCheck },
    { id: 'rigging', label: 'Equipos de Rigging', icon: Anchor },
    { id: 'clasificacion', label: 'Tipos de Carga', icon: Layers },
  ];

  return (
    <>
      <VortexTabs
        tabs={tabsConfig}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as LoadPlanningTabId)}
      />

      {loading ? (
        <div className="py-12 flex justify-center items-center">
          <VortexSpinner size="lg" />
        </div>
      ) : (
        <>
          {activeTab === 'planes_carga' && (
            <VortexBlockShell
              title="Planes de Carga Logística y Madrinas Asignadas"
              headerExtra={
                <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewPlan(); }}>
                  <PlusCircle className="w-4 h-4 mr-1.5" />
                  Nuevo Plan de Carga
                </VortexButton>
              }
            >
              <VortexDataTable
                data={loadPlans}
                columns={planColumns}
                emptyText="No se encontraron planes de carga. Genere un nuevo plan logístico para asignar madrinas y vehículos a transportar."
              />
            </VortexBlockShell>
          )}

          {activeTab === 'pedidos' && (
            <VortexBlockShell
              title="Órdenes de Pedido de Clientes para Transporte Automotriz"
              headerExtra={
                <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewOrder(); }}>
                  <PlusCircle className="w-4 h-4 mr-1.5" />
                  Nueva Orden de Pedido
                </VortexButton>
              }
            >
              <VortexDataTable
                data={orders}
                columns={orderColumns}
                emptyText="No hay pedidos registrados. Capture órdenes de solicitud de fletes y transporte emitidas por armadoras y distribuidores."
              />
            </VortexBlockShell>
          )}

          {activeTab === 'madrinas' && (
            <VortexBlockShell
              title={t('Inventario de Madrinas Portavehículos en Patios y Terminales')}
              headerExtra={
                <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewHauler(); }}>
                  <PlusCircle className="w-4 h-4 mr-1.5" />
                  Registrar Madrina
                </VortexButton>
              }
            >
              <VortexDataTable
                data={carHaulers}
                columns={haulerColumns}
                emptyText="No hay madrinas en inventario. Registre equipos portavehículos para monitorear slots, vigencia de inspección y disponibilidad."
              />
            </VortexBlockShell>
          )}

          {activeTab === 'vins' && (
            <VortexBlockShell
              title="Trazabilidad y Control de Unidades por Número de Serie / VIN"
              headerExtra={
                <div className="flex items-center gap-2">
                  <div className="w-64">
                    <VortexInput
                      leadingIcon={Search}
                      placeholder={t('Buscar por VIN o marca...')}
                      value={searchVin}
                      onChange={(val) => setSearchVin(val)}
                    />
                  </div>
                  <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewVin(); }}>
                    <PlusCircle className="w-4 h-4 mr-1.5" />
                    Registrar VIN
                  </VortexButton>
                </div>
              }
            >
              <VortexDataTable
                data={filteredVins}
                columns={vinColumns}
                emptyText="No se encontraron números VIN. Registre vehículos para rastrear su posición en madrinas y estatus de entrega."
              />
            </VortexBlockShell>
          )}

          {activeTab === 'rigging' && (
            <VortexBlockShell
              title={t('Equipos de Amarre, Bandas Tensoras, Cadenas y Rigging de Carga')}
              headerExtra={
                <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewRigging(); }}>
                  <PlusCircle className="w-4 h-4 mr-1.5" />
                  Asignar Equipo Rigging
                </VortexButton>
              }
            >
              <VortexDataTable
                data={riggingEquipments}
                columns={riggingColumns}
                emptyText="No hay equipos de rigging asignados. Registre la entrega de bandas, cadenas y accesorios de seguridad para carga especializada."
              />
            </VortexBlockShell>
          )}

          {activeTab === 'clasificacion' && (
            <VortexBlockShell
              title={t('Catálogo de Clasificación de Cargas y Restricciones Operativas')}
              headerExtra={
                <VortexButton variant="primary" size="sm" onClick={(e) => { e?.stopPropagation(); onNewCargo(); }}>
                  <PlusCircle className="w-4 h-4 mr-1.5" />
                  Nueva Clasificación
                </VortexButton>
              }
            >
              <VortexDataTable
                data={cargoClassifications}
                columns={cargoColumns}
                emptyText="No hay clasificaciones de carga registradas. Defina categorías de flete (Automotriz, Maquinaria, Carga Seca) y pesos máximos."
              />
            </VortexBlockShell>
          )}
        </>
      )}
    </>
  );
};
